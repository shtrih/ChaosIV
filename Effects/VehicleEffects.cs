using System;
using System.Collections.Generic;

using GTA;
using GTA.Native;

namespace ChaosIV.Effects
{
	public class VehicleEffects
	{
		public static void Register(List<Effect> effects) {
			effects.Add(new Effect("Break All Doors of Current Vehicle", EffectBreakDoorsPlayer));
			effects.Add(new Effect("Clean Current Vehicle", EffectCleanPlayer));
			effects.Add(new Effect("Explode Nearby Vehicles", EffectExplodeNearby));
			effects.Add(new Effect("Explode Current Vehicle", EffectExplodePlayer));
			effects.Add(new Effect("Flip Current Vehicle", EffectFlipPlayer));
			effects.Add(new Effect("Full Acceleration", EffectFullAccel, new Timer(28000), EffectFullAccel, EffectFullAccel));
			effects.Add(new Effect("Invisible Vehicles", EffectInvisibleLoop, new Timer(88000), EffectInvisibleLoop, EffectInvisibleStop, new[] { "Black Traffic", "Blue Traffic", "Red Traffic", "White Traffic", "Green Traffic" }));
			effects.Add(new Effect("Jumpy Vehicles", EffectJumpy, new Timer(28000), EffectJumpy, EffectJumpy));
			effects.Add(new Effect("Kill Engine Of Current Vehicle", EffectKillEnginePlayer));
			effects.Add(new Effect("Launch All Vehicles Up", EffectLaunchAllUp));
			effects.Add(new Effect("Lock All Vehicles", EffectLockAll));
			effects.Add(new Effect("Lock Vehicle Player Is In", EffectLockPlayer));
			effects.Add(new Effect("Mass Breakdown", EffectMassBreakdown));
			effects.Add(new Effect("No Traffic", EffectTrafficNone, new Timer(88000), EffectTrafficNone, null));
			effects.Add(new Effect("Pop Tires Of Current Vehicle", EffectPopTiresPlayer));
			effects.Add(new Effect("Remove Current Vehicle", EffectRemovePlayer));
			effects.Add(new Effect("Repair Current Vehicle", EffectRepairPlayer));
			effects.Add(new Effect("Spammy Vehicle Doors", EffectSpamDoors, new Timer(88000), EffectSpamDoors, null));
			effects.Add(new Effect("Spawn Bus", EffectSpawnBus));
			effects.Add(new Effect("Spawn Faggio", EffectSpawnFaggio));
			effects.Add(new Effect("Spawn Infernus", EffectSpawnInfernus));
			effects.Add(new Effect("Spawn Maverick", EffectSpawnMaverick));
			effects.Add(new Effect("Spawn Police Cruiser", EffectSpawnPolice));
			effects.Add(new Effect("Spawn Random Vehicle", EffectSpawnRandom));
			effects.Add(new Effect("Spawn Random Boat", EffectSpawnRandomBoat));
			effects.Add(new Effect("Need A Cab?", EffectSpawnTaxis));
			effects.Add(new Effect("Spawn Tug", EffectSpawnTug));
			effects.Add(new Effect("Black Traffic", EffectTrafficBlack, new Timer(88000), EffectTrafficBlack, EffectTrafficBlack, new[] { "Invisible Vehicles", "Blue Traffic", "Red Traffic", "White Traffic", "Green Traffic" }));
			effects.Add(new Effect("Blue Traffic", EffectTrafficBlue, new Timer(88000), EffectTrafficBlue, EffectTrafficBlue, new[] { "Invisible Vehicles", "Black Traffic", "Red Traffic", "White Traffic", "Green Traffic" }));
			effects.Add(new Effect("Green Traffic", EffectTrafficGreen, new Timer(88000), EffectTrafficGreen, EffectTrafficGreen, new[] { "Invisible Vehicles", "Black Traffic", "Blue Traffic", "Red Traffic", "White Traffic" }));
			effects.Add(new Effect("Red Traffic", EffectTrafficRed, new Timer(88000), EffectTrafficRed, EffectTrafficRed, new[] { "Invisible Vehicles", "Black Traffic", "Blue Traffic", "White Traffic", "Green Traffic" }));
			effects.Add(new Effect("White Traffic", EffectTrafficWhite, new Timer(88000), EffectTrafficWhite, EffectTrafficWhite, new[] { "Invisible Vehicles", "Black Traffic", "Blue Traffic", "Red Traffic", "Green Traffic" }));
		}

		public static void EffectBreakDoorsPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) {
				for (int d = 0; d < 6; d++) Function.Call("BREAK_CAR_DOOR", ChaosState.Player.Character.CurrentVehicle, d, false);
			}
		}

		public static void EffectCleanPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.Wash();
		}

		public static void EffectExplodeNearby() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists() & v != ChaosState.Player.Character.CurrentVehicle) v.Explode();
			}
		}

		public static void EffectExplodePlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.Explode();
		}

		public static void EffectFlipPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.Rotation = new Vector3(ChaosState.Player.Character.CurrentVehicle.Rotation.X, 180, ChaosState.Player.Character.CurrentVehicle.Rotation.Z);
		}

		public static void EffectFullAccel() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				try {
					if (v.Exists() && v.isOnAllWheels) {
						Game.Console.Print(v.Name);
						v.Speed = EffectData.Speeds[v.Name];
					}
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectInvisibleLoop() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Visible = false;
			}
		}

		public static void EffectInvisibleStop() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Visible = true;
			}
		}

		public static void EffectJumpy() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				try {
					if (v.Exists() & v.isOnAllWheels) v.ApplyForce(new Vector3(0f, 0f, 1f));
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectKillEnginePlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.EngineHealth = 0;
		}

		public static void EffectLaunchAllUp() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.ApplyForce(new Vector3(0f, 0f, 50f));
			}
		}

		public static void EffectLockAll() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.DoorLock = DoorLock.ImpossibleToOpen;
			}
		}

		public static void EffectLockPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.DoorLock = DoorLock.ImpossibleToOpen;
		}

		public static void EffectMassBreakdown() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.EngineHealth = 0;
			}
		}

		public static void EffectPopTiresPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) {
				if (!ChaosState.Player.Character.CurrentVehicle.Model.isBoat | !ChaosState.Player.Character.CurrentVehicle.Model.isHelicopter) {
					ChaosState.Player.Character.CurrentVehicle.BurstTire(VehicleWheel.FrontLeft);
					ChaosState.Player.Character.CurrentVehicle.BurstTire(VehicleWheel.RearLeft);
					if (!ChaosState.Player.Character.CurrentVehicle.Model.isBike) {
						ChaosState.Player.Character.CurrentVehicle.BurstTire(VehicleWheel.FrontRight);
						ChaosState.Player.Character.CurrentVehicle.BurstTire(VehicleWheel.RearRight);
					}
				}
			}
		}

		public static void EffectRemovePlayer() {
			if (ChaosState.Player.Character.isInVehicle()) {
				List<Ped> vPeds = new List<Ped>();
				Vehicle v = ChaosState.Player.Character.CurrentVehicle;

				for (int s = -1; s < v.PassengerSeats; s++) {
					if (v.isSeatFree((VehicleSeat)s)) continue;

					Ped p = v.GetPedOnSeat((VehicleSeat)s);
					Function.Call("CLEAR_CHAR_TASKS_IMMEDIATELY", p);
					Function.Call("SWITCH_PED_TO_RAGDOLL", p, 5000, 5000, 0, true, true, false);

					vPeds.Add(p);
				}

				Vector3 vVel = v.Velocity;
				v.isRequiredForMission = false;
				v.Delete();

				foreach (Ped p in vPeds) p.Velocity = vVel;
			}
		}

		public static void EffectRepairPlayer() {
			if (ChaosState.Player.Character.isInVehicle()) ChaosState.Player.Character.CurrentVehicle.Repair();
		}

		public static void EffectSpamDoors() {
			if (Math.Round(ChaosState.EffectTimer.ElapsedTime / 100d, 0) % 10 == 0) foreach (Vehicle v in World.GetAllVehicles()) if (v.Exists()) for (int i = 0; i < 6; i++) Function.Call("SHUT_CAR_DOOR", v, i);
			if (Math.Round((ChaosState.EffectTimer.ElapsedTime + 500) / 100d, 0) % 10 == 0) foreach (Vehicle v in World.GetAllVehicles()) if (v.Exists()) for (int i = 0; i < 6; i++) Function.Call("OPEN_CAR_DOOR", v, i);
		}

		public static void EffectSpawnBus() {
			World.CreateVehicle(new Model("BUS"), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnFaggio() {
			World.CreateVehicle(new Model("FAGGIO"), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnInfernus() {
			World.CreateVehicle(new Model("INFERNUS"), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnMaverick() {
			World.CreateVehicle(new Model("MAVERICK"), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnPolice() {
			World.CreateVehicle(new Model("POLICE"), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnRandom() {
			World.CreateVehicle(new Model(EffectData.Vehicles[EffectData.R.Next(EffectData.Vehicles.Count)]), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnRandomBoat() {
			World.CreateVehicle(new Model(EffectData.Boats[EffectData.R.Next(EffectData.Boats.Count)]), EffectData.InFrontOfPlayerPosition());
		}

		public static void EffectSpawnTaxis() { // this one's for the speedrunners out there :^)
			for (int i = 0; i < 10; i++) {
				World.CreateVehicle(new Model("TAXI"), ChaosState.Player.Character.Position.Around((float)EffectData.R.NextDouble() * 8f)).CreatePedOnSeat(VehicleSeat.Driver, new Model("m_m_taxidriver"));
			}
		}

		public static void EffectSpawnTug() {
			World.CreateVehicle(new Model("TUGA"), ChaosState.Player.Character.Position.Around(2f));
		}

		public static void EffectTrafficBlack() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Color = ColorIndex.Black;
			}
		}

		public static void EffectTrafficBlue() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Color = ColorIndex.BrightBluePoly3;
			}
		}

		public static void EffectTrafficGreen() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Color = ColorIndex.SecuricorDarkGreen;
			}
		}

		public static void EffectTrafficNone() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				try {
					if (v.Exists() & !v.isRequiredForMission & v != ChaosState.Player.Character.CurrentVehicle) v.Delete();
				} catch (NonExistingObjectException) {
					continue;
				}
			}
		}

		public static void EffectTrafficRed() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Color = ColorIndex.VeryRed;
			}
		}

		public static void EffectTrafficWhite() {
			foreach (Vehicle v in World.GetAllVehicles()) {
				if (v.Exists()) v.Color = ColorIndex.FrostWhite;
			}
		}
	}
}
