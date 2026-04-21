using System;
using System.Drawing;

using GTA;

namespace ChaosIV
{
	public static class ChaosState
	{
		public static GTA.Player Player;
		public static Action<int> Wait;

		public static bool IsBlind = false;
		public static bool IsHUDless = false;
		public static int LagTicks = 0;

		public static Color BarColor = Color.Yellow;
		public static readonly Font SmallFont = new Font("Arial", 0.02f, FontScaling.ScreenUnits);
		public static readonly AnimationSet HoodAnimation = new AnimationSet("amb@dance_maleidl_a");

		public static Timer EffectTimer;

		public static volatile int Heartbeat;
	}
}
