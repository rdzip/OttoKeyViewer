using HarmonyLib;
using SkyHook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OttoKeyViewer.Patch
{
	[HarmonyPatch]
	public static class KeyLimit
	{
		[HarmonyPatch(typeof(Persistence), nameof(Persistence.Save))]
		[HarmonyPostfix]
		public static void SyncKeyLimit()
		{
			if (Main.OttoConfig.keyIgnoreType != Config.KeyIgnoreType.Whitelist || !Main.OttoConfig.syncWhiteList) return;
			Main.OttoConfig.whiteList.Clear();
			if (AsyncInputManager.isActive)
			{
				foreach (ushort key in Persistence.keyLimiterKeys.asyncKeysCache)
				{
					Main.OttoConfig.whiteList.Add(((Dictionary<KeyLabel, KeyCode>)typeof(SkyHookKeyMapper).GetField("AsyncKeyToUnityKeyMap", AccessTools.all).GetValue(null))[SkyHookKeyMapper.NativeKeyCodeToKeyLabel(key)]);
				}
			}
			else
			{
				foreach (KeyCode key in Persistence.keyLimiterKeys.unityKeysCache)
				{
					Main.OttoConfig.whiteList.Add(key);
				}
			}

		}
	}
}
