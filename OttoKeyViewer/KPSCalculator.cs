using OttoKeyViewer.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OttoKeyViewer
{
	public class KPSCalculator : MonoBehaviour
	{
		public static int Kps;
		public Queue<float> inputTime;

		void Awake()
		{
			inputTime = new Queue<float>();
		}

		void Update()
		{
			//if (scrController.instance == null) return;
			//int keyPressed = scrController.instance.CountValidKeysPressed();
			//for (int i = 0; i < keyPressed; i++)
			//{
			//	inputTime.Enqueue(Time.unscaledTime);
			//}

			if (Main.OttoConfig.keyIgnoreType == Config.KeyIgnoreType.Whitelist)
			{
				foreach (KeyCode key in Main.OttoConfig.whiteList)
				{
					if (Input.GetKeyDown(key)) inputTime.Enqueue(Time.unscaledTime);
				}
			}
			else
			{
				foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
				{
					if (Input.GetKeyDown(key) &&
						(Main.OttoConfig.keyIgnoreType != Config.KeyIgnoreType.Blacklist || !Main.OttoConfig.blackList.Contains(key)))
						inputTime.Enqueue(Time.unscaledTime);
				}
			}

			while (inputTime.Count > 0 && Time.unscaledTime - inputTime.Peek() > 1f)
			{
				inputTime.Dequeue();
			}

			Kps = inputTime.Count;
		}
	}
}
