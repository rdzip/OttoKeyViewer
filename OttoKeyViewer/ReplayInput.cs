using OttoKeyViewer.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OttoKeyViewer
{
	public static class ReplayInput
	{
		public static bool IsReplay = false;

		public static List<KeyCode> KeyDownList = new List<KeyCode>();
		public static List<KeyCode> KeyUpList = new List<KeyCode>();

		public static void OnStartInputs()
		{
			IsReplay = true;
			Main.Otto.ClearKeys();
		}

		public static void OnEndInputs()
		{
			IsReplay = false;
		}

		public static void OnKeyPressed(KeyCode keyCode)
		{
			KeyDownList.Add(keyCode);
		}

		public static void OnKeyReleased(KeyCode keyCode)
		{
			KeyUpList.Add(keyCode);
		}
	}
}
