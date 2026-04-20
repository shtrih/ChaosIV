using System;
using System.Collections.Generic;

using GTA;
using GTA.Native;

namespace ChaosIV.Effects
{
	public class TimeEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Advance One Day", EffectAdvanceOneDay));
			effects.Add(new Effect("x0.2 Gamespeed", EffectGameSpeedFifth, new Timer(7000), null, EffectGameSpeedNormal, new[] { "x0.5 Gamespeed", "Lag" }));
			effects.Add(new Effect("x0.5 Gamespeed", EffectGameSpeedHalf, new Timer(14000), null, EffectGameSpeedNormal, new[] { "x0.2 Gamespeed", "Lag" }));
			effects.Add(new Effect("Lag", EffectLagStart, new Timer(28000), EffectLagLoop, EffectGameSpeedNormal, new[] { "x0.2 Gamespeed", "x0.5 Gamespeed" }));
			effects.Add(new Effect("Set Time To Evening", EffectSetEvening));
			effects.Add(new Effect("Set Time To Midnight", EffectSetMidnight));
			effects.Add(new Effect("Set Time To Morning", EffectSetMorning));
			effects.Add(new Effect("Set Time To Noon", EffectSetNoon));
			effects.Add(new Effect("Timelapse", EffectLapse, new Timer(88000), EffectLapse, EffectLapse));
		}

		public static void EffectAdvanceOneDay() {
			World.OneDayForward();
		}

		public static void EffectGameSpeedFifth() {
			Game.TimeScale = 0.2f;
		}

		public static void EffectGameSpeedHalf() {
			Game.TimeScale = 0.5f;
		}

		public static void EffectGameSpeedNormal() {
			Game.TimeScale = 1f;
		}

		public static void EffectLagStart() {
			ChaosState.LagTicks = 0;
		}

		public static void EffectLagLoop() {
			ChaosState.LagTicks++;

			if (ChaosState.LagTicks < 50) Game.TimeScale = 1f;
			else Game.TimeScale = 0.05f;

			if (ChaosState.LagTicks >= 60) ChaosState.LagTicks = 0;
		}

		public static void EffectLapse() {
			World.UnlockDayTime();
			World.CurrentDayTime = World.CurrentDayTime.Add(new TimeSpan(0, 10, 0));
		}

		public static void EffectSetEvening() {
			World.CurrentDayTime = new TimeSpan(World.CurrentDayTime.Days, 18, 0, 0);
		}

		public static void EffectSetMidnight() {
			World.CurrentDayTime = new TimeSpan(World.CurrentDayTime.Days, 0, 0, 0);
		}

		public static void EffectSetMorning() {
			World.CurrentDayTime = new TimeSpan(World.CurrentDayTime.Days, 6, 0, 0);
		}

		public static void EffectSetNoon() {
			World.CurrentDayTime = new TimeSpan(World.CurrentDayTime.Days, 12, 0, 0);
		}
	}
}
