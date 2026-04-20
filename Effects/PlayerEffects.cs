using System;
using System.Collections.Generic;
using System.Linq;

using GTA;
using GTA.Native;

namespace ChaosIV.Effects
{
	public class PlayerEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Give Armor", EffectArmor));
			effects.Add(new Effect("Bankrupt", EffectBankrupt));
			effects.Add(new Effect("Blind", EffectBlindStart, new Timer(28000), null, EffectBlindStop));
			effects.Add(new Effect("It's Time For A Break", EffectBreakTime, new Timer(28000), EffectBreakTime, EffectBreakTimeStop));
			effects.Add(new Effect("Exit Current Vehicle", EffectExitCurrentVehicle));
			effects.Add(new Effect("Give All Weapons", EffectGiveAll));
			effects.Add(new Effect("Give Grenades", EffectGiveGrenades));
			effects.Add(new Effect("Give Molotov Cocktails", EffectGiveMolotovs));
			effects.Add(new Effect("Give Rocket Launcher", EffectGiveRocket));
			effects.Add(new Effect("Heal Player", EffectHeal));
			effects.Add(new Effect("Ignite Player", EffectIgnite));
			effects.Add(new Effect("Invincibility", EffectInvincible, new Timer(88000), EffectInvincible, EffectInvincibleStop));
			effects.Add(new Effect("Launch Player Up", EffectLaunchUp));
			effects.Add(new Effect("Millionaire", EffectMillionaire));
			effects.Add(new Effect("Ragdoll", EffectRagdoll));
			effects.Add(new Effect("Randomize Player Outfit", EffectRandomClothes));
			effects.Add(new Effect("Remove All Weapons", EffectRemoveWeapons));
			effects.Add(new Effect("Set Player Into Random Unoccupied Seat", EffectSetRandomSeat));
			effects.Add(new Effect("Set Player Into Closest Vehicle", EffectSetVehicleClosest));
			effects.Add(new Effect("Set Player Into Random Vehicle", EffectSetVehicleRandom));
			effects.Add(new Effect("Suicide", EffectSuicide));
			effects.Add(new Effect("Teleport To Alderney Prison", EffectTeleportAlderneyPrison));
			effects.Add(new Effect("Teleport To GetALife Building", EffectTeleportGetALife));
			effects.Add(new Effect("Teleport To The Heart Of Liberty City", EffectTeleportHeart));
			effects.Add(new Effect("Teleport To Nearest Safehouse", EffectTeleportNearestSafehouse));
			effects.Add(new Effect("Teleport To Swingset", EffectTeleportSwingset));
			effects.Add(new Effect("Teleport To Waypoint", EffectTeleportWaypoint));
			effects.Add(new Effect("+2 Wanted Stars", EffectWantedAddTwo));
			effects.Add(new Effect("Clear Wanted Level", EffectWantedClear));
			effects.Add(new Effect("Five Wanted Stars", EffectWantedFiveStars));
			effects.Add(new Effect("Never Wanted", EffectWantedClear, new Timer(88000), EffectWantedClear, EffectWantedClear));
		}

		public static void EffectArmor() {
			ChaosState.Player.Character.Armor = 100;
		}

		public static void EffectBankrupt() {
			ChaosState.Player.Money = 0;
		}

		public static void EffectBlindStart() {
			ChaosState.IsBlind = true;
		}

		public static void EffectBlindStop() {
			ChaosState.IsBlind = false;
		}

		public static void EffectBreakTime() {
			ChaosState.Player.CanControlCharacter = false;
		}

		public static void EffectBreakTimeStop() {
			ChaosState.Player.CanControlCharacter = true;
		}

		public static void EffectExitCurrentVehicle() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.LeaveVehicle();
		}

		public static void EffectGiveAll() {
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 3, 9999); // knife
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 7, 9999); // pistol
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, EffectData.R.Next(12, 13), 9999); // smg
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, EffectData.R.Next(10, 11), 9999); // shotgun
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, EffectData.R.Next(14, 15), 9999); // rifle
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, EffectData.R.Next(16, 17), 9999); // sniper
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 18, 9999); // rocket launcher
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, EffectData.R.Next(4, 5), 9999); // grenades or molotov
		}

		public static void EffectGiveGrenades() {
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 4, 9999);
		}

		public static void EffectGiveMolotovs() {
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 5, 9999);
		}

		public static void EffectGiveRocket() {
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 18, 9999);
		}

		public static void EffectHeal() {
			ChaosState.Player.Character.Health = 100;
		}

		public static void EffectIgnite() {
			if (ChaosState.Player.Character.isInVehicle()) {
				ChaosState.Player.Character.CurrentVehicle.EngineHealth = -10;
				ChaosState.Player.Character.CurrentVehicle.EngineRunning = true;
				ChaosState.Player.Character.CurrentVehicle.isOnFire = true;
				ChaosState.Player.Character.CurrentVehicle.EngineRunning = true;
			}
			else ChaosState.Player.Character.isOnFire = true;
		}

		public static void EffectInvincible() {
			ChaosState.Player.Character.Invincible = true;
		}

		public static void EffectInvincibleStop() {
			ChaosState.Player.Character.Invincible = false;
		}

		public static void EffectLaunchUp() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.ApplyForce(new Vector3(0f, 0f, 50f));
			else ChaosState.Player.Character.ApplyForce(new Vector3(0f, 0f, 250f));
		}

		public static void EffectMillionaire() {
			ChaosState.Player.Money += 1000000;
		}

		public static void EffectRagdoll() {
			ChaosState.Player.Character.isRagdoll = true;
		}

		public static void EffectRandomClothes() {
			ChaosState.Player.Character.RandomizeOutfit();
		}

		public static void EffectRemoveWeapons() {
			ChaosState.Player.Character.Weapons.RemoveAll();
		}

		public static void EffectSetRandomSeat() {
			if (ChaosState.Player.Character.isInVehicle()) {
				ChaosState.Player.Character.WarpIntoVehicle(ChaosState.Player.Character.CurrentVehicle, ChaosState.Player.Character.CurrentVehicle.GetFreeSeat());
			}
		}

		public static void EffectSetVehicleClosest() {
			Vehicle cv = World.GetClosestVehicle(ChaosState.Player.Character.Position, 50f);
			if (cv != null && cv.Exists()) ChaosState.Player.Character.WarpIntoVehicle(cv, VehicleSeat.Driver);
		}

		public static void EffectSetVehicleRandom() {
			Vehicle rv = World.GetAllVehicles()[EffectData.R.Next(World.GetAllVehicles().Length)];
			if (rv != null && rv.Exists()) ChaosState.Player.Character.WarpIntoVehicle(rv, VehicleSeat.Driver);
		}

		public static void EffectSuicide() {
			ChaosState.Player.Character.Die();
		}

		public static void EffectTeleportAlderneyPrison() {
			ChaosState.Player.TeleportTo(-1000, -400);
		}

		public static void EffectTeleportGetALife() {
			ChaosState.Player.TeleportTo(16, 65);
		}

		public static void EffectTeleportHeart() {
			ChaosState.Player.TeleportTo(new Vector3(-608, -755, 66));
		}

		public static void EffectTeleportNearestSafehouse() {
			float d = 9999;
			Vector3 s = ChaosState.Player.Character.Position;

			foreach (Vector3 v in EffectData.Safehouses) {
				if (ChaosState.Player.Character.Position.DistanceTo(v) < d) {
					d = ChaosState.Player.Character.Position.DistanceTo(v);
					s = v;
				}
			}

			ChaosState.Player.TeleportTo(s);
		}

		public static void EffectTeleportSwingset() {
			ChaosState.Player.TeleportTo(new Vector3(1354, -256, 22));
		}

		public static void EffectTeleportWaypoint() {
			if (Game.GetWaypoint() != null) ChaosState.Player.TeleportTo(Game.GetWaypoint().Position);
			else {
				foreach (Blip b in Blip.GetAllBlipsOfType(BlipType.Contact).Concat(Blip.GetAllBlipsOfType(BlipType.Coordinate)).Concat(Blip.GetAllBlipsOfType(BlipType.Ped))) {
					if (b.Icon == BlipIcon.Misc_Destination || b.Icon == BlipIcon.Misc_Destination1 || b.Icon == BlipIcon.Misc_Destination2) {
						ChaosState.Player.TeleportTo(b.Position);
						break;
					}
				}
			}
		}

		public static void EffectWantedAddTwo() {
			ChaosState.Player.WantedLevel += 2;
		}

		public static void EffectWantedClear() {
			ChaosState.Player.WantedLevel = 0;
		}

		public static void EffectWantedFiveStars() {
			ChaosState.Player.WantedLevel = 5;
		}
	}
}
