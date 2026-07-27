using System;
using System.Collections.Generic;
using HarmonyLib;

namespace OttoKeyViewer
{
	[HarmonyPatch]
	public static class GetBpm
	{
		private static float bpm = 0f;
		private static float pitch = 0f;
		private static float playbackSpeed = 1f;
		private static bool beforeMultipress = false;
		private static double beforebpm = 0.0;

		public static float TileBpm = 0f;
		public static float CurrBpm = 0f;

		public static bool DoubleEquals(double f1, double f2)
		{
			return Math.Abs(f1 - f2) < 0.0001;
		}

		public static double GetCurrentBPM(scrFloor floor, float bpm)
		{
			if (floor == null)
			{
				return (double)bpm;
			}
			if (!(floor.nextfloor == null))
			{
				return 60.0 / (floor.nextfloor.entryTime - floor.entryTime);
			}
			return scrController.instance.d_speed * (double)bpm;
		}

		public static void LevelStart(scrController __instance)
		{
			scnEditor editor = scnEditor.instance;
			playbackSpeed = (editor != null) ? editor.playbackSpeed : 1f;

			if (scnGame.instance != null)
			{
				pitch = scnGame.instance.levelData.pitch / 100f;
				if (ADOBase.isCLSLevel)
				{
					pitch *= (float)typeof(GCS).GetField("currentSpeedTrial", AccessTools.all).GetValue(null);
				}
				bpm = scnGame.instance.levelData.bpm * playbackSpeed * pitch;
			}
			else
			{
				pitch = scrConductor.instance.song.pitch;
				bpm = scrConductor.instance.bpm * pitch;
			}

			float num = bpm;
			if (__instance.currentSeqID != 0)
			{
				double speed = scrController.instance.d_speed;
				num = bpm * (float)speed;
			}
			TileBpm = num;
			CurrBpm = num;
		}

		[HarmonyPatch(typeof(scrUIController), "WipeToBlack")]
		[HarmonyPostfix]
		public static void WipeTo()
		{
			CurrBpm = TileBpm = 0f;
		}

		[HarmonyPatch(typeof(scnCalibration), "Start")]
		[HarmonyPostfix]
		public static void CalibrationStart()
		{
			CurrBpm = TileBpm = 0f;
		}

		[HarmonyPatch(typeof(scnEditor), "ResetScene")]
		[HarmonyPostfix]
		public static void ResetEditor()
		{
			CurrBpm = TileBpm = 0f;
		}

		[HarmonyPatch(typeof(scnEditor), "Play")]
		[HarmonyPostfix]
		public static void Play()
		{
			LevelStart(scrController.instance);
		}

		[HarmonyPatch(typeof(scrUIController), nameof(scrUIController.WipeFromBlack))]
		[HarmonyPostfix]
		public static void WipeFrom()
		{
			if (scrController.instance.gameworld && (scnEditor.instance == null || !scrController.instance.paused)) LevelStart(scrController.instance);
		}

		[HarmonyPatch(typeof(scrLoader), "WipeToBlack")]
		[HarmonyPrefix]
		public static void WipeToScene()
		{
			CurrBpm = TileBpm = 0f;
		}

		[HarmonyPatch(typeof(scrLoader), "WipeFromBlack")]
		[HarmonyPostfix]
		public static void WipeFromScene()
		{
			if (scrController.instance.gameworld && (scnEditor.instance == null || !scrController.instance.paused)) LevelStart(scrController.instance);
		}

		[HarmonyPatch(typeof(scrPlanet), "MoveToNextFloor")]
		[HarmonyPostfix]
		public static void MoveToNextFloor(scrPlanet __instance, scrFloor floor)
		{
			if (!__instance.controller.gameworld)
			{
				CurrBpm = TileBpm = 0f;
				return;
			}
			if (floor.nextfloor == null) return;
			bool isCW = __instance.planetarySystem.isCW;
			Math.Round(scrMisc.GetAngleMoved(floor.entryangle, floor.exitangle, isCW) / 3.14159274101257 * 180.0);
			double speed = __instance.planetarySystem.speed;
			double num = GetCurrentBPM(floor, bpm) * (double)playbackSpeed * (double)pitch;
			double f = GetCurrentBPM((floor.nextfloor == null) ? floor : floor.nextfloor, bpm) * (double)playbackSpeed * (double)pitch;
			bool flag = false;
			if (Main.OttoConfig.ignoreMultipress)
			{
				bool flag2 = true;
				double angleMoved = scrMisc.GetAngleMoved(floor.entryangle, floor.exitangle, !floor.isCCW);
				double num2 = scrMisc.AngleToTime(angleMoved, (double)__instance.conductor.bpm * __instance.planetarySystem.speed);
				double num3 = 1.56905098538846;
				bool flag3 = flag2 & angleMoved > num3;
				double num4 = (double)__instance.controller.averageFrameTime * 2.5;
				bool flag4 = flag3 & num2 > num4;
				double num5 = 0.0299999993294477;
				flag = (!(flag4 & num2 > num5) && !DoubleEquals(f, num));
			}
			TileBpm = bpm * (float)speed;
			if (flag || beforeMultipress)
			{
				num = beforebpm;
			}
			CurrBpm = (float)num;
			beforeMultipress = flag;
			beforebpm = num;
		}
	}
}
