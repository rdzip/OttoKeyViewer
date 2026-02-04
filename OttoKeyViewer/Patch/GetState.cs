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
	public static class GetState
	{
		[HarmonyPatch(typeof(StateBehaviour), nameof(StateBehaviour.ChangeState), new Type[] { typeof(Enum) })]
		public static class OnStateChanged
		{
			public static void Postfix(Enum newState)
			{
				OttoLogger.Debug(newState.ToString());
				if ((States)newState == States.Won && scrController.instance.gameworld) Main.StateWon();
				else if ((States)newState == States.Fail2) Main.StateFail();
				else Main.StatePlay();
			}
		}
	}
}
