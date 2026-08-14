using DG.Tweening;
using HarmonyLib;
using OttoKeyViewer.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityModManagerNet;

namespace OttoKeyViewer
{
	public class OttoKeyViewer : MonoBehaviour, IDragHandler, IEndDragHandler
	{
		private GameObject imageObject;
		private GameObject textObject;
		private GameObject shadowObject;

		private Outline imageOutline;
		private Shadow imageShadow;

		private Image ottoImage;
		private TextMeshProUGUI ottoText;
		private TextMeshProUGUI ottoShadow;

		private HashSet<KeyCode> ottoKeys = new HashSet<KeyCode>();
		private bool ottoLeft = false;
		private bool ottoOff = false;
		private bool ottoFail = false;
		private bool ottoWon = false;

		private Config.ChangeColorType colorType;
		private float startBpm;
		private float endBpm;
		private Color prevColor;

		private Config.KeyIgnoreType keyIgnoreType;
		private List<KeyCode> ignoreKeyList;

		public void SetOutline(bool useOutline)
		{
			imageOutline.enabled = useOutline;
			imageShadow.enabled = !useOutline;

			shadowObject.SetActive(!useOutline);
			shadowObject.GetComponent<TextMeshProUGUI>().color = Color.black.WithAlpha(useOutline ? 0f : 0.5f);
			ottoText.fontSharedMaterial.SetFloat("_OutlineWidth", useOutline ? 0.2f : 0f);
		}

		public void SetOnOff(bool onOff)
		{
			ottoOff = !onOff;
			UpdateSprite();
			UpdateColor();
		}

		public void SetBpmConfig(Config.ChangeColorType type, float start, float end)
		{
			colorType = type;
			startBpm = start;
			endBpm = end;
			UpdateColor();
		}

		public void SetKeyIgnoreConfig(Config.KeyIgnoreType type, List<KeyCode> list)
		{
			keyIgnoreType = type;
			ignoreKeyList = list;
		}

		void Awake()
		{
			imageObject = new GameObject("Image");
			imageObject.transform.SetParent(transform);

			ottoImage = imageObject.AddComponent<Image>();
			ottoImage.sprite = Assets.ottoOn;

			imageObject.AddComponent<GraphicRaycaster>().enabled = false;
			
			imageOutline = imageObject.AddComponent<Outline>();
			imageOutline.effectColor = Color.black;
			imageOutline.effectDistance = new Vector2(1.25f, -1.25f);
			imageOutline.useGraphicAlpha = true;
			imageOutline.enabled = false;

			imageShadow = imageObject.AddComponent<Shadow>();
			imageShadow.effectColor = Color.black.WithAlpha(0.5f);
			imageShadow.effectDistance = new Vector2(3f, -3f);
			imageShadow.useGraphicAlpha = true;

			textObject = new GameObject("Text");
			textObject.transform.SetParent(transform);
			textObject.transform.localScale = new Vector3(1.5f, 1.5f, textObject.transform.localScale.z);
			textObject.transform.localPosition = new Vector3(0f, 60f, textObject.transform.localPosition.z);

			ottoText = textObject.AddComponent<TextMeshProUGUI>();
			ottoText.alignment = TextAlignmentOptions.Center;
			ottoText.overflowMode = TextOverflowModes.Overflow;
			ottoText.textWrappingMode = TextWrappingModes.NoWrap;
			ottoText.text = "";
			ottoText.font = Assets.fontAsset;

			shadowObject = Instantiate(textObject, transform);
			shadowObject.name = "Shadow";
			shadowObject.transform.localPosition = new Vector3(3f, 57f, textObject.transform.localPosition.z);
			textObject.transform.SetAsLastSibling();

			ottoShadow = shadowObject.GetComponent<TextMeshProUGUI>();
			ottoShadow.color = Color.black.WithAlpha(0.5f);

			transform.position = new Vector3(960, 540, transform.position.z);
			transform.localScale = new Vector3(0.73f, 0.73f, transform.localScale.z);
		}

		void Update()
		{
			if (ReplayInput.IsReplay) return;
			foreach (KeyCode key in ottoKeys.ToList())
			{
				if (!Input.GetKey(key))
				{
					ottoKeys.Remove(key);
					UpdateSprite(false);
				}
			}
		}

		void OnGUI()
		{
			if (ReplayInput.IsReplay)
			{
				foreach (KeyCode key in ReplayInput.KeyDownList)
				{
					if (CheckKey(key))
					{
						if (ottoKeys.Add(key))
						{
							ottoLeft = !ottoLeft;
							UpdateSprite(true);
						}
					}
				}
				ReplayInput.KeyDownList.Clear();

				foreach (KeyCode key in ReplayInput.KeyUpList)
				{
					ottoKeys.Remove(key);
					UpdateSprite(false);
				}
				ReplayInput.KeyUpList.Clear();
			}
			else if (Event.current.type == EventType.KeyDown ||
				Event.current.type == EventType.MouseDown)
			{
				KeyCode key = KeyCode.None;

				if (Event.current.isKey)
					key = Event.current.keyCode;
				else if (Event.current.isMouse)
					key = KeyCode.Mouse0 + Event.current.button;

				if (CheckKey(key))
				{
					if (ottoKeys.Add(key))
					{
						ottoLeft = !ottoLeft;
						UpdateSprite(true);
					}
				}
			}

			UpdateText();
			UpdateColor();
		}

		bool CheckKey(KeyCode key)
		{
			// TODO: Check blacklist or whitelist and key is not None.
			if(key == KeyCode.None) return false;
			if (keyIgnoreType == Config.KeyIgnoreType.None) return true;
			return keyIgnoreType == 
				Config.KeyIgnoreType.Blacklist ? !ignoreKeyList.Contains(key) : ignoreKeyList.Contains(key);
		}

		void UpdateText()
		{
			if (ottoFail || ottoWon)
			{
				ottoText.text = "";
				ottoShadow.text = "";
				return;
			}
			string text = "";

			foreach (KeyCode keyCode in ottoKeys)
			{
				text += KeyCodeUtils.GetKeyName(keyCode);
				text += " ";
			}

			if (!text.IsNullOrEmpty()) text.Remove(text.Length - 1);
			ottoText.text = text;
			ottoShadow.text = text;
		}

		void UpdateSprite(bool keyDown = false)
		{
			if (ottoFail || ottoWon)
			{
				ottoImage.sprite = ottoFail ? Assets.ottoMiss : Assets.ottoHappy;
				return;
			}

			if (keyDown)
			{
				if (ottoOff)
					ottoImage.sprite = ottoLeft ? Assets.ottoOffLeft : Assets.ottoOffRight;
				else
					ottoImage.sprite = ottoLeft ? Assets.ottoLeft : Assets.ottoRight;
			}
			else
			{
				if (ottoOff)
					ottoImage.sprite = Assets.ottoOff;
				else
					ottoImage.sprite = Assets.ottoOn;
			}
		}

		void UpdateColor()
		{
			Color color;

			if (colorType == Config.ChangeColorType.None)
			{
				color = Color.white;
			}
			else
			{
				float bpm = 0;
				if (colorType == Config.ChangeColorType.MapBpm)
				{
					scrController controller = scrController.instance;
					scrConductor conductor = scrConductor.instance;
					scrLevelMaker lm = scrLevelMaker.instance;
					if (controller != null && conductor != null && controller.gameworld)
					{
						bpm = lm.highestBPM * conductor.song.pitch;
					}
				}
				else
				{
					bpm = colorType switch
					{
						Config.ChangeColorType.TileBpm => GetBpm.TileBpm,
						Config.ChangeColorType.CurrentBpm => GetBpm.CurrBpm,
						Config.ChangeColorType.Kps => KPSCalculator.Kps * 60f,
						_ => 0
					};
				}

				float value = (bpm - (startBpm - 0.000001f)) / (endBpm - (startBpm - 0.000001f));
				value = Mathf.Clamp01(value);
				color = new Color(1.0f, 1.0f - value, 1.0f - value);
			}

			if (ottoOff) color *= new Color(0.42352942f, 0.42352942f, 0.42352942f);

			if (color == prevColor) return;
			prevColor = color;

			ottoImage.DOKill();
			ottoImage.DOColor(color, 0.1f).SetUpdate(true);
			ottoText.DOKill();
			ottoText.DOColor(color, 0.1f).SetUpdate(true);
		}

		public void StateFail()
		{
			ottoFail = true;
			ottoWon = false;
			UpdateText();
			UpdateSprite();
		}

		public void StateWon()
		{
			ottoFail = false;
			ottoWon = true;
			UpdateText();
			UpdateSprite();
		}

		public void StatePlay()
		{
			ottoFail = false;
			ottoWon = false;
			UpdateText();
		}

		public void Show()
		{
			ottoFail = ottoWon = false;
			UpdateText();
			SetOnOff(true);
			imageObject.SetActive(true);
			textObject.SetActive(true);
			shadowObject.SetActive(true);
		}

		public void Hide(Config.WhileNotPlaying whileNotPlaying)
		{
			ottoFail = ottoWon = false;
			switch (whileNotPlaying)
			{
				case Config.WhileNotPlaying.Nothing:
					break;
				case Config.WhileNotPlaying.Off:
					SetOnOff(false);
					break;
				default:
					imageObject.SetActive(false);
					textObject.SetActive(false);
					shadowObject.SetActive(false);
					break;
			}
			UpdateText();
			UpdateSprite();
			UpdateColor();
		}

		public void Active()
		{
			imageObject.SetActive(true);
			textObject.SetActive(true);
			shadowObject.SetActive(true);
		}

		public void Inactive()
		{
			imageObject.SetActive(false);
			textObject.SetActive(false);
			shadowObject.SetActive(false);
		}

		public void SetAngry()
		{
			ottoImage.sprite = ottoOff ? Assets.ottoNervousOff : Assets.ottoNervousOn;
		}

		public void SetDizzy()
		{
			ottoImage.sprite = ottoOff ? Assets.ottoDizzyOff : Assets.ottoDizzyOn;
		}

		public void SetQhar()
		{
			ottoImage.sprite = ottoOff ? Assets.ottoQharOff : Assets.ottoQharOn;
		}

		public void ClearKeys()
		{
			ottoKeys.Clear();
		}

		public void SetRaycast()
		{
			imageObject.GetComponent<GraphicRaycaster>().enabled = true;
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (Main.IsEditingPos)
			{
				Main.MovePosition(eventData.position);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (Main.IsEditingPos)
			{
				Main.IsEditingPos = false;
				imageObject.GetComponent<GraphicRaycaster>().enabled = false;
				((UnityModManager.UI)AccessTools.Field(typeof(UnityModManager.UI), "mInstance").GetValue(null))
					.ToggleWindow(true);
			}
		}
	}
}
