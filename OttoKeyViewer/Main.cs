using Discord;
using HarmonyLib;
using OttoKeyViewer.Utils;
using SkyHook;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityModManagerNet;
using static System.Net.Mime.MediaTypeNames;

namespace OttoKeyViewer
{
	public static class Main
	{
		public static Harmony harmony;
		public static bool Enabled = false;
		public static int GameVersion = 0;
		public static string ModPath = "";
		public static UnityModManager.ModEntry Entry;

		public static Config OttoConfig;
		public static GameObject OttoCanvas;
		public static OttoKeyViewer Otto;

		public static bool IsSettingsKey;
		public static bool IsEditingPos;

		public static void Load(UnityModManager.ModEntry modEntry)
		{
			ADOStartup.ModWasAdded(modEntry.Info.Id);
#if DEBUG
			OttoLogger.Setup(modEntry.Logger, OttoLogger.LogLevel.Debug);
#else
			OttoLogger.Setup(modEntry.Logger, OttoLogger.LogLevel.Info);
#endif
			GameVersion = (int)AccessTools.Field(typeof(Releases), "releaseNumber").GetValue(null);
			OttoLogger.Info($"Game Version: {GameVersion}");
			ModPath = modEntry.Path;
			harmony = new Harmony(modEntry.Info.Id);
			Entry = modEntry;
			OttoConfig = UnityModManager.ModSettings.Load<Config>(modEntry);

			Assets.Load(ModPath);

			SetupCanvas();
			var kpsCalculator = new GameObject("kps").AddComponent<KPSCalculator>();
			GameObject.DontDestroyOnLoad(kpsCalculator);

			Otto = CreateOtto();
			ApplyConfig();

			float prev2ActiveTime = 0f;
			float prevActiveTime = 0f;
			modEntry.OnToggle = (entry, value) =>
			{
				Enabled = value;
				OttoCanvas.SetActive(value);

				if (value)
				{
					harmony.PatchAll(Assembly.GetExecutingAssembly());
					//TODO: OctoKeyViewer
					scrController controller = scrController.instance;
					scrConductor conductor = scrConductor.instance;
					scrLevelMaker lm = scrLevelMaker.instance;
					float bpm = 0;
					if (controller != null && conductor != null && controller.gameworld)
					{
						bpm = lm.highestBPM * conductor.song.pitch;
					}
					if (bpm >= 300f)
						scrSfx.instance?.PlaySfx(SfxSound.OttoActivateNervous, MixerGroup.InterfaceParent, 1f, 1f, 0f);
					else
						scrSfx.instance?.PlaySfx(SfxSound.OttoActivate, MixerGroup.InterfaceParent, 1f, 1f, 0f);
					if (prev2ActiveTime != 0f && prevActiveTime - prev2ActiveTime < 0.5f && Time.unscaledTime - prevActiveTime < 0.5f)
						Otto.SetAngry();
					prev2ActiveTime = prevActiveTime;
					prevActiveTime = Time.unscaledTime;
				}
				else
				{
					harmony.UnpatchAll(entry.Info.Id);
					scrSfx.instance.PlaySfx(SfxSound.OttoDeactivate, MixerGroup.InterfaceParent, 1f, 1f, 0f);
				}

				return true;
			};

			modEntry.OnShowGUI = (entry) =>
			{
				IsEditingPos = false;
			};

			modEntry.OnHideGUI = (entry) =>
			{
				IsSettingsKey = false;
			};

			modEntry.OnGUI = (entry) =>
			{
				string tooltip = "";

				GUILayoutUtils.DrawFloatWithSlider(ref OttoConfig.x, 0f, 1f, "X       ");
				GUILayoutUtils.DrawFloatWithSlider(ref OttoConfig.y, 0f, 1f, "Y       ");
				GUILayoutUtils.DrawFloatWithSlider(ref OttoConfig.size, 0.25f, 5f, "Scale ");

				if (GUILayout.Button("Set Position", GUILayout.Width(120f)))
				{
					IsEditingPos = true;
					Otto.SetRaycast();
					((UnityModManager.UI)AccessTools.Field(typeof(UnityModManager.UI), "mInstance").GetValue(null))
					.ToggleWindow(false);
					Cursor.visible = true;
				}

				GUILayout.Label("");

				GUILayoutUtils.PopupToggleGroup(ref OttoConfig.whileNotPlaying, "While not playing.	");

				GUILayout.Label("");

				if (GUILayoutUtils.PopupToggleGroupWithTooltip(ref OttoConfig.changeColorType, "Change color type.	"))
					tooltip = "Map bpm: 현재 맵에서 가장 높은 Bpm에 따라 색을 바꿉니다.\nTile bpm: 현재 타일의 Bpm에 따라 색을 바꿉니다.\nCurrent bpm: 현재 타일의 Bpm에 각도를 계산한 값에 따라 색을 바꿉니다.\nKps: 초당 누른 키에 따라 색을 바꿉니다.";

				if (OttoConfig.changeColorType != Config.ChangeColorType.None)
				{
					if (GUILayoutUtils.DrawFloatWithTooltip(ref OttoConfig.startBpm, 0, float.MaxValue, "Start bpm		"))
						tooltip = "색이 바뀌기 시작하는 Bpm입니다.";
					if (GUILayoutUtils.DrawFloatWithTooltip(ref OttoConfig.endBpm, 0, float.MaxValue, "End bpm		"))
						tooltip = "색이 바뀌는 기준점이 되는 Bpm입니다.";
				}

				GUILayout.Label("");

				//if (GUILayoutUtils.PopupToggleGroupWithTooltip(ref OttoConfig.whileNotPlaying, "Change color type."))
				//	tooltip =
				if (GUILayoutUtils.DrawToggleWithTooltip(ref OttoConfig.useOutline, "Use outline	"))
					tooltip = "그림자 대신 아웃라인을 사용합니다.";

				GUILayout.Label("");

				GUILayoutUtils.PopupToggleGroup(ref OttoConfig.keyIgnoreType, "Key ignore type	");

				//OttoConfig.Draw();
				if (OttoConfig.keyIgnoreType != Config.KeyIgnoreType.None)
				{
					List<KeyCode> configList = OttoConfig.keyIgnoreType == Config.KeyIgnoreType.Blacklist ? OttoConfig.blackList : OttoConfig.whiteList;
					GUILayout.BeginHorizontal();
					if (GUILayout.Button(IsSettingsKey ? "Stop" : "Set Keys", GUILayout.Width(150))) IsSettingsKey = !IsSettingsKey;
					if (OttoConfig.keyIgnoreType == Config.KeyIgnoreType.Whitelist)
					{
						if (GUILayout.Button("Load from key limit settings", GUILayout.Width(300)))
						{
							configList.Clear();
							if (AsyncInputManager.isActive)
							{
								foreach (ushort key in Persistence.keyLimiterKeys.asyncKeysCache)
								{
									configList.Add(((Dictionary<KeyLabel, KeyCode>)typeof(SkyHookKeyMapper).GetField("AsyncKeyToUnityKeyMap", AccessTools.all).GetValue(null))[SkyHookKeyMapper.NativeKeyCodeToKeyLabel(key)]);
								}
							}
							else
							{
								foreach (KeyCode key in Persistence.keyLimiterKeys.unityKeysCache)
								{
									configList.Add(key);
								}
							}
						}
					}
					OttoConfig.syncWhiteList = GUILayout.Toggle(OttoConfig.syncWhiteList, "sync key limit settings");
					GUILayout.EndHorizontal();
					if (IsSettingsKey)
					{
						if ((Event.current.isKey && Event.current.keyCode != KeyCode.None && Event.current.type == UnityEngine.EventType.KeyDown))
						{
							var k = Event.current.keyCode;
							if (!configList.Contains(k))
							{
								configList.Add(k);
							}
							else
							{
								configList.Remove(k);
							}
						}
					}

					string keyString = "";
					foreach (var k in configList)
						keyString += KeyCodeUtils.Keys[k] + " ";
					GUILayout.Label(keyString);
					GUILayout.BeginHorizontal();
					for (int i = 27; i < 330; i = i == 27 ? 323 : i + 1)
					{
						if (GUILayout.Button(KeyCodeUtils.Keys[(KeyCode)i], GUILayout.Width(75)))
						{
							KeyCode key = (KeyCode)i;
							if (!configList.Contains(key))
							{
								configList.Add(key);
							}
							else
							{
								configList.Remove(key);
							}
						}
					}
					GUILayout.EndHorizontal();
				}
				ApplyConfig();
				GUILayoutUtils.DrawTooltip(tooltip);
			};

			modEntry.OnSaveGUI = (entry) =>
			{
				UnityModManager.ModSettings.Save<Config>(OttoConfig, entry);
			};

			modEntry.OnUpdate = (entry, _) =>
			{
				if (ADOBase.isLevelEditor)
				{
					if (ADOBase.editor.playMode && ADOBase.editor.shouldHideGameplayUIForAutoplay)
					{
						Otto.Inactive();
					}
					else
					{
						Otto.Active();
					}
				}
			};
		}

		public static void SetupCanvas()
		{
			OttoCanvas = new GameObject("OttoKeyViewer");
			UnityEngine.Object.DontDestroyOnLoad(OttoCanvas);

			Canvas canvas = OttoCanvas.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 1004;

			CanvasScaler scaler = OttoCanvas.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1280, 720);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0;
			scaler.referencePixelsPerUnit = 100;
		}

		public static OttoKeyViewer CreateOtto()
		{
			GameObject ottoObject = new GameObject("OttoKeyViewer");
			ottoObject.transform.SetParent(OttoCanvas.transform);
			ottoObject.AddComponent<RectTransform>();
			return ottoObject.AddComponent<OttoKeyViewer>();
		}

		public static void ApplyConfig()
		{
			Otto.GetComponent<RectTransform>().LocalMoveXY(OttoConfig.x * 1280 - 640, OttoConfig.y * 720 - 360);
			Otto.transform.ScaleXY(OttoConfig.size * 0.75f);
			Show();
			if (OttoConfig.whileNotPlaying != Config.WhileNotPlaying.Nothing)
			{
				if (scrController.instance != null && scrController.instance.gameworld && (scnEditor.instance == null || !scrController.instance.paused))
				{
					Otto.SetOnOff(true);
				}
				else
				{
					Hide();
				}
			}
			Otto.SetBpmConfig(OttoConfig.changeColorType, OttoConfig.startBpm, OttoConfig.endBpm);
			Otto.SetKeyIgnoreConfig(OttoConfig.keyIgnoreType,
				OttoConfig.keyIgnoreType == Config.KeyIgnoreType.Blacklist ?
				OttoConfig.blackList : OttoConfig.whiteList);
			Otto.SetOutline(OttoConfig.useOutline);
		}

		public static void StateFail()
		{
			Otto.StateFail();
			if (scrController.instance.gameworld)
			{
				if (scrController.instance.playerOne.currFloor.seqID == 0 && UnityEngine.Random.Range(0f, 1f) <= 0.1f)
				{
					Otto.SetQhar();
				}
			}
		}

		public static void StateWon()
		{
			Otto.StateWon();
		}

		public static void StatePlay()
		{
			Otto.StatePlay();
		}

		public static void Show()
		{
			Otto.Show();
			if (OttoConfig.whileNotPlaying != Config.WhileNotPlaying.Nothing)
				Otto.StatePlay();
		}

		public static void Hide()
		{
			Otto.Hide(OttoConfig.whileNotPlaying);
		}

		public static void MovePosition(Vector2 position)
		{
			if (Mathf.Abs(Input.GetAxis("Mouse X")) > 10f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 10f)
			{
				Otto.SetDizzy();
			}
			OttoConfig.x = position.x / Screen.width;
			OttoConfig.y = position.y / Screen.height;
			Mathf.Clamp01(OttoConfig.x);
			Mathf.Clamp01(OttoConfig.y);
			if (RDInput.holdingShift)
			{
				OttoConfig.x = (float)Math.Round(OttoConfig.x, 2);
				OttoConfig.y = (float)Math.Round(OttoConfig.y, 2);
			}
			Otto.GetComponent<RectTransform>().LocalMoveXY(OttoConfig.x * 1280 - 640, OttoConfig.y * 720 - 360);
		}
	}
}
