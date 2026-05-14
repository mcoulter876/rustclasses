using System;

namespace ConVar
{
	// Token: 0x0200172E RID: 5934
	[ConsoleSystem.Factory("antihack")]
	public class AntiHack : ConsoleSystem
	{
		// Token: 0x040083E8 RID: 33768
		[Help("collider margin when checking for noclipping on dismount")]
		[ReplicatedVar(Default = "0.22")]
		public static float noclip_margin_dismount = 0.22f;

		// Token: 0x040083E9 RID: 33769
		[Help("collider backtracking when checking for noclipping")]
		[ReplicatedVar(Default = "0.01")]
		public static float noclip_backtracking = 0.01f;

		// Token: 0x040083EA RID: 33770
		[Help("report violations to the anti cheat backend")]
		[ServerVar]
		public static bool reporting = false;

		// Token: 0x040083EB RID: 33771
		[Help("are admins allowed to use their admin cheat")]
		[ServerVar]
		public static bool admincheat = true;

		// Token: 0x040083EC RID: 33772
		[ServerVar]
		[Help("use antihack to verify object placement by players")]
		public static bool objectplacement = true;

		// Token: 0x040083ED RID: 33773
		[Help("use antihack to verify model state sent by players")]
		[ServerVar]
		public static bool modelstate = true;

		// Token: 0x040083EE RID: 33774
		[Help("whether or not to force the position on the client")]
		[ServerVar]
		public static bool forceposition = true;

		// Token: 0x040083EF RID: 33775
		[Help("0 == allow RPCs from stalled players, 1 == ignore RPCs from currently stalled players, 2 == ignore RPCs from recently stalled players")]
		[ServerVar]
		public static int rpcstallmode = 1;

		// Token: 0x040083F0 RID: 33776
		[ServerVar]
		[Help("time in seconds before player is no longer treated as wasStalled")]
		public static float rpcstallfade = 2.5f;

		// Token: 0x040083F1 RID: 33777
		[ServerVar]
		[Help("time in seconds we can receive no ticks for before player is considered stalling")]
		public static float rpcstallthreshold = 0.8f;

		// Token: 0x040083F2 RID: 33778
		[ServerVar]
		[Help("0 == users, 1 == admins, 2 == developers")]
		public static int userlevel = 2;

		// Token: 0x040083F3 RID: 33779
		[Help("0 == no enforcement, 1 == kick, 2 == ban (DISABLED)")]
		[ServerVar]
		public static int enforcementlevel = 1;

		// Token: 0x040083F4 RID: 33780
		[ServerVar]
		[Help("max allowed client desync, lower value = more false positives")]
		public static float maxdesync = 0.8f;

		// Token: 0x040083F5 RID: 33781
		[ServerVar]
		[Help("max allowed client tick interval delta time, lower value = more false positives")]
		public static float maxdeltatime = 1f;

		// Token: 0x040083F6 RID: 33782
		[Help("for how many seconds to keep a tick history to use for distance checks")]
		[ServerVar]
		public static float tickhistorytime = 0.5f;

		// Token: 0x040083F7 RID: 33783
		[Help("how much forgiveness to add when checking the distance from the player tick history")]
		[ServerVar]
		public static float tickhistoryforgiveness = 0.1f;

		// Token: 0x040083F8 RID: 33784
		[Help("the rate at which violation values go back down")]
		[ServerVar]
		public static float relaxationrate = 0.1f;

		// Token: 0x040083F9 RID: 33785
		[Help("the time before violation values go back down")]
		[ServerVar]
		public static float relaxationpause = 10f;

		// Token: 0x040083FA RID: 33786
		[ServerVar]
		[Help("violation value above this results in enforcement")]
		public static float maxviolation = 100f;

		// Token: 0x040083FB RID: 33787
		[ServerVar]
		[Help("0 == disabled, 1 == enabled")]
		public static int terrain_protection = 1;

		// Token: 0x040083FC RID: 33788
		[ServerVar]
		[Help("how many slices to subdivide players into for the terrain check")]
		public static int terrain_timeslice = 64;

		// Token: 0x040083FD RID: 33789
		[ServerVar]
		[Help("how far to penetrate the terrain before violating")]
		public static float terrain_padding = 0.3f;

		// Token: 0x040083FE RID: 33790
		[ServerVar]
		[Help("violation penalty to hand out when terrain is detected")]
		public static float terrain_penalty = 100f;

		// Token: 0x040083FF RID: 33791
		[Help("whether or not to kill the player when terrain is detected")]
		[ServerVar]
		public static bool terrain_kill = true;

		// Token: 0x04008400 RID: 33792
		[Help("whether or not to check for player inside geometry like rocks as well as base terrain")]
		[ServerVar]
		public static bool terrain_check_geometry = false;

		// Token: 0x04008401 RID: 33793
		[ServerVar]
		[Help("0 == disabled, 1 == ray, 2 == sphere, 3 == curve")]
		public static int noclip_protection = 3;

		// Token: 0x04008402 RID: 33794
		[ServerVar]
		[Help("whether or not to reject movement when noclip is detected")]
		public static bool noclip_reject = true;

		// Token: 0x04008403 RID: 33795
		[ServerVar]
		[Help("violation penalty to hand out when noclip is detected")]
		public static float noclip_penalty = 0f;

		// Token: 0x04008404 RID: 33796
		[ServerVar]
		[Help("collider margin when checking for noclipping")]
		public static float noclip_margin = 0.09f;

		// Token: 0x04008405 RID: 33797
		[ServerVar]
		[Help("movement curve step size, lower value = less false positives")]
		public static float noclip_stepsize = 0.1f;

		// Token: 0x04008406 RID: 33798
		[ServerVar]
		[Help("movement curve max steps, lower value = more false positives")]
		public static int noclip_maxsteps = 15;

		// Token: 0x04008407 RID: 33799
		[ServerVar]
		[Help("0 == disabled, 1 == simple, 2 == advanced, 3 == vertical swim protection")]
		public static int speedhack_protection = 3;

		// Token: 0x04008408 RID: 33800
		[ServerVar]
		[Help("whether or not to reject movement when speedhack is detected")]
		public static bool speedhack_reject = true;

		// Token: 0x04008409 RID: 33801
		[ServerVar]
		[Help("violation penalty to hand out when speedhack is detected")]
		public static float speedhack_penalty = 0f;

		// Token: 0x0400840A RID: 33802
		[Help("speed threshold to assume speedhacking, lower value = more false positives")]
		[ServerVar]
		public static float speedhack_forgiveness = 2f;

		// Token: 0x0400840B RID: 33803
		[ServerVar]
		[Help("speed threshold to assume speedhacking, lower value = more false positives")]
		public static float speedhack_forgiveness_inertia = 10f;

		// Token: 0x0400840C RID: 33804
		[ServerVar]
		[Help("speed forgiveness when moving down slopes, lower value = more false positives")]
		public static float speedhack_slopespeed = 10f;

		// Token: 0x0400840D RID: 33805
		[ServerVar]
		[Help("0 == disabled, 1 == client, 2 == capsule, 3 == curve")]
		public static int flyhack_protection = 3;

		// Token: 0x0400840E RID: 33806
		[ServerVar]
		[Help("whether or not to reject movement when flyhack is detected")]
		public static bool flyhack_reject = true;

		// Token: 0x0400840F RID: 33807
		[ServerVar]
		[Help("violation penalty to hand out when flyhack is detected")]
		public static float flyhack_penalty = 100f;

		// Token: 0x04008410 RID: 33808
		[Help("distance threshold to assume flyhacking, lower value = more false positives")]
		[ServerVar]
		public static float flyhack_forgiveness_vertical = 1f;

		// Token: 0x04008411 RID: 33809
		[ServerVar]
		[Help("distance threshold to assume flyhacking, lower value = more false positives")]
		public static float flyhack_forgiveness_vertical_inertia = 7f;

		// Token: 0x04008412 RID: 33810
		[ServerVar]
		[Help("distance threshold to assume flyhacking, lower value = more false positives")]
		public static float flyhack_forgiveness_horizontal = 1.5f;

		// Token: 0x04008413 RID: 33811
		[ServerVar]
		[Help("distance threshold to assume flyhacking, lower value = more false positives")]
		public static float flyhack_forgiveness_horizontal_inertia = 10f;

		// Token: 0x04008414 RID: 33812
		[Help("collider downwards extrusion when checking for flyhacking")]
		[ServerVar]
		public static float flyhack_extrusion = 2f;

		// Token: 0x04008415 RID: 33813
		[ServerVar]
		[Help("collider margin when checking for flyhacking")]
		public static float flyhack_margin = 0.1f;

		// Token: 0x04008416 RID: 33814
		[ServerVar]
		[Help("movement curve step size, lower value = less false positives")]
		public static float flyhack_stepsize = 0.1f;

		// Token: 0x04008417 RID: 33815
		[ServerVar]
		[Help("movement curve max steps, lower value = more false positives")]
		public static int flyhack_maxsteps = 15;

		// Token: 0x04008418 RID: 33816
		[ServerVar]
		[Help("Optimizes checks by using cached water info. Originally off")]
		public static bool flyhack_usecachedstate = true;

		// Token: 0x04008419 RID: 33817
		[Help("serverside fall damage, requires flyhack_protection >= 2 for proper functionality")]
		[ServerVar]
		public static bool serverside_fall_damage = false;

		// Token: 0x0400841A RID: 33818
		[Help("0 == disabled, 1 == speed, 2 == speed + entity, 3 == speed + entity + LOS, 4 == speed + entity + LOS + trajectory, 5 == speed + entity + LOS + trajectory + update, 6 == speed + entity + LOS + trajectory + tickhistory")]
		[ServerVar]
		public static int projectile_protection = 6;

		// Token: 0x0400841B RID: 33819
		[ServerVar]
		[Help("violation penalty to hand out when projectile hack is detected")]
		public static float projectile_penalty = 0f;

		// Token: 0x0400841C RID: 33820
		[ServerVar]
		[Help("projectile speed forgiveness in percent, lower value = more false positives")]
		public static float projectile_forgiveness = 0.5f;

		// Token: 0x0400841D RID: 33821
		[ServerVar]
		[Help("projectile server frames to include in delay, lower value = more false positives")]
		public static float projectile_serverframes = 2f;

		// Token: 0x0400841E RID: 33822
		[Help("projectile client frames to include in delay, lower value = more false positives")]
		[ServerVar]
		public static float projectile_clientframes = 2f;

		// Token: 0x0400841F RID: 33823
		[ServerVar]
		[Help("projectile trajectory forgiveness, lower value = more false positives")]
		public static float projectile_trajectory = 2f;

		// Token: 0x04008420 RID: 33824
		[ServerVar]
		[Help("projectile trajectory forgiveness for projectile updates, lower value = more false positives")]
		public static float projectile_trajectory_update = 0.02f;

		// Token: 0x04008421 RID: 33825
		[ServerVar]
		[Help("projectile penetration angle change, lower value = more false positives")]
		public static float projectile_anglechange = 60f;

		// Token: 0x04008422 RID: 33826
		[Help("projectile penetration velocity change, lower value = more false positives")]
		[ServerVar]
		public static float projectile_velocitychange = 1.1f;

		// Token: 0x04008423 RID: 33827
		[Help("projectile desync forgiveness, lower value = more false positives")]
		[ServerVar]
		public static float projectile_desync = 1f;

		// Token: 0x04008424 RID: 33828
		[Help("projectile backtracking when checking for LOS")]
		[ServerVar]
		public static float projectile_backtracking = 0.01f;

		// Token: 0x04008425 RID: 33829
		[Help("line of sight directional forgiveness when checking eye or center position")]
		[ServerVar]
		public static float projectile_losforgiveness = 0.2f;

		// Token: 0x04008426 RID: 33830
		[Help("how often a projectile is allowed to penetrate something before its damage is ignored")]
		[ServerVar]
		public static int projectile_damagedepth = 2;

		// Token: 0x04008427 RID: 33831
		[Help("how often a projectile is allowed to penetrate something before its impact spawn is ignored")]
		[ServerVar]
		public static int projectile_impactspawndepth = 1;

		// Token: 0x04008428 RID: 33832
		[Help("whether or not to include terrain in the projectile LOS checks")]
		[ServerVar]
		public static bool projectile_terraincheck = true;

		// Token: 0x04008429 RID: 33833
		[Help("whether or not to include vehicles in the projectile LOS checks")]
		[ServerVar]
		public static bool projectile_vehiclecheck = true;

		// Token: 0x0400842A RID: 33834
		[ServerVar]
		[Help("whether or not to compensate for the client / server vehicle position offset")]
		public static bool projectile_positionoffset = true;

		// Token: 0x0400842B RID: 33835
		[ServerVar]
		[Help("minimum distance before we verify client projectile distance mismatch, lower value = more false positives")]
		public static float projectile_distance_forgiveness_minimum = 25f;

		// Token: 0x0400842C RID: 33836
		[ServerVar]
		[Help("maximum number of projectile updates to allow before rejecting damage")]
		public static int projectile_update_limit = 4;

		// Token: 0x0400842D RID: 33837
		[Help("0 == disabled, 1 == initiator, 2 == initiator + target, 3 == initiator + target + LOS, 4 == initiator + target + LOS + tickhistory")]
		[ServerVar]
		public static int melee_protection = 4;

		// Token: 0x0400842E RID: 33838
		[Help("violation penalty to hand out when melee hack is detected")]
		[ServerVar]
		public static float melee_penalty = 0f;

		// Token: 0x0400842F RID: 33839
		[Help("melee distance forgiveness in percent, lower value = more false positives")]
		[ServerVar]
		public static float melee_forgiveness = 0.5f;

		// Token: 0x04008430 RID: 33840
		[ServerVar]
		[Help("melee server frames to include in delay, lower value = more false positives")]
		public static float melee_serverframes = 2f;

		// Token: 0x04008431 RID: 33841
		[Help("melee client frames to include in delay, lower value = more false positives")]
		[ServerVar]
		public static float melee_clientframes = 2f;

		// Token: 0x04008432 RID: 33842
		[Help("melee backtracking when checking for LOS")]
		[ServerVar]
		public static float melee_backtracking = 0.01f;

		// Token: 0x04008433 RID: 33843
		[Help("line of sight directional forgiveness when checking eye or center position")]
		[ServerVar]
		public static float melee_losforgiveness = 0.2f;

		// Token: 0x04008434 RID: 33844
		[ServerVar]
		[Help("whether or not to include terrain in the melee LOS checks")]
		public static bool melee_terraincheck = true;

		// Token: 0x04008435 RID: 33845
		[ServerVar]
		[Help("whether or not to include vehicles in the melee LOS checks")]
		public static bool melee_vehiclecheck = true;

		// Token: 0x04008436 RID: 33846
		[Help("0 == disabled, 1 == distance, 2 == distance + LOS, 3 = distance + LOS + altitude, 4 = distance + LOS + altitude + noclip, 5 = distance + LOS + altitude + noclip + history")]
		[ServerVar]
		public static int eye_protection = 4;

		// Token: 0x04008437 RID: 33847
		[ServerVar]
		[Help("violation penalty to hand out when eye hack is detected")]
		public static float eye_penalty = 0f;

		// Token: 0x04008438 RID: 33848
		[ServerVar]
		[Help("eye distance forgiveness, lower value = more false positives")]
		public static float eye_forgiveness = 0.4f;

		// Token: 0x04008439 RID: 33849
		[ServerVar]
		[Help("eye distance forgiveness for parented or mounted players, lower value = more false positives")]
		public static float eye_distance_parented_mounted_forgiveness = 2f;

		// Token: 0x0400843A RID: 33850
		[Help("eye server frames to include in delay, lower value = more false positives")]
		[ServerVar]
		public static float eye_serverframes = 2f;

		// Token: 0x0400843B RID: 33851
		[Help("eye client frames to include in delay, lower value = more false positives")]
		[ServerVar]
		public static float eye_clientframes = 2f;

		// Token: 0x0400843C RID: 33852
		[ServerVar]
		[Help("whether or not to include terrain in the eye LOS checks")]
		public static bool eye_terraincheck = true;

		// Token: 0x0400843D RID: 33853
		[ServerVar]
		[Help("whether or not to include vehicles in the eye LOS checks")]
		public static bool eye_vehiclecheck = true;

		// Token: 0x0400843E RID: 33854
		[ServerVar]
		[Help("distance at which to start testing eye noclipping")]
		public static float eye_noclip_cutoff = 0.06f;

		// Token: 0x0400843F RID: 33855
		[Help("collider margin when checking for noclipping")]
		[ServerVar]
		public static float eye_noclip_margin = 0.25f;

		// Token: 0x04008440 RID: 33856
		[Help("collider backtracking when checking for noclipping")]
		[ServerVar]
		public static float eye_noclip_backtracking = 0.01f;

		// Token: 0x04008441 RID: 33857
		[Help("line of sight sphere cast radius, 0 == raycast")]
		[ServerVar]
		public static float eye_losradius = 0.158f;

		// Token: 0x04008442 RID: 33858
		[Help("violation penalty to hand out when eye history mismatch is detected")]
		[ServerVar]
		public static float eye_history_penalty = 100f;

		// Token: 0x04008443 RID: 33859
		[ServerVar]
		[Help("how much forgiveness to add when checking the distance between player tick history and player eye history")]
		public static float eye_history_forgiveness = 0.1f;

		// Token: 0x04008444 RID: 33860
		[ServerVar]
		[Help("maximum distance an impact effect can be from the entities bounds")]
		public static float impact_effect_distance_forgiveness = 0.45f;

		// Token: 0x04008445 RID: 33861
		[Help("line of sight sphere cast radius, 0 == raycast")]
		[ServerVar]
		public static float build_losradius = 0.01f;

		// Token: 0x04008446 RID: 33862
		[ServerVar]
		[Help("line of sight sphere cast radius, 0 == raycast")]
		public static float build_losradius_sleepingbag = 0.3f;

		// Token: 0x04008447 RID: 33863
		[ServerVar]
		[Help("whether or not to include terrain in the build LOS checks")]
		public static bool build_terraincheck = true;

		// Token: 0x04008448 RID: 33864
		[ServerVar]
		[Help("whether or not to include vehicles in the build LOS checks")]
		public static bool build_vehiclecheck = true;

		// Token: 0x04008449 RID: 33865
		[ServerVar]
		[Help("whether or not to check for building being done on the wrong side of something (e.g. inside rocks). 0 = Disabled, 1 = Info only, 2 = Enabled")]
		public static int build_inside_check = 2;

		// Token: 0x0400844A RID: 33866
		[ServerVar]
		[Help("the maximum distance we check for for inside mesh")]
		public static float mesh_inside_check_distance = 50f;

		// Token: 0x0400844B RID: 33867
		[ServerVar]
		[Help("use the older, simpler is inside check. has several loopholes that aren't properly catered to")]
		public static bool use_legacy_mesh_inside_check = true;

		// Token: 0x0400844C RID: 33868
		[ServerVar]
		[Help("whether or not to ensure players are always networked to server administrators")]
		public static bool server_occlusion_admin_bypass = false;

		// Token: 0x0400844D RID: 33869
		[Help("number of blocked grids permitted before line-of-sight fails")]
		[ServerVar]
		public static int server_occlusion_blocked_grid_threshold = 0;

		// Token: 0x0400844E RID: 33870
		[Help("number of neighbour checks permitted before line-of-sight fails")]
		[ServerVar]
		public static int server_occlusion_neighbour_threshold = 2;

		// Token: 0x0400844F RID: 33871
		[Help("whether to use server occlusion caching")]
		[ServerVar]
		public static bool server_occlusion_caching = true;

		// Token: 0x04008450 RID: 33872
		[ServerVar]
		[Help("whether to save sub grid for map to a file on first time init, faster subsequent server launching")]
		public static bool server_occlusion_save_grid = true;

		// Token: 0x04008451 RID: 33873
		[ServerVar]
		[Help("whether to use neighbour threshold limitations")]
		public static bool server_occlusion_use_neighbour_thresholds = false;

		// Token: 0x04008452 RID: 33874
		[Help("whether or not to skip the line-of-sight process, this will effectively disable server occlusion")]
		[ServerVar]
		public static bool server_occlusion_disable_los = false;

		// Token: 0x04008453 RID: 33875
		[Help("whether or not to skip the line-of-sight process for sleepers")]
		[ServerVar]
		public static bool server_occlusion_disable_sleeper_los = false;

		// Token: 0x04008454 RID: 33876
		[ServerVar]
		[Help("How far a player is allowed to move in a single tick")]
		public static float tick_max_distance = 1.1f;

		// Token: 0x04008455 RID: 33877
		[ServerVar]
		[Help("How far a player is allowed to move in a single tick when falling")]
		public static float tick_max_distance_falling = 4f;

		// Token: 0x04008456 RID: 33878
		[ServerVar]
		[Help("How far a player is allowed to move in a single tick when parented")]
		public static float tick_max_distance_parented = 3f;

		// Token: 0x04008457 RID: 33879
		[Help("Whether or not to enable additional tick validation measures")]
		[ServerVar]
		public static bool tick_buffer_preventions = true;

		// Token: 0x04008458 RID: 33880
		[Help("How many seconds worth of ticks can be sent before server tick finalizing before we revert to noclip_protection 2")]
		[ServerVar]
		public static float tick_buffer_noclip_threshold = 2f;

		// Token: 0x04008459 RID: 33881
		[Help("How many seconds worth of ticks can be sent before server tick finalizing before we reject movement")]
		[ServerVar]
		public static float tick_buffer_reject_threshold = 3f;

		// Token: 0x0400845A RID: 33882
		[Help("How long it should take for a server to process a frame before we decide to skip additional tick validation measures")]
		[ServerVar]
		public static float tick_buffer_server_lag_threshold = 0.3f;

		// Token: 0x0400845B RID: 33883
		[ServerVar]
		[Help("How far a player is allowed to move in forgiveness scenarios")]
		public static float tick_distance_forgiveness = 5f;

		// Token: 0x0400845C RID: 33884
		[ServerVar(Help = "Should explosives parented to vehicles damage deployables")]
		public static bool explosive_vehicle_parent_damage_deployables = false;

		// Token: 0x0400845D RID: 33885
		[Help("How long, in seconds, can the clients progress timer deviate from the servers")]
		[ServerVar]
		public static float rpc_timer_forgiveness = 1f;

		// Token: 0x0400845E RID: 33886
		[ServerVar]
		[Help("0 == silent, 1 == print max violation, 2 == print nonzero violation, 3 == print any violation except noclip, 4 == print any violation")]
		public static int debuglevel = 1;
	}
}
