using System;
using System.Collections.Generic;

using GTA.Native;

namespace ChaosIV.Effects
{
	public class WeatherEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Cloudy Weather", EffectCloudy));
			effects.Add(new Effect("Foggy Weather", EffectFoggy));
			effects.Add(new Effect("Sunny Weather", EffectSunny));
			effects.Add(new Effect("Stormy Weather", EffectThunder));
		}

		public static void EffectCloudy() {
			Function.Call("FORCE_WEATHER_NOW", 3);
		}

		public static void EffectFoggy() {
			Function.Call("FORCE_WEATHER_NOW", 6);
		}

		public static void EffectSunny() {
			Function.Call("FORCE_WEATHER_NOW", 0);
		}

		public static void EffectThunder() {
			Function.Call("FORCE_WEATHER_NOW", 7);
		}
	}
}
