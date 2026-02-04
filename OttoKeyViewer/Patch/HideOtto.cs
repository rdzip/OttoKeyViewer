using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OttoKeyViewer.Patch
{
	public static class HideOtto
	{
		public static bool Show = false;

		[HarmonyPatch(typeof(scrUIController), "WipeToBlack")]
		public static class WipeTo
		{
			public static void Postfix()
			{
				Show = false;
				Main.Hide();
			}
		}

		[HarmonyPatch(typeof(scrCalibrationPlanet), "Start")]
		public static class CalibrationStart
		{
			public static void Postfix()
			{
				Show = false;
				Main.Hide();
			}
		}

		[HarmonyPatch(typeof(scnEditor), "ResetScene")]
		public static class ResetEditor
		{
			public static void Postfix()
			{
				Show = false;
				Main.Hide();
			}
		}

		[HarmonyPatch(typeof(scnEditor), "Play")]
		public static class Play
		{
			public static void Postfix()
			{
				Show = true;
				Main.Show();
			}
		}

		[HarmonyPatch(typeof(scrUIController), nameof(scrUIController.WipeFromBlack))]
		public static class WipeFrom
		{
			public static void Postfix()
			{
				if (scrController.instance.gameworld && (scnEditor.instance == null || !scrController.instance.paused))
				{
					Show = true;
					Main.Show();
				}
			}
		}
	}
}
