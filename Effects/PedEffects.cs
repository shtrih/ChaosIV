using System;
using System.Collections.Generic;

using GTA;
using GTA.Native;

namespace ChaosIV.Effects
{
	public class PedEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Aimbot Peds", EffectAimbot, new Timer(88000), EffectAimbot, null));
			effects.Add(new Effect("Everyone Exits Their Vehicles", EffectAllExitVehs));
			effects.Add(new Effect("All Nearby Peds Are Wanted", EffectAllNearbyWanted));
			effects.Add(new Effect("Peds Don't See Very Well", EffectBlindLoop, new Timer(88000), EffectBlindLoop, EffectBlindStop));
			effects.Add(new Effect("In The Hood", EffectDance, new Timer(88000), EffectDance, EffectWander));
			effects.Add(new Effect("Explosive Peds", EffectExplosive, new Timer(88000), EffectExplosive, EffectExplosive));
			effects.Add(new Effect("All Nearby Peds Flee", EffectFlee));
			effects.Add(new Effect("You Are Famous", EffectFollow));
			effects.Add(new Effect("Give Everyone A Rocket Launcher", EffectGiveAllRocket));
			effects.Add(new Effect("Everyone Is Invincible", EffectInvincibleLoop, new Timer(88000), EffectInvincibleLoop, EffectInvincibleStop));
			effects.Add(new Effect("Everyone Is A Ghost", EffectInvisibleLoop, new Timer(88000), EffectInvisibleLoop, EffectInvisibleStop));
			effects.Add(new Effect("Ignite All Nearby Peds", EffectIgniteNearby));
			effects.Add(new Effect("Launch All Nearby Peds Up", EffectLaunch));
			effects.Add(new Effect("No Headshots", EffectNoHeadshotsLoop, new Timer(88000), EffectNoHeadshotsLoop, EffectNoHeadshotsStop));
			effects.Add(new Effect("No Ragdoll", EffectNoRagdollLoop, new Timer(88000), EffectNoRagdollLoop, EffectNoRagdollStop));
			effects.Add(new Effect("Obliterate All Nearby Peds", EffectObliterateNearby));
			effects.Add(new Effect("One Hit KO", EffectOHKO, new Timer(28000), EffectOHKO, EffectOHKOStop));
			effects.Add(new Effect("Remove Weapons From Everyone", EffectRemoveWeapons));
			effects.Add(new Effect("Revive Dead Peds", EffectReviveDead));
			effects.Add(new Effect("Scooter Brothers", EffectScooterBros));
			//effects.Add(new Effect("Set All Peds Into Random Vehicles", EffectShuffle)); fucking ghost cars man
			effects.Add(new Effect("Spawn An Angry Doctor Who Wants To Knife You", EffectSpawnAngryDoctor));
		}

		public static void EffectAimbot() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & p != ChaosState.Player.Character) {
					p.Accuracy = 100;
				}
			}
		}

		public static void EffectAllExitVehs() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.EveryoneLeaveVehicle();
			}
		}

		public static void EffectAllNearbyWanted() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character) & (p.PedType != PedType.Cop)) {
					p.WantedByPolice = true;
				}
			}
		}

		public static void EffectBlindLoop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.SenseRange = 0f;
				}
			}
		}

		public static void EffectBlindStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.SenseRange = 50f;
				}
			}
		}

		public static void EffectDance() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					if (!p.Animation.isPlaying(ChaosState.HoodAnimation, "loop_a")) p.Task.PlayAnimation(ChaosState.HoodAnimation, "loop_a", 1f);
					p.Task.AlwaysKeepTask = true;
				}
			}
		}

		public static void EffectExplosive() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					if (p.isRagdoll & !p.isDead) World.AddExplosion(p.Position);
				}
			}
		}

		public static void EffectFlee() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.Task.FleeFromChar(ChaosState.Player.Character);
					p.Task.AlwaysKeepTask = true;
				}
			}
		}

		public static void EffectFollow() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.LeaveVehicle();
					p.Task.GoTo(ChaosState.Player.Character);
					p.Task.AlwaysKeepTask = true;
				}
			}
		}

		public static void EffectGiveAllRocket() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					Function.Call("GIVE_WEAPON_TO_CHAR", p, 18, 9999);
					p.Weapons.Select(Weapon.Heavy_RocketLauncher);
				}
			}
			Function.Call("GIVE_WEAPON_TO_CHAR", ChaosState.Player.Character, 18, 9999);
		}

		public static void EffectInvincibleLoop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.Invincible = true;
			}
		}

		public static void EffectInvincibleStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.Invincible = false;
			}
		}

		public static void EffectInvisibleLoop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.Visible = false;
			}
		}

		public static void EffectInvisibleStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.Visible = true;
			}
		}

		public static void EffectIgniteNearby() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.isOnFire = true;
				}
			}
		}

		public static void EffectLaunch() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					p.ApplyForce(new Vector3(0f, 0f, 250f));
				}
			}
		}

		public static void EffectNoHeadshotsLoop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) Function.Call("SET_CHAR_SUFFERS_CRITICAL_HITS", p, false);
			}
		}

		public static void EffectNoHeadshotsStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) Function.Call("SET_CHAR_SUFFERS_CRITICAL_HITS", p, true);
			}
		}

		public static void EffectNoRagdollLoop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.PreventRagdoll = true;
			}
		}

		public static void EffectNoRagdollStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.PreventRagdoll = false;
			}
		}

		public static void EffectObliterateNearby() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					World.AddExplosion(p.Position);
				}
			}
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character) & !p.isDead) {
					World.AddExplosion(p.Position);
				}
			}
		}

		public static void EffectOHKO() {
			foreach (Ped p in World.GetAllPeds()) {
				try {
					if (p.Exists() && !p.isDead && p.Health > 5 && p != ChaosState.Player) {
						p.Health = 5;
						p.Armor = 0;
					}
					if (p == ChaosState.Player && p.Health > 5) {
						p.Health = 1;
						p.Armor = 0;
					}
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectOHKOStop() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & !p.isDead) {
					p.Health = 100;
				}
			}
		}

		public static void EffectRemoveWeapons() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists()) p.Weapons.RemoveAll();
			}
		}

		public static void EffectReviveDead() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & p.isDead) {
					World.CreatePed(p.Model, p.Position, p.RelationshipGroup).NoLongerNeeded();
					p.Delete();
				}
			}
		}

		public static void EffectScooterBros() {
			Dictionary<Ped, Vehicle> scoots = new Dictionary<Ped, Vehicle>();

			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() && p != ChaosState.Player && !p.isDead) {
					if (p.isSittingInVehicle()) {
						if (p.CurrentVehicle.Name == "FAGGIO") continue;
					}

					Vector3 tp = p.Position;

					if (p.isInVehicle()) p.LeaveVehicle();
					p.Position = new Vector3(p.Position.X, p.Position.Y, p.Position.Z + 5f);

					scoots.Add(p, World.CreateVehicle(new Model("FAGGIO"), tp));
				}
			}

			ChaosState.Wait(200);

			foreach (KeyValuePair<Ped, Vehicle> pv in scoots) {
				try {
					pv.Key.WarpIntoVehicle(pv.Value, VehicleSeat.Driver);
					Function.Call("TASK_CAR_MISSION_PED_TARGET", pv.Key, pv.Value, ChaosState.Player.Character, 2, 80f, 2, 0, 10);
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectShuffle() {
			foreach (Ped p in World.GetAllPeds()) if (p.Exists()) p.Position = new Vector3(p.Position.X, p.Position.Y, p.Position.Z + 3f);

			foreach (Ped p in World.GetAllPeds()) {
				if (!p.Exists()) continue;

				List<Vehicle> freeVs = new List<Vehicle>();

				foreach (Vehicle v in World.GetAllVehicles()) if (v.Exists() && v.GetFreeSeat() != VehicleSeat.None && !Function.Call<bool>("IS_CAR_WAITING_FOR_WORLD_COLLISION", v)) freeVs.Add(v);

				Vehicle sV = freeVs[EffectData.R.Next(freeVs.Count)];

				for (int s = -1; s < sV.PassengerSeats; s++) {
					if (sV.isSeatFree((VehicleSeat)s)) {
						Game.Console.Print("warping ped" + p.Model.Hash + " into vehicleseat" + s);
						p.WarpIntoVehicle(sV, (VehicleSeat)s);
						break;
					}
				}
			}
		}

		public static void EffectSpawnAngryDoctor() {
			var doc = World.CreatePed(new Model("m_m_dodgydoc"), ChaosState.Player.Character.Position.Around(10f), RelationshipGroup.Criminal);
			doc.Task.FightAgainst(ChaosState.Player.Character);
			doc.Task.AlwaysKeepTask = true;
			Function.Call("GIVE_WEAPON_TO_CHAR", doc, 3, 9999);
			doc.Weapons.Select(Weapon.Melee_Knife);
		}

		public static void EffectWander() {
			foreach (Ped p in World.GetAllPeds()) {
				if (p.Exists() & (p != ChaosState.Player.Character)) {
					if (p.isInVehicle()) p.Task.CruiseWithVehicle(p.CurrentVehicle, 30f, true);
					else p.Task.WanderAround();
					p.Task.AlwaysKeepTask = false;
				}
			}
		}
	}
}
