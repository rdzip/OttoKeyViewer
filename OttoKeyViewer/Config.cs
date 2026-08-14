using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityModManagerNet;

namespace OttoKeyViewer
{
	public class Config : UnityModManager.ModSettings, IDrawable
	{
		//[Draw("X				", Type = DrawType.Slider, Min = 0f, Max = 1)]
		public float x = 0.5f;
		//[Draw("Y				", Type = DrawType.Slider, Min = 0f, Max = 1f)]
		public float y = 0.1f;
		//[Draw("Size				", Type = DrawType.Slider, Min = 0.25f, Max = 5f)]
		public float size = 1f;
		//[Draw("While not playing.", Vertical = true)]
		public WhileNotPlaying whileNotPlaying = WhileNotPlaying.Off;
		//[Draw("Change color type.	", Vertical = true, Tooltip = "Map bpm: 현재 맵에서 가장 높은 Bpm에 따라 색을 바꿉니다.\nTile bpm: 현재 타일의 Bpm에 따라 색을 바꿉니다.\nCurrent bpm: 현재 타일의 Bpm에 각도를 계산한 값에 따라 색을 바꿉니다.\nKps: 초당 누른 키에 따라 색을 바꿉니다.")]
		public ChangeColorType changeColorType = ChangeColorType.MapBpm;
		//[Draw("Start bpm		", InvisibleOn = "changeColorType|None", Tooltip = "색이 바뀌기 시작하는 Bpm입니다.")]
		public float startBpm = 300.0f;
		//[Draw("End bpm		", InvisibleOn = "changeColorType|None", Tooltip = "색이 바뀌는 기준점이 되는 Bpm입니다.")]
		public float endBpm = 300.0f;
		//[Draw("Ignore multipress	", InvisibleOn = "changeColorType|None", Tooltip = "동시치기를 무시합니다. Current bpm에서만 적용됩니다.")]
		public bool ignoreMultipress = false;
		//[Draw("Use outline	", Tooltip = "그림자 대신 아웃라인을 사용합니다.")]
		public bool useOutline = false;
		//[Draw("Key ignore type", Vertical = true)]
		public KeyIgnoreType keyIgnoreType = KeyIgnoreType.None;
		public List<KeyCode> blackList = new List<KeyCode>();
		public List<KeyCode> whiteList = new List<KeyCode>();
		public bool syncWhiteList = false;

		public void OnChange()
		{
			Main.ApplyConfig();
		}

		public void Draw()
		{
			Extensions.Draw<Config>(this, Main.Entry);
		}

		public enum WhileNotPlaying
		{
			Nothing,
			Hide,
			Off
		}

		public enum ChangeColorType
		{
			None,
			MapBpm,
			TileBpm,
			CurrentBpm,
			Kps
		}

		public enum KeyIgnoreType
		{
			None,
			Blacklist,
			Whitelist
		}
	}
}
