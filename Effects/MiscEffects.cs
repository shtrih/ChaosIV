using System;
using System.Collections.Generic;

using GTA;
using GTA.Native;

namespace ChaosIV.Effects
{
	public class MiscEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Earthquake", EffectEarthquake, new Timer(28000), EffectEarthquake, EffectEarthquake));
			effects.Add(new Effect("Invert Current Velocity", EffectInvertVelocity));
			effects.Add(new Effect("No HUD", EffectNoHUD, new Timer(88000), null, EffectShowHUD));
			effects.Add(new Effect("Nothing", EffectNothing));
			effects.Add(new Effect("Nothing", EffectNothing));
			effects.Add(new Effect("One Bullet Mags", EffectOneBulletMags, new Timer(88000), EffectOneBulletMags, null));
			effects.Add(new Effect("Spawn Jet", EffectSpawnJet));
			effects.Add(new Effect("SPEEN", EffectSPEEN, new Timer(28000), EffectSPEEN, EffectSPEEN));
		}

		public static void EffectEarthquake() {
			Vector3 q = new Vector3(0, 0, EffectData.R.Next(-9, 7));
			foreach (Vehicle v in World.GetAllVehicles()) {
				try {
					if (v.Exists()) v.ApplyForce(q);
				} catch (NonExistingObjectException) {
					continue;
				}
			}
			foreach (Ped p in World.GetAllPeds()) {
				try {
					if (p.Exists()) p.ApplyForce(q);
				} catch (NonExistingObjectException) {
					continue;
				}
			}
			foreach (GTA.Object o in World.GetAllObjects()) {
				try {
					if (o.Exists()) o.ApplyForce(q);
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectInvertVelocity() {
			if (ChaosState.Player.Character.isInVehicle()) {
				ChaosState.Player.Character.CurrentVehicle.Velocity = new Vector3(ChaosState.Player.Character.CurrentVehicle.Velocity.X * -1, ChaosState.Player.Character.CurrentVehicle.Velocity.Y * -1, ChaosState.Player.Character.CurrentVehicle.Velocity.Z * -1);
			} else {
				ChaosState.Player.Character.Velocity = new Vector3(ChaosState.Player.Character.Velocity.X * -1, ChaosState.Player.Character.Velocity.Y * -1, ChaosState.Player.Character.Velocity.Z * -1);
			}
		}

		public static void EffectNoHUD() {
			ChaosState.IsHUDless = true;
			Function.Call("DISPLAY_HUD", false);
			Function.Call("DISPLAY_RADAR", false);
		}

		public static void EffectNothing() {
			Game.Console.Print("ok maybe not quite \"nothing\" but eh who cares");
		}

		public static void EffectOneBulletMags() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & p.Weapons.Current.Slot != WeaponSlot.Melee) {
					if (p.Weapons.Current.AmmoInClip > 1) {
						int a = p.Weapons.Current.AmmoInClip - 1;
						p.Weapons.Current.AmmoInClip = 1;
						p.Weapons.Current.Ammo += a;
					}
				}
			}
		}

		public static void EffectShowHUD() {
			ChaosState.IsHUDless = false;
			Function.Call("DISPLAY_HUD", true);
			Function.Call("DISPLAY_RADAR", true);
		}

		public static void EffectSpawnJet() {
			World.CreateObject("ec_jet", ChaosState.Player.Character.Position.Around(2f));
		}

		public static void EffectSPEEN() {
			foreach (GTA.Object o in World.GetAllObjects()) {
				try {
					if (o.Exists()) o.Heading += 5f;
				} catch (NonExistingObjectException) {
					continue;
				}
			}
			foreach (Vehicle v in World.GetAllVehicles()) {
				try {
					if (v.Exists()) {
						v.Heading += 5f;
						if (v.Heading >= 355f) v.Heading = 0f;
						v.ApplyForce(new Vector3(0f, 0f, 0.1f));
					}
				} catch (NonExistingObjectException) {
					continue;
				}
			}
			foreach (Ped p in World.GetAllPeds()) {
				try {
					if (p.Exists() & (p != ChaosState.Player.Character)) {
						p.Heading += 5f;
					}
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}
	}
}
