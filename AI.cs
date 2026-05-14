using System;
using Rust.Ai;
using Rust.Ai.Gen2;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200171C RID: 5916
	[ConsoleSystem.Factory("ai")]
	public class AI : ConsoleSystem
	{
		// Token: 0x060088BA RID: 35002 RVA: 0x0030A4F4 File Offset: 0x003086F4
		[ServerVar]
		public static void showState(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null)
			{
				basePlayer.ToggleShowFSMStateDebugInfo();
			}
		}

		// Token: 0x060088BB RID: 35003 RVA: 0x0030A514 File Offset: 0x00308714
		[ServerVar]
		public static void sleepwakestats(ConsoleSystem.Arg args)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
			{
				if (!(aiinformationZone == null) && aiinformationZone.ShouldSleepAI)
				{
					num++;
					if (aiinformationZone.Sleeping)
					{
						num2++;
						num3 += aiinformationZone.SleepingCount;
					}
				}
			}
			args.ReplyWith(string.Concat(new string[]
			{
				"Sleeping AIZs: ",
				num2.ToString(),
				" / ",
				num.ToString(),
				". Total sleeping ents: ",
				num3.ToString()
			}));
		}

		// Token: 0x060088BC RID: 35004 RVA: 0x0030A5DC File Offset: 0x003087DC
		[ServerVar]
		public static void wakesleepingai(ConsoleSystem.Arg args)
		{
			int num = 0;
			int num2 = 0;
			foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
			{
				if (!(aiinformationZone == null) && aiinformationZone.ShouldSleepAI && aiinformationZone.Sleeping)
				{
					num++;
					num2 += aiinformationZone.SleepingCount;
					aiinformationZone.WakeAI();
				}
			}
			args.ReplyWith(string.Concat(new string[]
			{
				"Woke ",
				num.ToString(),
				" sleeping AIZs containing ",
				num2.ToString(),
				" sleeping entities."
			}));
		}

		// Token: 0x060088BD RID: 35005 RVA: 0x0030A694 File Offset: 0x00308894
		[ServerVar]
		public static void brainstats(ConsoleSystem.Arg args)
		{
			int num = global::BaseEntity.Util.FindAll<Rust.Ai.Gen2.BaseNPC2>().Length;
			int num2 = global::AnimalBrain.Count + global::ScientistBrain.Count + global::PetBrain.Count;
			args.ReplyWith(string.Format("Animal: {0}. Scientist: {1}. Pet: {2}. NPC2:{3}. Total: {4}", new object[]
			{
				global::AnimalBrain.Count,
				global::ScientistBrain.Count,
				global::PetBrain.Count,
				num,
				num2
			}));
		}

		// Token: 0x060088BE RID: 35006 RVA: 0x0030A70C File Offset: 0x0030890C
		[ServerVar]
		public static void aizonestats(ConsoleSystem.Arg args)
		{
			args.ReplyWith("AIInformationZone count: " + global::AIInformationZone.zones.Count.ToString());
		}

		// Token: 0x060088BF RID: 35007 RVA: 0x0030A73C File Offset: 0x0030893C
		[ServerVar]
		public static void killscientists(ConsoleSystem.Arg args)
		{
			global::ScientistNPC[] array = global::BaseEntity.Util.FindAll<global::ScientistNPC>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
			global::TunnelDweller[] array2 = global::BaseEntity.Util.FindAll<global::TunnelDweller>();
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
			foreach (Rust.Ai.Gen2.BaseNPC2 baseNPC in global::BaseEntity.Util.FindAll<Rust.Ai.Gen2.BaseNPC2>())
			{
				if (!baseNPC.IsAnimal)
				{
					baseNPC.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x060088C0 RID: 35008 RVA: 0x0030A7B0 File Offset: 0x003089B0
		[ServerVar]
		public static void killanimals(ConsoleSystem.Arg args)
		{
			global::BaseAnimalNPC[] array = global::BaseEntity.Util.FindAll<global::BaseAnimalNPC>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill(global::BaseNetworkable.DestroyMode.None);
			}
			foreach (Rust.Ai.Gen2.BaseNPC2 baseNPC in global::BaseEntity.Util.FindAll<Rust.Ai.Gen2.BaseNPC2>())
			{
				if (baseNPC.IsAnimal)
				{
					baseNPC.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}

		// Token: 0x060088C1 RID: 35009 RVA: 0x0030A804 File Offset: 0x00308A04
		[ServerVar(Help = "Add a player (or command user if no player is specified) to the AIs ignore list.")]
		public static void addignoreplayer(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer;
			if (!args.HasArgs(1))
			{
				basePlayer = args.Player();
			}
			else
			{
				basePlayer = args.GetPlayerOrSleeper(0);
			}
			if (basePlayer == null || basePlayer.net == null || basePlayer.net.connection == null)
			{
				args.ReplyWith("Player not found.");
				return;
			}
			Rust.Ai.SimpleAIMemory.AddIgnorePlayer(basePlayer);
		}

		// Token: 0x060088C2 RID: 35010 RVA: 0x0030A860 File Offset: 0x00308A60
		[ServerVar(Help = "Remove a player (or command user if no player is specified) from the AIs ignore list.")]
		public static void removeignoreplayer(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer;
			if (!args.HasArgs(1))
			{
				basePlayer = args.Player();
			}
			else
			{
				basePlayer = args.GetPlayerOrSleeper(0);
			}
			if (basePlayer == null || basePlayer.net == null || basePlayer.net.connection == null)
			{
				args.ReplyWith("Player not found.");
				return;
			}
			Rust.Ai.SimpleAIMemory.RemoveIgnorePlayer(basePlayer);
		}

		// Token: 0x060088C3 RID: 35011 RVA: 0x0030A8BC File Offset: 0x00308ABC
		[ServerVar(Help = "Remove all players from the AIs ignore list.")]
		public static void clearignoredplayers(ConsoleSystem.Arg args)
		{
			Rust.Ai.SimpleAIMemory.ClearIgnoredPlayers();
		}

		// Token: 0x060088C4 RID: 35012 RVA: 0x0030A8C4 File Offset: 0x00308AC4
		[ServerVar(Help = "Print a lost of all the players in the AI ignore list.")]
		public static void printignoredplayers(ConsoleSystem.Arg args)
		{
			args.ReplyWith(Rust.Ai.SimpleAIMemory.GetIgnoredPlayers());
		}

		// Token: 0x060088C5 RID: 35013 RVA: 0x0030A8D4 File Offset: 0x00308AD4
		[ServerVar(Help = "The time it takes for a NPC to fully notice a player standing right in front of them, in seconds.")]
		public static void SetNpcReactionTime(ConsoleSystem.Arg args)
		{
			AI.npcReactionTime = Mathf.Clamp(args.GetFloat(0, 0.65f), 0.001f, 5f);
			args.ReplyWith(string.Format("NPC reaction time set to {0} seconds.", AI.npcReactionTime));
		}

		// Token: 0x060088C6 RID: 35014 RVA: 0x0030A910 File Offset: 0x00308B10
		public static float TickDelta()
		{
			return 1f / AI.tickrate;
		}

		// Token: 0x060088C7 RID: 35015 RVA: 0x0030A920 File Offset: 0x00308B20
		[ServerVar]
		public static void selectNPCLookatServer(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x060088C8 RID: 35016 RVA: 0x0030A924 File Offset: 0x00308B24
		[ServerVar]
		public static void showDistributions(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x04008337 RID: 33591
		[ReplicatedVar(Saved = true)]
		public static bool allowdesigning = true;

		// Token: 0x04008338 RID: 33592
		[ReplicatedVar]
		public static bool npcBarksEnabled = false;

		// Token: 0x04008339 RID: 33593
		public const float showCommandsRefreshInterval = 0.1f;

		// Token: 0x0400833A RID: 33594
		public const float animFadeDuration = 0.25f;

		// Token: 0x0400833B RID: 33595
		[ServerVar]
		public static bool think = true;

		// Token: 0x0400833C RID: 33596
		[ServerVar]
		public static bool navthink = true;

		// Token: 0x0400833D RID: 33597
		[ServerVar]
		public static bool ignoreplayers = false;

		// Token: 0x0400833E RID: 33598
		[ServerVar]
		public static bool effectaiweapons = false;

		// Token: 0x0400833F RID: 33599
		[ServerVar]
		public static bool groups = true;

		// Token: 0x04008340 RID: 33600
		[ServerVar]
		public static bool spliceupdates = true;

		// Token: 0x04008341 RID: 33601
		[ServerVar]
		public static bool setdestinationsamplenavmesh = true;

		// Token: 0x04008342 RID: 33602
		[ServerVar]
		public static bool usecalculatepath = true;

		// Token: 0x04008343 RID: 33603
		[ServerVar]
		public static bool usesetdestinationfallback = true;

		// Token: 0x04008344 RID: 33604
		[ServerVar]
		public static bool npcswimming = true;

		// Token: 0x04008345 RID: 33605
		[ServerVar]
		public static bool accuratevisiondistance = true;

		// Token: 0x04008346 RID: 33606
		[ServerVar]
		public static bool move = true;

		// Token: 0x04008347 RID: 33607
		[ServerVar]
		public static bool usegrid = true;

		// Token: 0x04008348 RID: 33608
		[ServerVar]
		public static bool sleepwake = true;

		// Token: 0x04008349 RID: 33609
		[ServerVar]
		public static float sensetime = 1f;

		// Token: 0x0400834A RID: 33610
		[ServerVar]
		public static float frametime = 5f;

		// Token: 0x0400834B RID: 33611
		[ServerVar]
		public static int ocean_patrol_path_iterations = 100000;

		// Token: 0x0400834C RID: 33612
		[ServerVar(Help = "If npc_enable is set to false then npcs won't spawn. (default: true)")]
		public static bool npc_enable = true;

		// Token: 0x0400834D RID: 33613
		[ServerVar(Help = "npc_max_population_military_tunnels defines the size of the npc population at military tunnels. (default: 3)")]
		public static int npc_max_population_military_tunnels = 3;

		// Token: 0x0400834E RID: 33614
		[ServerVar(Help = "npc_spawn_per_tick_max_military_tunnels defines how many can maximum spawn at once at military tunnels. (default: 1)")]
		public static int npc_spawn_per_tick_max_military_tunnels = 1;

		// Token: 0x0400834F RID: 33615
		[ServerVar(Help = "npc_spawn_per_tick_min_military_tunnels defineshow many will minimum spawn at once at military tunnels. (default: 1)")]
		public static int npc_spawn_per_tick_min_military_tunnels = 1;

		// Token: 0x04008350 RID: 33616
		[ServerVar(Help = "npc_respawn_delay_max_military_tunnels defines the maximum delay between spawn ticks at military tunnels. (default: 1920)")]
		public static float npc_respawn_delay_max_military_tunnels = 1920f;

		// Token: 0x04008351 RID: 33617
		[ServerVar(Help = "npc_respawn_delay_min_military_tunnels defines the minimum delay between spawn ticks at military tunnels. (default: 480)")]
		public static float npc_respawn_delay_min_military_tunnels = 480f;

		// Token: 0x04008352 RID: 33618
		[ServerVar(Help = "npc_valid_aim_cone defines how close their aim needs to be on target in order to fire. (default: 0.8)")]
		public static float npc_valid_aim_cone = 0.8f;

		// Token: 0x04008353 RID: 33619
		[ServerVar(Help = "npc_valid_mounted_aim_cone defines how close their aim needs to be on target in order to fire while mounted. (default: 0.92)")]
		public static float npc_valid_mounted_aim_cone = 0.92f;

		// Token: 0x04008354 RID: 33620
		[ServerVar(Help = "npc_cover_compromised_cooldown defines how long a cover point is marked as compromised before it's cleared again for selection. (default: 10)")]
		public static float npc_cover_compromised_cooldown = 10f;

		// Token: 0x04008355 RID: 33621
		[ServerVar(Help = "If npc_cover_use_path_distance is set to true then npcs will look at the distance between the cover point and their target using the path between the two, rather than the straight-line distance.")]
		public static bool npc_cover_use_path_distance = true;

		// Token: 0x04008356 RID: 33622
		[ServerVar(Help = "npc_cover_path_vs_straight_dist_max_diff defines what the maximum difference between straight-line distance and path distance can be when evaluating cover points. (default: 2)")]
		public static float npc_cover_path_vs_straight_dist_max_diff = 2f;

		// Token: 0x04008357 RID: 33623
		[ServerVar(Help = "npc_door_trigger_size defines the size of the trigger box on doors that opens the door as npcs walk close to it (default: 1.5)")]
		public static float npc_door_trigger_size = 1.5f;

		// Token: 0x04008358 RID: 33624
		[ServerVar(Help = "npc_patrol_point_cooldown defines the cooldown time on a patrol point until it's available again (default: 5)")]
		public static float npc_patrol_point_cooldown = 5f;

		// Token: 0x04008359 RID: 33625
		[ServerVar(Help = "npc_speed_walk define the speed of an npc when in the walk state, and should be a number between 0 and 1. (Default: 0.18)")]
		public static float npc_speed_walk = 0.18f;

		// Token: 0x0400835A RID: 33626
		[ServerVar(Help = "npc_speed_walk define the speed of an npc when in the run state, and should be a number between 0 and 1. (Default: 0.4)")]
		public static float npc_speed_run = 0.4f;

		// Token: 0x0400835B RID: 33627
		[ServerVar(Help = "npc_speed_walk define the speed of an npc when in the sprint state, and should be a number between 0 and 1. (Default: 1.0)")]
		public static float npc_speed_sprint = 1f;

		// Token: 0x0400835C RID: 33628
		[ServerVar(Help = "npc_speed_walk define the speed of an npc when in the crouched walk state, and should be a number between 0 and 1. (Default: 0.1)")]
		public static float npc_speed_crouch_walk = 0.1f;

		// Token: 0x0400835D RID: 33629
		[ServerVar(Help = "npc_speed_crouch_run define the speed of an npc when in the crouched run state, and should be a number between 0 and 1. (Default: 0.25)")]
		public static float npc_speed_crouch_run = 0.25f;

		// Token: 0x0400835E RID: 33630
		[ServerVar(Help = "npc_alertness_drain_rate define the rate at which we drain the alertness level of an NPC when there are no enemies in sight. (Default: 0.01)")]
		public static float npc_alertness_drain_rate = 0.01f;

		// Token: 0x0400835F RID: 33631
		[ServerVar(Help = "npc_alertness_zero_detection_mod define the threshold of visibility required to detect an enemy when alertness is zero. (Default: 0.5)")]
		public static float npc_alertness_zero_detection_mod = 0.5f;

		// Token: 0x04008360 RID: 33632
		[ServerVar(Help = "defines the chance for scientists to spawn at NPC junkpiles. (Default: 0.1)")]
		public static float npc_junkpilespawn_chance = 0.07f;

		// Token: 0x04008361 RID: 33633
		[ServerVar(Help = "npc_junkpile_dist_aggro_gate define at what range (or closer) a junkpile scientist will get aggressive. (Default: 8)")]
		public static float npc_junkpile_dist_aggro_gate = 8f;

		// Token: 0x04008362 RID: 33634
		[ServerVar(Help = "npc_max_junkpile_count define how many npcs can spawn into the world at junkpiles at the same time (does not include monuments) (Default: 30)")]
		public static int npc_max_junkpile_count = 30;

		// Token: 0x04008363 RID: 33635
		[ServerVar(Help = "If npc_families_no_hurt is true, npcs of the same family won't be able to hurt each other. (default: true)")]
		public static bool npc_families_no_hurt = true;

		// Token: 0x04008364 RID: 33636
		[ServerVar(Help = "If npc_ignore_chairs is true, npcs won't care about seeking out and sitting in chairs. (default: true)")]
		public static bool npc_ignore_chairs = true;

		// Token: 0x04008365 RID: 33637
		[ServerVar(Help = "The rate at which we tick the sensory system. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 5)")]
		public static float npc_sensory_system_tick_rate_multiplier = 5f;

		// Token: 0x04008366 RID: 33638
		[ServerVar(Help = "The rate at which we gather information about available cover points. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 20)")]
		public static float npc_cover_info_tick_rate_multiplier = 20f;

		// Token: 0x04008367 RID: 33639
		[ServerVar(Help = "The rate at which we tick the reasoning system. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 1)")]
		public static float npc_reasoning_system_tick_rate_multiplier = 1f;

		// Token: 0x04008368 RID: 33640
		[ServerVar]
		public static bool npc_check_spawner_is_on_navmesh = true;

		// Token: 0x04008369 RID: 33641
		[ServerVar(Help = "If animal_ignore_food is true, animals will not sense food sources or interact with them (server optimization). (default: true)")]
		public static bool animal_ignore_food = true;

		// Token: 0x0400836A RID: 33642
		[ServerVar(Help = "The modifier by which a silencer reduce the noise that a gun makes when shot. (Default: 0.15)")]
		public static float npc_gun_noise_silencer_modifier = 0.15f;

		// Token: 0x0400836B RID: 33643
		[ServerVar(Help = "If nav_carve_use_building_optimization is true, we attempt to reduce the amount of navmesh carves for a building. (default: false)")]
		public static bool nav_carve_use_building_optimization = false;

		// Token: 0x0400836C RID: 33644
		[ServerVar(Help = "The minimum number of building blocks a building needs to consist of for this optimization to be applied. (default: 25)")]
		public static int nav_carve_min_building_blocks_to_apply_optimization = 25;

		// Token: 0x0400836D RID: 33645
		[ServerVar(Help = "The minimum size we allow a carving volume to be. (default: 2)")]
		public static float nav_carve_min_base_size = 2f;

		// Token: 0x0400836E RID: 33646
		[ServerVar(Help = "The size multiplier applied to the size of the carve volume. The smaller the value, the tighter the skirt around foundation edges, but too small and animals can attack through walls. (default: 4)")]
		public static float nav_carve_size_multiplier = 4f;

		// Token: 0x0400836F RID: 33647
		[ServerVar(Help = "The height of the carve volume. (default: 2)")]
		public static float nav_carve_height = 2f;

		// Token: 0x04008370 RID: 33648
		[ServerVar(Help = "If npc_only_hurt_active_target_in_safezone is true, npcs won't any player other than their actively targeted player when in a safe zone. (default: true)")]
		public static bool npc_only_hurt_active_target_in_safezone = true;

		// Token: 0x04008371 RID: 33649
		[ServerVar(Help = "If npc_use_new_aim_system is true, npcs will miss on purpose on occasion, where the old system would randomize aim cone. (default: true)")]
		public static bool npc_use_new_aim_system = true;

		// Token: 0x04008372 RID: 33650
		[ServerVar(Help = "If npc_use_thrown_weapons is true, npcs will throw grenades, etc. This is an experimental feature. (default: true)")]
		public static bool npc_use_thrown_weapons = true;

		// Token: 0x04008373 RID: 33651
		[ServerVar(Help = "This is multiplied with the max roam range stat of an NPC to determine how far from its spawn point the NPC is allowed to roam. (default: 3)")]
		public static float npc_max_roam_multiplier = 3f;

		// Token: 0x04008374 RID: 33652
		[ServerVar(Help = "This is multiplied with the current alertness (0-10) to decide how long it will take for the NPC to deliberately miss again. (default: 0.33)")]
		public static float npc_alertness_to_aim_modifier = 0.5f;

		// Token: 0x04008375 RID: 33653
		[ServerVar(Help = "The time it takes for the NPC to deliberately miss to the time the NPC tries to hit its target. (default: 1.5)")]
		public static float npc_deliberate_miss_to_hit_alignment_time = 1.5f;

		// Token: 0x04008376 RID: 33654
		[ServerVar(Help = "The offset with which the NPC will maximum miss the target. (default: 1.25)")]
		public static float npc_deliberate_miss_offset_multiplier = 1.25f;

		// Token: 0x04008377 RID: 33655
		[ServerVar(Help = "The percentage away from a maximum miss the randomizer is allowed to travel when shooting to deliberately hit the target (we don't want perfect hits with every shot). (default: 0.85f)")]
		public static float npc_deliberate_hit_randomizer = 0.85f;

		// Token: 0x04008378 RID: 33656
		[ServerVar(Help = "Baseline damage modifier for the new HTN Player NPCs to nerf their damage compared to the old NPCs. (default: 1.15f)")]
		public static float npc_htn_player_base_damage_modifier = 1.15f;

		// Token: 0x04008379 RID: 33657
		[ServerVar(Help = "Spawn NPCs on the Cargo Ship. (default: true)")]
		public static bool npc_spawn_on_cargo_ship = true;

		// Token: 0x0400837A RID: 33658
		[ServerVar(Help = "Spawn NPCs on junkpiles (default: true)")]
		public static bool npc_spawn_on_junkpile = true;

		// Token: 0x0400837B RID: 33659
		[ServerVar(Help = "Spawn NPCs on deep sea islands (default: false)")]
		public static bool npc_spawn_on_deep_sea_islands = true;

		// Token: 0x0400837C RID: 33660
		[ServerVar(Help = "Do any kind of scientists spawn on the map (default: true)")]
		public static bool scientist_spawners_enabled = true;

		// Token: 0x0400837D RID: 33661
		[ServerVar(Help = "npc_htn_player_frustration_threshold defines where the frustration threshold for NPCs go, where they have the opportunity to change to a more aggressive tactic. (default: 3)")]
		public static int npc_htn_player_frustration_threshold = 3;

		// Token: 0x0400837E RID: 33662
		[ServerVar]
		public static bool logIssues = false;

		// Token: 0x0400837F RID: 33663
		[ServerVar]
		public static float tickrate = 5f;

		// Token: 0x04008380 RID: 33664
		[ServerVar(Help = "The angle under which the AI will think it's being watched by another entity")]
		public static float watchedAngle = 50f;

		// Token: 0x04008381 RID: 33665
		[ServerVar(Help = "The angle under which the AI will think it's being aimed at at by a player")]
		public static float aimedAtAngle = 10f;

		// Token: 0x04008382 RID: 33666
		private const float npcDefaultReactionTime = 0.65f;

		// Token: 0x04008383 RID: 33667
		public static float npcReactionTime = 0.65f;

		// Token: 0x04008384 RID: 33668
		[ServerVar]
		public static float npcHealthMultiplier = 1f;

		// Token: 0x04008385 RID: 33669
		public const float minDepthToBeConsideredInWater = 0.3f;

		// Token: 0x04008386 RID: 33670
		[ServerVar]
		public static float defaultInterpolationDelay = 0.1f;
	}
}
