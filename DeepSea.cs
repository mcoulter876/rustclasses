using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200175D RID: 5981
	public class DeepSea : ConsoleSystem
	{
		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06008A56 RID: 35414 RVA: 0x00318120 File Offset: 0x00316320
		// (set) Token: 0x06008A57 RID: 35415 RVA: 0x00318128 File Offset: 0x00316328
		[ServerVar(Help = "Toggles the deep sea. Needs a server restart to take effect. Any saved deep sea entities will be destroyed at the next startup")]
		public static bool enabled
		{
			get
			{
				return DeepSea._enabled;
			}
			set
			{
				DeepSea._enabled = value;
			}
		}

		// Token: 0x06008A58 RID: 35416 RVA: 0x00318130 File Offset: 0x00316330
		[ServerVar]
		public static void enterdeepsea(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				arg.ReplyWith("Deep sea not active, run deepsea.createdeepsea first");
				return;
			}
			global::BasePlayer player = arg.Player();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.MoveToDeepSea(DeepSea.GetEntityToTeleport(player));
		}

		// Token: 0x06008A59 RID: 35417 RVA: 0x00318170 File Offset: 0x00316370
		[ServerVar]
		public static void leavedeepsea(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				arg.ReplyWith("Deep sea not active, run deepsea.createdeepsea first");
				return;
			}
			global::BaseEntity entityToTeleport = DeepSea.GetEntityToTeleport(arg.Player());
			if (entityToTeleport is global::BasePlayer && entityToTeleport.HasParent())
			{
				entityToTeleport.SetParent(null, true, false);
			}
			global::PointEntity<global::DeepSeaManager>.ServerInstance.MoveToMainIsland(entityToTeleport);
		}

		// Token: 0x06008A5A RID: 35418 RVA: 0x003181C8 File Offset: 0x003163C8
		[ServerVar]
		public static void createdeepsea(ConsoleSystem.Arg arg)
		{
			if (!DeepSea.enabled)
			{
				arg.ReplyWith("Can't create deep sea, its disabled. Run deepsea.enabled true first");
				return;
			}
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				arg.ReplyWith("Killing existing deep sea manager");
				global::PointEntity<global::DeepSeaManager>.ServerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			SingletonComponent<global::ServerMgr>.Instance.CreateDeepSea();
			arg.ReplyWith("Deep sea manager entity created");
		}

		// Token: 0x06008A5B RID: 35419 RVA: 0x00318220 File Offset: 0x00316420
		[ServerVar]
		public static void testportalspawnlocation(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				arg.ReplyWith("Deep sea not active, run deepsea.createdeepsea first");
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			Vector3 position = basePlayer.transform.position;
			float @float = arg.GetFloat(0, 25f);
			float float2 = arg.GetFloat(1, 10f);
			bool flag = global::PointEntity<global::DeepSeaManager>.ServerInstance.IsValidPortalSpawnLocation(basePlayer.transform.position, @float, basePlayer);
			basePlayer.SendConsoleCommand(global::DDrawCommand.Sphere(position, float2, flag ? Color.green : Color.red, @float, false, true), Array.Empty<object>());
		}

		// Token: 0x06008A5C RID: 35420 RVA: 0x003182B4 File Offset: 0x003164B4
		private static global::BaseEntity GetEntityToTeleport(global::BasePlayer player)
		{
			if (player.isMounted)
			{
				global::BaseVehicle mountedVehicle = player.GetMountedVehicle();
				if (mountedVehicle != null)
				{
					return mountedVehicle;
				}
			}
			global::BaseEntity parentEntity = player.GetParentEntity();
			if (parentEntity != null)
			{
				if (parentEntity is global::BaseVehicle)
				{
					return parentEntity;
				}
				if (parentEntity is global::SmallRamp || parentEntity is global::Plank || parentEntity is global::BaseLadder)
				{
					global::PlayerBoat playerBoat = parentEntity.GetParentEntity() as global::PlayerBoat;
					if (playerBoat != null)
					{
						return playerBoat;
					}
				}
			}
			return player;
		}

		// Token: 0x06008A5D RID: 35421 RVA: 0x00318328 File Offset: 0x00316528
		[ServerVar]
		public static void spawnislandhere(ConsoleSystem.Arg arg)
		{
			Vector3 position = arg.Player().transform.position.WithY(0f);
			global::GameObjectRef random = global::PointEntity<global::DeepSeaManager>.ServerInstance.islandRefs.GetRandom<global::GameObjectRef>();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.SpawnEntityAt(random.resourcePath, position, Quaternion.identity);
		}

		// Token: 0x06008A5E RID: 35422 RVA: 0x00318378 File Offset: 0x00316578
		[ServerVar]
		public static void spawnghostshiphere(ConsoleSystem.Arg arg)
		{
			Vector3 position = arg.Player().transform.position.WithY(0f);
			global::GameObjectRef random = global::PointEntity<global::DeepSeaManager>.ServerInstance.ghostShipRefs.GetRandom<global::GameObjectRef>();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.SpawnEntityAt(random.resourcePath, position, Quaternion.identity);
		}

		// Token: 0x06008A5F RID: 35423 RVA: 0x003183C8 File Offset: 0x003165C8
		[ServerVar]
		public static void spawnfloatingcityhere(ConsoleSystem.Arg arg)
		{
			Vector3 position = arg.Player().transform.position.WithY(0f);
			global::GameObjectRef random = global::PointEntity<global::DeepSeaManager>.ServerInstance.floatingCityRefs.GetRandom<global::GameObjectRef>();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.SpawnEntityAt(random.resourcePath, position, Quaternion.identity);
		}

		// Token: 0x06008A60 RID: 35424 RVA: 0x00318418 File Offset: 0x00316618
		[ServerVar]
		public static void spawnrhibgrouphere(ConsoleSystem.Arg arg)
		{
			Vector3 vector = arg.Player().transform.position.WithY(0f);
			Vector3 normalized = new Vector3(vector.x, 0f, vector.y).normalized;
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				normalized = (global::DeepSeaManager.DeepSeaBounds.center - new Vector3(vector.x, 0f, vector.y)).normalized;
			}
			Quaternion rot = Quaternion.LookRotation(normalized);
			global::BoatAI.SpawnBoatGroup(new Vector2(vector.x, vector.z), rot, null, true, true);
		}

		// Token: 0x06008A61 RID: 35425 RVA: 0x003184BC File Offset: 0x003166BC
		[ServerVar]
		public static void close(ConsoleSystem.Arg arg)
		{
			global::DeepSeaManager serverInstance = global::PointEntity<global::DeepSeaManager>.ServerInstance;
			if (serverInstance == null)
			{
				arg.ReplyWith("Deep sea not active");
				return;
			}
			if (serverInstance != null)
			{
				if (serverInstance.IsBusy())
				{
					arg.ReplyWith("Deep sea is busy (opening or closing)");
					return;
				}
				if (!serverInstance.IsOpen())
				{
					arg.ReplyWith("Deep sea already closed");
					return;
				}
				serverInstance.CloseDeepSea(false);
				arg.ReplyWith("Closing deep sea...");
			}
		}

		// Token: 0x06008A62 RID: 35426 RVA: 0x00318528 File Offset: 0x00316728
		[ServerVar]
		public static void open(ConsoleSystem.Arg arg)
		{
			global::DeepSeaManager serverInstance = global::PointEntity<global::DeepSeaManager>.ServerInstance;
			if (serverInstance != null)
			{
				if (serverInstance.IsBusy())
				{
					arg.ReplyWith("Deep sea is busy (opening or closing)");
					return;
				}
				if (serverInstance.IsOpen())
				{
					arg.ReplyWith("Deep sea already opened");
					return;
				}
				serverInstance.OpenDeepSea();
				arg.ReplyWith("Opening deep sea...");
			}
		}

		// Token: 0x06008A63 RID: 35427 RVA: 0x00318580 File Offset: 0x00316780
		[ServerVar]
		public static void printState(ConsoleSystem.Arg arg)
		{
			global::DeepSeaManager serverInstance = global::PointEntity<global::DeepSeaManager>.ServerInstance;
			if (serverInstance == null)
			{
				arg.ReplyWith("Deep sea not active, run deepsea.createdeepsea first");
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Open: {0}", serverInstance.IsOpen()));
			stringBuilder.AppendLine(string.Format("Busy: {0}", serverInstance.IsBusy()));
			stringBuilder.AppendLine(string.Format("TimeToNextOpening: {0}", serverInstance.TimeToNextOpening));
			stringBuilder.AppendLine(string.Format("TimeToWipe: {0}", serverInstance.TimeToWipe));
			stringBuilder.AppendLine(string.Format("Portal Direction: {0}", serverInstance.EntrancePortalDirection));
			stringBuilder.AppendLine(string.Format("Radiations: {0}", serverInstance.GetWipeRadiationAmount()));
			stringBuilder.AppendLine("Portals:");
			foreach (global::DeepSeaPortal deepSeaPortal in global::DeepSeaManager.ServerPortals)
			{
				stringBuilder.AppendLine(string.Format("    {0} {1} {2}", deepSeaPortal.PortalMode, deepSeaPortal.name, deepSeaPortal.transform.position));
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A64 RID: 35428 RVA: 0x003186E0 File Offset: 0x003168E0
		[ServerVar]
		public static void settimetowipe(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				float @float = arg.GetFloat(0, 0f);
				global::PointEntity<global::DeepSeaManager>.ServerInstance.SetTimeToWipe(@float);
				arg.ReplyWith(string.Format("Time to wipe set to {0} seconds", @float));
			}
		}

		// Token: 0x06008A65 RID: 35429 RVA: 0x00318728 File Offset: 0x00316928
		[ServerVar]
		public static void settimetonextopening(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				float @float = arg.GetFloat(0, 0f);
				global::PointEntity<global::DeepSeaManager>.ServerInstance.SetTimeToNextOpening(@float);
				arg.ReplyWith(string.Format("Time to next opening set to {0} seconds", @float));
			}
		}

		// Token: 0x06008A66 RID: 35430 RVA: 0x00318770 File Offset: 0x00316970
		[ServerVar]
		public static void printtimetowipe(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				arg.ReplyWith(global::PointEntity<global::DeepSeaManager>.ServerInstance.GetTimeToWipe());
			}
		}

		// Token: 0x06008A67 RID: 35431 RVA: 0x00318794 File Offset: 0x00316994
		[ServerVar]
		public static void printentitycount(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				arg.ReplyWith("Deep sea not active");
				return;
			}
			HashSet<global::BaseEntity> hashSet = Pool.Get<HashSet<global::BaseEntity>>();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.GetAllDeepSeaEntities(hashSet, false);
			int count = hashSet.Count;
			int num = hashSet.OfType<global::BasePlayer>().Count((global::BasePlayer p) => !p.IsNpc);
			int num2 = hashSet.Count((global::BaseEntity e) => e.IsNpc);
			int num3 = hashSet.Count((global::BaseEntity x) => x is global::BaseVehicle);
			int num4 = hashSet.Count((global::BaseEntity x) => x is global::TreeEntity);
			int num5 = hashSet.Count((global::BaseEntity x) => x is global::MetalDetectorSource);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Category",
					"Count"
				});
				textTable.AddRow(new string[]
				{
					"Total Entities",
					count.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Islands",
					global::DeepSeaManager.ServerIslands.Count.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Ghost Ships",
					global::DeepSeaManager.ServerGhostShips.Count.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Floating Cities",
					global::DeepSeaManager.ServerFloatingCities.Count.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Trees",
					num4.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Players",
					num.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Metal Detector Sources",
					num5.ToString()
				});
				IOrderedEnumerable<IGrouping<string, global::BaseEntity>> orderedEnumerable = from g in (from x in hashSet
				where x is global::BaseVehicle
				select x).GroupBy(delegate(global::BaseEntity x)
				{
					if (!string.IsNullOrEmpty(x.ShortPrefabName))
					{
						return x.ShortPrefabName;
					}
					return "unknown";
				})
				orderby g.Count<global::BaseEntity>() descending
				select g;
				textTable.AddRow(new string[]
				{
					"Vehicles",
					num3.ToString()
				});
				foreach (IGrouping<string, global::BaseEntity> grouping in orderedEnumerable)
				{
					textTable.AddRow(new string[]
					{
						"  " + grouping.Key,
						grouping.Count<global::BaseEntity>().ToString()
					});
				}
				IOrderedEnumerable<IGrouping<string, global::BaseEntity>> orderedEnumerable2 = from g in (from x in hashSet
				where x.IsNpc
				select x).GroupBy(delegate(global::BaseEntity x)
				{
					if (!string.IsNullOrEmpty(x.ShortPrefabName))
					{
						return x.ShortPrefabName;
					}
					return "unknown";
				})
				orderby g.Count<global::BaseEntity>() descending
				select g;
				textTable.AddRow(new string[]
				{
					"NPC",
					num2.ToString()
				});
				foreach (IGrouping<string, global::BaseEntity> grouping2 in orderedEnumerable2)
				{
					textTable.AddRow(new string[]
					{
						"  " + grouping2.Key,
						grouping2.Count<global::BaseEntity>().ToString()
					});
				}
				arg.ReplyWith(textTable.ToString());
				Pool.FreeUnmanaged<global::BaseEntity>(ref hashSet);
			}
		}

		// Token: 0x06008A68 RID: 35432 RVA: 0x00318C04 File Offset: 0x00316E04
		[ServerVar]
		public static void printloot(ConsoleSystem.Arg arg)
		{
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				arg.ReplyWith("Deep sea not active");
				return;
			}
			HashSet<global::BaseEntity> hashSet = Pool.Get<HashSet<global::BaseEntity>>();
			global::PointEntity<global::DeepSeaManager>.ServerInstance.GetAllDeepSeaEntities(hashSet, false);
			int num = hashSet.Count((global::BaseEntity x) => x is global::LootContainer);
			int num2 = hashSet.Count((global::BaseEntity x) => x is global::TreeEntity);
			int num3 = hashSet.Count((global::BaseEntity x) => x is global::OreResourceEntity);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Category",
					"Count"
				});
				IOrderedEnumerable<IGrouping<string, global::BaseEntity>> orderedEnumerable = from g in (from x in hashSet
				where x is global::LootContainer
				select x).GroupBy(delegate(global::BaseEntity x)
				{
					if (!string.IsNullOrEmpty(x.ShortPrefabName))
					{
						return x.ShortPrefabName;
					}
					return "unknown";
				})
				orderby g.Count<global::BaseEntity>() descending
				select g;
				textTable.AddRow(new string[]
				{
					"Loot Containers",
					num.ToString()
				});
				foreach (IGrouping<string, global::BaseEntity> grouping in orderedEnumerable)
				{
					textTable.AddRow(new string[]
					{
						"  " + grouping.Key,
						grouping.Count<global::BaseEntity>().ToString()
					});
				}
				textTable.AddRow(new string[]
				{
					"Trees",
					num2.ToString()
				});
				textTable.AddRow(new string[]
				{
					"Ores",
					num3.ToString()
				});
				arg.ReplyWith(textTable.ToString());
				Pool.FreeUnmanaged<global::BaseEntity>(ref hashSet);
			}
		}

		// Token: 0x0400854E RID: 34126
		[ClientVar]
		public static float mainisland_billboard_scale = 1f;

		// Token: 0x0400854F RID: 34127
		[ClientVar]
		public static float islands_billboard_scale = 1f;

		// Token: 0x04008550 RID: 34128
		[ReplicatedVar]
		public static bool block_building = true;

		// Token: 0x04008551 RID: 34129
		[ServerVar]
		public static bool debug_portal_spawnattempts = false;

		// Token: 0x04008552 RID: 34130
		[ServerVar]
		public static bool portals_use_whitelist = true;

		// Token: 0x04008553 RID: 34131
		[ServerVar]
		public static float island_portal_terrain_distance = 750f;

		// Token: 0x04008554 RID: 34132
		private static bool _enabled = true;

		// Token: 0x04008555 RID: 34133
		[ServerVar]
		public static bool logs = false;

		// Token: 0x04008556 RID: 34134
		[ServerVar]
		public static bool boat_drift_deep_sea = false;

		// Token: 0x04008557 RID: 34135
		[ServerVar]
		public static int floatingcity_count = 1;

		// Token: 0x04008558 RID: 34136
		[ServerVar]
		public static float floatingcity_radius = 500f;

		// Token: 0x04008559 RID: 34137
		[ServerVar]
		public static float floatingcity_edgeMargin = 1500f;

		// Token: 0x0400855A RID: 34138
		[ServerVar]
		public static float floatingcity_minDist = 1500f;

		// Token: 0x0400855B RID: 34139
		[ServerVar]
		public static int island_count = 6;

		// Token: 0x0400855C RID: 34140
		[ServerVar]
		public static float island_radius = 300f;

		// Token: 0x0400855D RID: 34141
		[ServerVar]
		public static float island_edgeMargin = 750f;

		// Token: 0x0400855E RID: 34142
		[ServerVar]
		public static float island_minDist = 600f;

		// Token: 0x0400855F RID: 34143
		[ServerVar]
		public static int ghostship_count = 4;

		// Token: 0x04008560 RID: 34144
		[ServerVar]
		public static float ghostship_radius = 80f;

		// Token: 0x04008561 RID: 34145
		[ServerVar]
		public static float ghostship_edgeMargin = 450f;

		// Token: 0x04008562 RID: 34146
		[ServerVar]
		public static float ghostship_minDist = 400f;

		// Token: 0x04008563 RID: 34147
		[ServerVar]
		public static int rhib_count = 4;

		// Token: 0x04008564 RID: 34148
		[ServerVar]
		public static float rhib_radius = 10f;

		// Token: 0x04008565 RID: 34149
		[ServerVar]
		public static float rhib_edgeMargin = 1150f;

		// Token: 0x04008566 RID: 34150
		[ServerVar]
		public static float rhib_minDist = 300f;

		// Token: 0x04008567 RID: 34151
		[ServerVar]
		public static int hackablecrate_count = 1;

		// Token: 0x04008568 RID: 34152
		[ReplicatedVar(Help = "0 Map-based, 1 North, 2 East, 3 South, 4 West ")]
		public static int forceEntrancePortalDirection = 0;

		// Token: 0x04008569 RID: 34153
		[ReplicatedVar(Help = "Duration in seconds of the deep sea wipe")]
		public static float wipeDuration = 10800f;

		// Token: 0x0400856A RID: 34154
		[ReplicatedVar(Help = "Seconds before a deep sea re-opens after closing")]
		public static float wipeCooldown = 5400f;

		// Token: 0x0400856B RID: 34155
		[ReplicatedVar(Help = "Duration in seconds of the final wipe phase, bad weather kicking in etc")]
		public static float wipeEndPhaseDuration = 1800f;

		// Token: 0x0400856C RID: 34156
		[ReplicatedVar(Help = "Seconds before radiation starts to ramp in before the deep sea wipe")]
		public static float wipeRadiationPhaseDuration = 300f;
	}
}
