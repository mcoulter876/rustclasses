using System;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017CD RID: 6093
	[ConsoleSystem.Factory("vehicle")]
	public class vehicle : ConsoleSystem
	{
		// Token: 0x06008D88 RID: 36232 RVA: 0x0032779C File Offset: 0x0032599C
		[ServerUserVar]
		public static void swapseats(ConsoleSystem.Arg arg)
		{
			int seat = -1;
			vehicle.TryMovePlayerToSeat(arg.Player(), seat);
		}

		// Token: 0x06008D89 RID: 36233 RVA: 0x003277B8 File Offset: 0x003259B8
		[ServerUserVar]
		public static void swaptoseat(ConsoleSystem.Arg arg)
		{
			int @int = arg.GetInt(0, -1);
			vehicle.TryMovePlayerToSeat(arg.Player(), @int);
		}

		// Token: 0x06008D8A RID: 36234 RVA: 0x003277DC File Offset: 0x003259DC
		public static void TryMovePlayerToSeat(global::BasePlayer ply, int seat)
		{
			if (ply == null)
			{
				return;
			}
			if (ply.SwapSeatCooldown())
			{
				return;
			}
			global::BaseMountable mounted = ply.GetMounted();
			if (mounted == null)
			{
				return;
			}
			global::BaseVehicle baseVehicle = mounted.GetComponent<global::BaseVehicle>();
			if (baseVehicle == null)
			{
				baseVehicle = mounted.VehicleParent();
			}
			if (baseVehicle == null)
			{
				return;
			}
			baseVehicle.SwapSeats(ply, seat, false);
		}

		// Token: 0x06008D8B RID: 36235 RVA: 0x00327838 File Offset: 0x00325A38
		[ServerVar]
		public static void fixcars(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Null player.");
				return;
			}
			if (!basePlayer.IsAdmin)
			{
				arg.ReplyWith("Must be an admin to use fixcars.");
				return;
			}
			int num = arg.GetInt(0, 2);
			num = Mathf.Clamp(num, 1, 3);
			global::BaseVehicle[] array = global::BaseEntity.Util.FindAll<global::BaseVehicle>();
			int num2 = 0;
			foreach (global::BaseVehicle baseVehicle in array)
			{
				if (baseVehicle.isServer && Vector3.Distance(baseVehicle.transform.position, basePlayer.transform.position) <= 10f && baseVehicle.AdminFixUp(num))
				{
					num2++;
				}
			}
			foreach (global::MLRS mlrs in global::BaseEntity.Util.FindAll<global::MLRS>())
			{
				if (mlrs.isServer && Vector3.Distance(mlrs.transform.position, basePlayer.transform.position) <= 10f && mlrs.AdminFixUp())
				{
					num2++;
				}
			}
			foreach (global::DiverPropulsionVehicle diverPropulsionVehicle in global::BaseEntity.Util.FindAll<global::DiverPropulsionVehicle>())
			{
				if (diverPropulsionVehicle.isServer && Vector3.Distance(diverPropulsionVehicle.transform.position, basePlayer.transform.position) <= 10f && diverPropulsionVehicle.AdminFixUp())
				{
					num2++;
				}
			}
			foreach (global::HotAirBalloon hotAirBalloon in global::BaseEntity.Util.FindAll<global::HotAirBalloon>())
			{
				if (hotAirBalloon.isServer && Vector3.Distance(hotAirBalloon.transform.position, basePlayer.transform.position) <= 10f && hotAirBalloon.AdminFixUp())
				{
					num2++;
				}
			}
			foreach (global::SmallEngine smallEngine in global::BaseEntity.Util.FindAll<global::SmallEngine>())
			{
				if (smallEngine.isServer && Vector3.Distance(smallEngine.transform.position, basePlayer.transform.position) <= 10f && smallEngine.AdminFixUp())
				{
					num2++;
				}
			}
			arg.ReplyWith(string.Format("Fixed up {0} vehicles/engines.", num2));
		}

		// Token: 0x06008D8C RID: 36236 RVA: 0x00327A60 File Offset: 0x00325C60
		[ServerVar]
		public static void autohover(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Null player.");
				return;
			}
			if (!basePlayer.IsAdmin)
			{
				arg.ReplyWith("Must be an admin to use autohover.");
				return;
			}
			global::BaseHelicopter baseHelicopter = basePlayer.GetMountedVehicle() as global::BaseHelicopter;
			if (baseHelicopter != null)
			{
				bool flag = baseHelicopter.ToggleAutoHover(basePlayer);
				arg.ReplyWith(string.Format("Toggled auto-hover to {0}.", flag));
				return;
			}
			arg.ReplyWith("Must be mounted in a helicopter first.");
		}

		// Token: 0x06008D8D RID: 36237 RVA: 0x00327ADC File Offset: 0x00325CDC
		[ServerVar]
		public static void stop_all_trains(ConsoleSystem.Arg arg)
		{
			global::TrainEngine[] array = UnityEngine.Object.FindObjectsOfType<global::TrainEngine>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].StopEngine();
			}
			arg.ReplyWith("All trains stopped.");
		}

		// Token: 0x06008D8E RID: 36238 RVA: 0x00327B10 File Offset: 0x00325D10
		[ServerVar]
		public static void killcars(ConsoleSystem.Arg args)
		{
			global::ModularCar[] array = global::BaseEntity.Util.FindAll<global::ModularCar>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06008D8F RID: 36239 RVA: 0x00327B3C File Offset: 0x00325D3C
		[ServerVar]
		public static void killpushbikes(ConsoleSystem.Arg args)
		{
			foreach (global::Bike bike in global::BaseEntity.Util.FindAll<global::Bike>())
			{
				if (bike.poweredBy == global::Bike.PoweredBy.Human)
				{
					bike.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x06008D90 RID: 36240 RVA: 0x00327B74 File Offset: 0x00325D74
		[ServerVar]
		public static void killmotorbikes(ConsoleSystem.Arg args)
		{
			foreach (global::Bike bike in global::BaseEntity.Util.FindAll<global::Bike>())
			{
				if (bike.poweredBy == global::Bike.PoweredBy.Fuel)
				{
					bike.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x06008D91 RID: 36241 RVA: 0x00327BA8 File Offset: 0x00325DA8
		[ServerVar]
		public static void killminis(ConsoleSystem.Arg args)
		{
			foreach (global::PlayerHelicopter playerHelicopter in global::BaseEntity.Util.FindAll<global::PlayerHelicopter>())
			{
				if (playerHelicopter.name.ToLower().Contains("minicopter"))
				{
					playerHelicopter.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x06008D92 RID: 36242 RVA: 0x00327BEC File Offset: 0x00325DEC
		[ServerVar]
		public static void killscraphelis(ConsoleSystem.Arg args)
		{
			global::ScrapTransportHelicopter[] array = global::BaseEntity.Util.FindAll<global::ScrapTransportHelicopter>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06008D93 RID: 36243 RVA: 0x00327C18 File Offset: 0x00325E18
		[ServerVar]
		public static void killtrains(ConsoleSystem.Arg args)
		{
			global::TrainCar[] array = global::BaseEntity.Util.FindAll<global::TrainCar>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06008D94 RID: 36244 RVA: 0x00327C44 File Offset: 0x00325E44
		[ServerVar]
		public static void killboats(ConsoleSystem.Arg args)
		{
			global::BaseBoat[] array = global::BaseEntity.Util.FindAll<global::BaseBoat>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06008D95 RID: 36245 RVA: 0x00327C70 File Offset: 0x00325E70
		[ServerVar]
		public static void killdrones(ConsoleSystem.Arg args)
		{
			foreach (global::Drone drone in global::BaseEntity.Util.FindAll<global::Drone>())
			{
				if (!(drone is global::DeliveryDrone))
				{
					drone.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x06008D96 RID: 36246 RVA: 0x00327CA4 File Offset: 0x00325EA4
		[ServerVar(Help = "Print out boat drift status for all boats")]
		public static void boatdriftinfo(ConsoleSystem.Arg args)
		{
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn("id");
				textTable.AddColumn("name");
				textTable.AddColumn("position");
				textTable.AddColumn("status");
				textTable.AddColumn("drift");
				global::BaseBoat[] array = global::BaseEntity.Util.FindAll<global::BaseBoat>();
				foreach (global::BaseBoat baseBoat in array)
				{
					if (baseBoat.IsValid())
					{
						string text = baseBoat.IsAlive() ? "alive" : "dead";
						string driftStatus = baseBoat.GetDriftStatus();
						textTable.AddRow(new string[]
						{
							baseBoat.net.ID.ToString(),
							baseBoat.ShortPrefabName,
							baseBoat.transform.position.ToString(),
							text,
							driftStatus
						});
					}
				}
				if (array.Length == 0)
				{
					args.ReplyWith("No boats in world");
				}
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x040087CF RID: 34767
		[ServerVar]
		[Help("how long until boat corpses despawn (excluding tugboat - use tugboat_corpse_seconds)")]
		public static float boat_corpse_seconds = 300f;

		// Token: 0x040087D0 RID: 34768
		[ServerVar]
		public static bool disable_wheels_when_sleeping = true;

		// Token: 0x040087D1 RID: 34769
		[ServerVar]
		public static float world_boundary_force_start_distance = 100f;

		// Token: 0x040087D2 RID: 34770
		[ServerVar]
		public static float deepseaportal_boundary_force_start_distance = 5f;

		// Token: 0x040087D3 RID: 34771
		[ServerVar]
		public static float world_boundary_force_offset = 25f;

		// Token: 0x040087D4 RID: 34772
		[ServerVar(Help = "If true, trains always explode when destroyed, and hitting a barrier always destroys the train immediately. Default: false")]
		public static bool cinematictrains = false;

		// Token: 0x040087D5 RID: 34773
		[ServerVar(Help = "Determines whether trains stop automatically when there's no-one on them. Default: false")]
		public static bool trainskeeprunning = false;

		// Token: 0x040087D6 RID: 34774
		[ServerVar(Help = "Determines whether modular cars turn into wrecks when destroyed, or just immediately gib. Default: true")]
		public static bool carwrecks = true;

		// Token: 0x040087D7 RID: 34775
		[ServerVar(Help = "Determines whether vehicles drop storage items when destroyed. Default: true")]
		public static bool vehiclesdroploot = true;
	}
}
