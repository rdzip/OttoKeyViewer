using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OttoKeyViewer
{
	public static class Assets
	{
		public static AssetBundle Asset;

		public static Sprite ottoOn;
		public static Sprite ottoLeft;
		public static Sprite ottoRight;
		public static Sprite ottoOff;
		public static Sprite ottoOffLeft;
		public static Sprite ottoOffRight;
		public static Sprite ottoHappy;
		public static Sprite ottoMiss;
		public static Sprite ottoNervousOn;
		public static Sprite ottoNervousOff;
		public static Sprite ottoDizzyOn;
		public static Sprite ottoDizzyOff;

		public static Material tmpMaterial;
		public static void Load(string path)
		{
			Asset = AssetBundle.LoadFromMemory(File.ReadAllBytes(Path.Combine(path, "assets")));

			ottoOn = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_on.png");
			ottoLeft = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_left.png");
			ottoRight = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_right.png");
			ottoOff = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_off.png");
			ottoOffLeft = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_off_left.png");
			ottoOffRight = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_off_right.png");
			ottoHappy = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_happy.png");
			ottoMiss = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_miss.png");
			ottoNervousOn = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_nervous_on.png");
			ottoNervousOff = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_nervous_off.png");
			ottoDizzyOn = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_dizzy_on.png");
			ottoDizzyOff = Asset.LoadAsset<Sprite>("Assets/Sprites/otto_dizzy_off.png");


			tmpMaterial = Asset.LoadAsset<Material>("Assets/Materials/godoMaum SDF.mat");
		}
	}
}
