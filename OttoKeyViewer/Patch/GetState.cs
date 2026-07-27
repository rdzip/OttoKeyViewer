using HarmonyLib;
using MonsterLove.StateMachine;
using OttoKeyViewer.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OttoKeyViewer.Patch
{
	[HarmonyPatch]
	public static class GetState
	{
		[HarmonyPatch(typeof(StateEngine), nameof(StateEngine.ChangeState))]
		[HarmonyPostfix]
		public static void OnStateChanged(Enum newState)
		{
			OttoLogger.Debug(newState.ToString());
			if ((States)newState == States.Won && scrController.instance.gameworld) Main.StateWon();
			else if ((States)newState == States.Fail2) Main.StateFail();
			else Main.StatePlay();
		}
	}
}
