using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OttoKeyViewer.Patch
{
	[HarmonyPatch]
	public static class HideOtto
	{
		public static bool Show = false;

		[HarmonyPatch(typeof(scrUIController), nameof(scrUIController.WipeToBlack))]
		[HarmonyPrefix]
		public static void WipeTo()
		{
			Show = false;
			Main.Hide();
		}

		[HarmonyPatch(typeof(scnCalibration), "Start")]
		[HarmonyPostfix]
		public static void CalibrationStart()
		{
			Show = false;
			Main.Hide();
		}

		[HarmonyPatch(typeof(scnEditor), "ResetScene")]
		[HarmonyPostfix]
		public static void ResetEditor()
		{
			Show = false;
			Main.Hide();
		}

		[HarmonyPatch(typeof(scnEditor), nameof(scnEditor.Play))]
		[HarmonyPostfix]
		public static void Play()
		{
			Show = true;
			Main.Show();
		}

		[HarmonyPatch(typeof(scrUIController), nameof(scrUIController.WipeFromBlack))]
		[HarmonyPostfix]
		public static void WipeFrom()
		{
			if (scrController.instance.gameworld && (scnEditor.instance == null || scnEditor.instance.playMode))
			{
				Show = true;
				Main.Show();
			}
		}

		[HarmonyPatch(typeof(scrLoader), "WipeToBlack")]
		[HarmonyPrefix]
		public static void WipeToScene()
		{
			Show = false;
			Main.Hide();
		}

		[HarmonyPatch(typeof(scrLoader), "WipeFromBlack")]
		[HarmonyPostfix]
		public static void WipeFromScene()
		{
			if (scrController.instance.gameworld && (scnEditor.instance == null || scnEditor.instance.playMode))
			{
				Show = true;
				Main.Show();
			}
		}

		[HarmonyPatch(typeof(scnEditor), "Update")]
		[HarmonyPostfix]
		public static void HideIfAutoAndNeed(scnEditor __instance)
		{
			if (__instance.shouldHideGameplayUIForAutoplay)
			{
				Show = false;
				Main.Hide();
			}
		}
	}
}
