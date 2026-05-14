using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017BF RID: 6079
	[ConsoleSystem.Factory("spawn")]
	public class Spawn : ConsoleSystem
	{
		// Token: 0x06008D4E RID: 36174 RVA: 0x0032699C File Offset: 0x00324B9C
		[ServerVar]
		public static void fill_populations(ConsoleSystem.Arg args)
		{
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				SingletonComponent<global::SpawnHandler>.Instance.FillPopulations();
			}
		}

		// Token: 0x06008D4F RID: 36175 RVA: 0x003269B4 File Offset: 0x00324BB4
		[ServerVar]
		public static void delete_populations(ConsoleSystem.Arg args)
		{
			if (!args.HasArgs(1))
			{
				args.ReplyWith("Usage: delete_populations <population_name> ...");
				return;
			}
			foreach (string name in args.Args)
			{
				global::SpawnHandler instance = SingletonComponent<global::SpawnHandler>.Instance;
				if (instance != null)
				{
					instance.DeletePopulation(name);
				}
			}
		}

		// Token: 0x06008D50 RID: 36176 RVA: 0x00326A00 File Offset: 0x00324C00
		[ServerVar]
		public static void delete_all_populations(ConsoleSystem.Arg args)
		{
			global::SpawnHandler instance = SingletonComponent<global::SpawnHandler>.Instance;
			if (instance == null)
			{
				return;
			}
			instance.DeleteAllPopulations();
		}

		// Token: 0x06008D51 RID: 36177 RVA: 0x00326A14 File Offset: 0x00324C14
		[ServerVar(Help = "<iterations> - Simulates a number of iterations on the closest loot container and sums up the items spawned")]
		public static void simulate_loot(ConsoleSystem.Arg args)
		{
			global::BasePlayer player = args.Player();
			if (player == null)
			{
				args.ReplyWith("Must be called from player");
				return;
			}
			int num = Mathf.Clamp(args.GetInt(0, 100), 1, 10000);
			List<global::LootContainer> list = new List<global::LootContainer>();
			global::Vis.Entities<global::LootContainer>(player.transform.position, 5f, list, -1, QueryTriggerInteraction.Ignore);
			global::LootContainer lootContainer = (from x in list
			orderby Vector3.Distance(player.transform.position, x.transform.position)
			select x).FirstOrDefault<global::LootContainer>();
			if (lootContainer == null)
			{
				args.ReplyWith("No loot container found");
				return;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			for (int i = 0; i < num; i++)
			{
				lootContainer.inventory.Clear();
				global::ItemManager.DoRemoves(false);
				lootContainer.PopulateLoot();
				foreach (global::Item item in lootContainer.inventory.itemList)
				{
					if (item != null)
					{
						int num2;
						dictionary.TryGetValue(item.info.shortname, out num2);
						dictionary[item.info.shortname] = num2 + item.amount;
					}
				}
			}
			int totalWidth = dictionary.Max((KeyValuePair<string, int> x) => x.Key.Length);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Simulated loot from {0} {1}:", num, lootContainer.ShortPrefabName));
			foreach (KeyValuePair<string, int> keyValuePair in from x in dictionary
			orderby x.Value descending
			select x)
			{
				stringBuilder.AppendLine(string.Format("{0} : {1}", keyValuePair.Key.PadRight(totalWidth), keyValuePair.Value));
			}
			args.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008D52 RID: 36178 RVA: 0x00326C44 File Offset: 0x00324E44
		[ServerVar]
		public static void fill_groups(ConsoleSystem.Arg args)
		{
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				SingletonComponent<global::SpawnHandler>.Instance.FillGroups();
			}
		}

		// Token: 0x06008D53 RID: 36179 RVA: 0x00326C5C File Offset: 0x00324E5C
		[ServerVar]
		public static void fill_individuals(ConsoleSystem.Arg args)
		{
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				SingletonComponent<global::SpawnHandler>.Instance.FillIndividuals();
			}
		}

		// Token: 0x06008D54 RID: 36180 RVA: 0x00326C74 File Offset: 0x00324E74
		[ServerVar]
		public static void report(ConsoleSystem.Arg args)
		{
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				bool @bool = args.GetBool(0, false);
				string @string = args.GetString(1, null);
				args.ReplyWith(SingletonComponent<global::SpawnHandler>.Instance.GetReport(@bool, @string));
				return;
			}
			args.ReplyWith("No spawn handler found.");
		}

		// Token: 0x06008D55 RID: 36181 RVA: 0x00326CC0 File Offset: 0x00324EC0
		[ServerVar]
		public static void dump_map(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(0, "");
			int @int = args.GetInt(1, 100);
			int num;
			int num2;
			SingletonComponent<global::SpawnHandler>.Instance.GenerateDebugMaps(@string, @int, out num, out num2);
			args.ReplyWith(string.Format("Would spawn {0} prefabs, ran {1} attempts", num, num2));
		}

		// Token: 0x06008D56 RID: 36182 RVA: 0x00326D10 File Offset: 0x00324F10
		[ServerVar]
		public static void scalars(ConsoleSystem.Arg args)
		{
			bool flag = args.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("Type");
				textTable.AddColumn("Value");
				textTable.AddRow(new string[]
				{
					"Player Fraction",
					global::SpawnHandler.PlayerFraction().ToString()
				});
				textTable.AddRow(new string[]
				{
					"Player Excess",
					global::SpawnHandler.PlayerExcess().ToString()
				});
				textTable.AddRow(new string[]
				{
					"Population Rate",
					global::SpawnHandler.PlayerLerp(Spawn.min_rate, Spawn.max_rate).ToString()
				});
				textTable.AddRow(new string[]
				{
					"Population Density",
					global::SpawnHandler.PlayerLerp(Spawn.min_density, Spawn.max_density).ToString()
				});
				textTable.AddRow(new string[]
				{
					"Group Rate",
					global::SpawnHandler.PlayerScale(Spawn.player_scale).ToString()
				});
				args.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008D57 RID: 36183 RVA: 0x00326E60 File Offset: 0x00325060
		[ServerVar]
		public static void cargoshipevent(ConsoleSystem.Arg args)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/content/vehicles/boats/cargoship/cargoshiptest.prefab", default(Vector3), default(Quaternion), true);
			if (baseEntity != null)
			{
				baseEntity.SendMessage("TriggeredEventSpawn", SendMessageOptions.DontRequireReceiver);
				baseEntity.Spawn();
				args.ReplyWith("Cargo ship event has been started");
				return;
			}
			args.ReplyWith("Couldn't find cargo ship prefab - maybe it has been renamed?");
		}

		// Token: 0x06008D58 RID: 36184 RVA: 0x00326EC4 File Offset: 0x003250C4
		[ServerVar]
		public static void ch47event(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!global::CH47LandingZone.HasAnyLandingZones)
			{
				args.ReplyWith("Couldn't find any landing zones for CH47. Not starting the event");
				return;
			}
			int @int = args.GetInt(0, 300);
			if (global::CH47ReinforcementListener.TryCall("assets/Prefabs/NPC/CH47/ch47scientists.entity.prefab", basePlayer.transform.position, (float)@int))
			{
				args.ReplyWith(string.Format("CH47 event has been started at a distance of {0}m", @int));
				return;
			}
			args.ReplyWith("Couldn't start CH47 event");
		}

		// Token: 0x06008D59 RID: 36185 RVA: 0x00326F40 File Offset: 0x00325140
		[ServerVar]
		public static void cargoshipdockingtest(ConsoleSystem.Arg args)
		{
			if (global::CargoShip.TotalAvailableHarborDockingPaths == 0)
			{
				args.ReplyWith("No valid harbor dock points");
				return;
			}
			int num = args.GetInt(0, 0);
			num = Mathf.Clamp(num, 0, global::CargoShip.TotalAvailableHarborDockingPaths);
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/content/vehicles/boats/cargoship/cargoshiptest.prefab", default(Vector3), default(Quaternion), true);
			if (baseEntity != null)
			{
				baseEntity.SendMessage("TriggeredEventSpawnDockingTest", num, SendMessageOptions.DontRequireReceiver);
				baseEntity.Spawn();
				args.ReplyWith("Cargo ship event has been started");
				return;
			}
			args.ReplyWith("Couldn't find cargo ship prefab - maybe it has been renamed?");
		}

		// Token: 0x06008D5A RID: 36186 RVA: 0x00326FD4 File Offset: 0x003251D4
		[ServerVar]
		public static void svShieldDummy(ConsoleSystem.Arg arg)
		{
			Vector3 vector = arg.GetVector3(0, default(Vector3));
			Vector3 vector2 = arg.GetVector3(1, default(Vector3));
			bool @bool = arg.GetBool(2, false);
			global::BasePlayer basePlayer = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", vector, Quaternion.Euler(vector2), true) as global::BasePlayer;
			basePlayer.Spawn();
			Inventory.SavedLoadout savedLoadout;
			if (Inventory.LoadLoadout("Shields", out savedLoadout))
			{
				savedLoadout.LoadItemsOnTo(basePlayer);
				if (!@bool)
				{
					Inventory.EquipItemInSlot(basePlayer, 0);
					return;
				}
				Inventory.EquipItemInSlot(basePlayer, -1);
			}
		}

		// Token: 0x040087A1 RID: 34721
		[ServerVar]
		public static float min_rate = 0.5f;

		// Token: 0x040087A2 RID: 34722
		[ServerVar]
		public static float max_rate = 1f;

		// Token: 0x040087A3 RID: 34723
		[ServerVar]
		public static float min_density = 0.5f;

		// Token: 0x040087A4 RID: 34724
		[ServerVar]
		public static float max_density = 1f;

		// Token: 0x040087A5 RID: 34725
		[ServerVar]
		public static float player_base = 100f;

		// Token: 0x040087A6 RID: 34726
		[ServerVar]
		public static float player_scale = 2f;

		// Token: 0x040087A7 RID: 34727
		[ServerVar]
		public static bool respawn_populations = true;

		// Token: 0x040087A8 RID: 34728
		[ServerVar]
		public static bool respawn_groups = true;

		// Token: 0x040087A9 RID: 34729
		[ServerVar]
		public static bool respawn_individuals = true;

		// Token: 0x040087AA RID: 34730
		[ServerVar]
		public static float tick_populations = 60f;

		// Token: 0x040087AB RID: 34731
		[ServerVar]
		public static float tick_individuals = 300f;

		// Token: 0x040087AC RID: 34732
		[ServerVar(Help = "When scaling loot respawn rates by population, this will be considered the 'max' population, preventing loot speeding up if player counts are above this")]
		public static int population_cap_rate = 300;

		// Token: 0x040087AD RID: 34733
		[ServerVar(Help = "If set the loot spawn system will consider this the player count, not the actual player count. Useful for testing")]
		public static int loot_population_test = 0;
	}
}
