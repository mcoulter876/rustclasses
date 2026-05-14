using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Nexus.Models;
using Network;
using Network.Visibility;
using ProtoBuf;
using Rust;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace ConVar
{
	// Token: 0x0200177A RID: 6010
	[ConsoleSystem.Factory("global")]
	public class Global : ConsoleSystem
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06008B15 RID: 35605 RVA: 0x0031AF74 File Offset: 0x00319174
		// (set) Token: 0x06008B14 RID: 35604 RVA: 0x0031AF5C File Offset: 0x0031915C
		[ClientVar]
		[ServerVar]
		public static int developer
		{
			get
			{
				return Global._developer;
			}
			set
			{
				Global._developer = value;
				Array.Fill<int>(global::RustLog.Levels, Global._developer);
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06008B16 RID: 35606 RVA: 0x0031AF7C File Offset: 0x0031917C
		// (set) Token: 0x06008B17 RID: 35607 RVA: 0x0031AF84 File Offset: 0x00319184
		[ClientVar]
		[ServerVar]
		public static int job_system_threads
		{
			get
			{
				return JobsUtility.JobWorkerCount;
			}
			set
			{
				if (value < 1)
				{
					JobsUtility.ResetJobWorkerCount();
					return;
				}
				value = Mathf.Clamp(value, 1, JobsUtility.JobWorkerMaximumCount);
				JobsUtility.JobWorkerCount = value;
			}
		}

		// Token: 0x06008B18 RID: 35608 RVA: 0x0031AFA4 File Offset: 0x003191A4
		[ServerVar]
		public static void restart(ConsoleSystem.Arg args)
		{
			global::ServerMgr.RestartServer(args.GetString(1, string.Empty), args.GetInt(0, 300));
		}

		// Token: 0x06008B19 RID: 35609 RVA: 0x0031AFC4 File Offset: 0x003191C4
		[ServerVar]
		[ClientVar]
		public static void quit(ConsoleSystem.Arg args)
		{
			if (args != null && args.HasArgs(1))
			{
				args.ReplyWith("Invalid quit command, quit only works if provided with no arguments.");
				return;
			}
			if (UnityEngine.Application.isEditor)
			{
				UnityEngine.Debug.LogWarning("Aborting quit because we're in the editor");
				return;
			}
			if (SingletonComponent<global::ServerMgr>.Instance != null)
			{
				SingletonComponent<global::ServerMgr>.Instance.Shutdown();
			}
			Rust.Application.isQuitting = true;
			Network.Server sv = Net.sv;
			if (sv != null)
			{
				sv.Stop("quit");
			}
			Process.GetCurrentProcess().Kill();
			UnityEngine.Debug.Log("Quitting");
			Rust.Application.Quit();
		}

		// Token: 0x06008B1A RID: 35610 RVA: 0x0031B048 File Offset: 0x00319248
		[ServerVar]
		public static void report(ConsoleSystem.Arg args)
		{
			global::ServerPerformance.DoReport();
		}

		// Token: 0x06008B1B RID: 35611 RVA: 0x0031B050 File Offset: 0x00319250
		[ServerVar]
		[ClientVar]
		public static void objects(ConsoleSystem.Arg args)
		{
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType<UnityEngine.Object>();
			string text = "";
			Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
			Dictionary<Type, long> dictionary2 = new Dictionary<Type, long>();
			foreach (UnityEngine.Object @object in array)
			{
				int runtimeMemorySize = Profiler.GetRuntimeMemorySize(@object);
				if (dictionary.ContainsKey(@object.GetType()))
				{
					Dictionary<Type, int> dictionary3 = dictionary;
					Type type = @object.GetType();
					int num = dictionary3[type];
					dictionary3[type] = num + 1;
				}
				else
				{
					dictionary.Add(@object.GetType(), 1);
				}
				if (dictionary2.ContainsKey(@object.GetType()))
				{
					Dictionary<Type, long> dictionary4 = dictionary2;
					Type type = @object.GetType();
					dictionary4[type] += (long)runtimeMemorySize;
				}
				else
				{
					dictionary2.Add(@object.GetType(), (long)runtimeMemorySize);
				}
			}
			foreach (KeyValuePair<Type, long> keyValuePair in dictionary2.OrderByDescending(delegate(KeyValuePair<Type, long> x)
			{
				KeyValuePair<Type, long> keyValuePair2 = x;
				return keyValuePair2.Value;
			}))
			{
				string[] array3 = new string[7];
				array3[0] = text;
				array3[1] = dictionary[keyValuePair.Key].ToString().PadLeft(10);
				array3[2] = " ";
				array3[3] = keyValuePair.Value.FormatBytes(false).PadLeft(15);
				array3[4] = "\t";
				int num2 = 5;
				Type key = keyValuePair.Key;
				array3[num2] = ((key != null) ? key.ToString() : null);
				array3[6] = "\n";
				text = string.Concat(array3);
			}
			args.ReplyWith(text);
		}

		// Token: 0x06008B1C RID: 35612 RVA: 0x0031B1FC File Offset: 0x003193FC
		[ServerVar]
		[ClientVar]
		public static void textures(ConsoleSystem.Arg args)
		{
			Texture[] array = UnityEngine.Object.FindObjectsOfType<Texture>();
			string text = "";
			foreach (Texture texture in array)
			{
				string text2 = Profiler.GetRuntimeMemorySize(texture).FormatBytes(false);
				text = string.Concat(new string[]
				{
					text,
					texture.ToString().PadRight(30),
					texture.name.PadRight(30),
					text2,
					"\n"
				});
			}
			args.ReplyWith(text);
		}

		// Token: 0x06008B1D RID: 35613 RVA: 0x0031B27C File Offset: 0x0031947C
		[ServerVar]
		[ClientVar]
		public static void colliders(ConsoleSystem.Arg args)
		{
			int num = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
			where x.enabled
			select x).Count<Collider>();
			int num2 = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
			where !x.enabled
			select x).Count<Collider>();
			string strValue = num.ToString() + " colliders enabled, " + num2.ToString() + " disabled";
			args.ReplyWith(strValue);
		}

		// Token: 0x06008B1E RID: 35614 RVA: 0x0031B30C File Offset: 0x0031950C
		[ServerVar]
		[ClientVar]
		public static void error(ConsoleSystem.Arg args)
		{
			((GameObject)null).transform.position = Vector3.zero;
		}

		// Token: 0x06008B1F RID: 35615 RVA: 0x0031B320 File Offset: 0x00319520
		[ServerVar]
		[ClientVar]
		public static void queue(ConsoleSystem.Arg args)
		{
			string text = "";
			text = text + "stabilityCheckQueue:        " + global::StabilityEntity.stabilityCheckQueue.Info() + "\n";
			text = text + "updateSurroundingsQueue:    " + global::StabilityEntity.updateSurroundingsQueue.Info() + "\n";
			args.ReplyWith(text);
		}

		// Token: 0x06008B20 RID: 35616 RVA: 0x0031B370 File Offset: 0x00319570
		[ServerUserVar]
		public static void setinfo(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			string @string = args.GetString(0, null);
			string string2 = args.GetString(1, null);
			if (@string == null || string2 == null)
			{
				return;
			}
			basePlayer.SetInfo(@string, string2);
		}

		// Token: 0x06008B21 RID: 35617 RVA: 0x0031B3B0 File Offset: 0x003195B0
		[ServerVar]
		public static void sleep(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsSleeping())
			{
				return;
			}
			if (basePlayer.IsSpectating())
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			basePlayer.StartSleeping();
		}

		// Token: 0x06008B22 RID: 35618 RVA: 0x0031B3F0 File Offset: 0x003195F0
		[ServerVar]
		public static void sleeptarget(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			global::BasePlayer lookingAtPlayer = global::RelationshipManager.GetLookingAtPlayer(basePlayer);
			if (lookingAtPlayer == null)
			{
				return;
			}
			lookingAtPlayer.StartSleeping();
		}

		// Token: 0x06008B23 RID: 35619 RVA: 0x0031B424 File Offset: 0x00319624
		[ServerUserVar]
		public static void kill(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsSpectating())
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			if (basePlayer.IsRestrained)
			{
				global::PlayerBelt belt = basePlayer.Belt;
				global::Handcuffs handcuffs = (belt != null) ? belt.GetRestraintItem() : null;
				if (handcuffs != null && handcuffs.BlockSuicide)
				{
					return;
				}
			}
			if (basePlayer.CanSuicide())
			{
				basePlayer.Hurt(1000f, Rust.DamageType.Suicide, basePlayer, false);
				if (basePlayer.IsDead())
				{
					basePlayer.MarkSuicide();
					return;
				}
			}
			else
			{
				basePlayer.ConsoleMessage("You can't suicide again so quickly, wait a while");
			}
		}

		// Token: 0x06008B24 RID: 35620 RVA: 0x0031B4B0 File Offset: 0x003196B0
		[ServerUserVar]
		public static void respawn(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsDead() && !basePlayer.IsSpectating())
			{
				if (Global.developer > 0)
				{
					global::BasePlayer basePlayer2 = basePlayer;
					UnityEngine.Debug.LogWarning(((basePlayer2 != null) ? basePlayer2.ToString() : null) + " wanted to respawn but isn't dead or spectating");
				}
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				return;
			}
			if (basePlayer.CanRespawn())
			{
				basePlayer.MarkRespawn(5f);
				basePlayer.Respawn();
				return;
			}
			basePlayer.ConsoleMessage("You can't respawn again so quickly, wait a while");
		}

		// Token: 0x06008B25 RID: 35621 RVA: 0x0031B530 File Offset: 0x00319730
		[ServerVar]
		public static void injure(ConsoleSystem.Arg args)
		{
			Global.InjurePlayer(args.Player());
		}

		// Token: 0x06008B26 RID: 35622 RVA: 0x0031B540 File Offset: 0x00319740
		public static void InjurePlayer(global::BasePlayer ply)
		{
			if (ply == null)
			{
				return;
			}
			if (ply.IsDead())
			{
				return;
			}
			global::HitInfo hitInfo = Pool.Get<global::HitInfo>();
			hitInfo.Init(ply, ply, Rust.DamageType.Suicide, 1000f, ply.transform.position);
			hitInfo.UseProtection = false;
			if (!ConVar.Server.woundingenabled || ply.IsIncapacitated() || ply.IsSleeping() || ply.isMounted)
			{
				ply.ConsoleMessage("Can't go to wounded state right now.");
				return;
			}
			if (ply.IsCrawling())
			{
				ply.GoToIncapacitated(hitInfo);
				return;
			}
			ply.BecomeWounded(hitInfo);
		}

		// Token: 0x06008B27 RID: 35623 RVA: 0x0031B5D0 File Offset: 0x003197D0
		[ServerVar]
		public static void recover(ConsoleSystem.Arg args)
		{
			Global.RecoverPlayer(args.Player());
		}

		// Token: 0x06008B28 RID: 35624 RVA: 0x0031B5E0 File Offset: 0x003197E0
		public static void RecoverPlayer(global::BasePlayer ply)
		{
			if (ply == null)
			{
				return;
			}
			if (ply.IsDead())
			{
				return;
			}
			ply.StopWounded(null);
		}

		// Token: 0x06008B29 RID: 35625 RVA: 0x0031B5FC File Offset: 0x003197FC
		[ServerVar]
		public static void spectate(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			basePlayer.wantsSpectate = true;
			if (!basePlayer.IsDead())
			{
				basePlayer.DieInstantly();
			}
			string @string = args.GetString(0, "");
			if (basePlayer.IsDead())
			{
				basePlayer.StartSpectating();
				basePlayer.UpdateSpectateTarget(@string, false);
			}
			basePlayer.wantsSpectate = false;
		}

		// Token: 0x06008B2A RID: 35626 RVA: 0x0031B658 File Offset: 0x00319858
		[ServerVar]
		public static void toggleSpectateTeamInfo(ConsoleSystem.Arg args)
		{
			bool @bool = args.GetBool(0, false);
			global::BasePlayer basePlayer = args.Player();
			if (basePlayer != null)
			{
				basePlayer.SetSpectateTeamInfo(@bool);
				args.ReplyWith(string.Format("ToggleSpectateTeamInfo is now {0}", @bool));
				return;
			}
			args.ReplyWith("Invalid player or player is not spectating");
		}

		// Token: 0x06008B2B RID: 35627 RVA: 0x0031B6A8 File Offset: 0x003198A8
		[ServerVar]
		public static void spectateid(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			basePlayer.wantsSpectate = true;
			if (!basePlayer.IsDead())
			{
				basePlayer.DieInstantly();
			}
			ulong @ulong = args.GetULong(0, 0UL);
			if (basePlayer.IsDead())
			{
				basePlayer.StartSpectating();
				basePlayer.UpdateSpectateTarget(@ulong);
			}
			basePlayer.wantsSpectate = false;
		}

		// Token: 0x06008B2C RID: 35628 RVA: 0x0031B700 File Offset: 0x00319900
		[ServerUserVar]
		public static void respawn_sleepingbag(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsDead())
			{
				return;
			}
			NetworkableId entityID = args.GetEntityID(0, default(NetworkableId));
			if (!entityID.IsValid)
			{
				args.ReplyWith("Missing sleeping bag ID");
				return;
			}
			string @string = args.GetString(1, "");
			if (!global::NexusServer.Started || string.IsNullOrWhiteSpace(@string))
			{
				string strValue;
				if (!global::SleepingBag.TrySpawnPlayer(basePlayer, entityID, out strValue))
				{
					args.ReplyWith(strValue);
				}
				return;
			}
			if (!global::ZoneController.Instance.CanRespawnAcrossZones(basePlayer))
			{
				args.ReplyWith("You cannot respawn to a different zone");
				return;
			}
			NexusZoneDetails nexusZoneDetails = global::NexusServer.FindZone(@string);
			if (nexusZoneDetails == null)
			{
				args.ReplyWith("Zone was not found");
				return;
			}
			if (!basePlayer.CanRespawn())
			{
				args.ReplyWith("You can't respawn again so quickly, wait a while");
				return;
			}
			Global.<respawn_sleepingbag>g__NexusRespawn|30_0(basePlayer, nexusZoneDetails, entityID);
		}

		// Token: 0x06008B2D RID: 35629 RVA: 0x0031B7CC File Offset: 0x003199CC
		[ServerUserVar]
		public static void respawn_sleepingbag_remove(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			NetworkableId entityID = args.GetEntityID(0, default(NetworkableId));
			if (!entityID.IsValid)
			{
				args.ReplyWith("Missing sleeping bag ID");
				return;
			}
			string @string = args.GetString(1, "");
			if (global::NexusServer.Started && !string.IsNullOrWhiteSpace(@string))
			{
				NexusZoneDetails nexusZoneDetails = global::NexusServer.FindZone(@string);
				if (nexusZoneDetails == null)
				{
					args.ReplyWith("Zone was not found");
					return;
				}
				if (global::ZoneController.Instance.CanRespawnAcrossZones(basePlayer))
				{
					Global.<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0(basePlayer, nexusZoneDetails.Key, entityID);
					return;
				}
			}
			else
			{
				global::SleepingBag.DestroyBag(basePlayer.userID, entityID);
			}
		}

		// Token: 0x06008B2E RID: 35630 RVA: 0x0031B874 File Offset: 0x00319A74
		[ServerUserVar]
		public static void status_sv(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			args.ReplyWith(basePlayer.GetDebugStatus());
		}

		// Token: 0x06008B2F RID: 35631 RVA: 0x0031B8A0 File Offset: 0x00319AA0
		[ClientVar]
		public static void status_cl(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x06008B30 RID: 35632 RVA: 0x0031B8A4 File Offset: 0x00319AA4
		[ServerVar]
		public static void teleport(ConsoleSystem.Arg args)
		{
			if (args.HasArgs(2))
			{
				global::BasePlayer playerOrSleeperOrBot = args.GetPlayerOrSleeperOrBot(0);
				if (!playerOrSleeperOrBot)
				{
					return;
				}
				if (!playerOrSleeperOrBot.IsAlive())
				{
					return;
				}
				global::BasePlayer playerOrSleeperOrBot2 = args.GetPlayerOrSleeperOrBot(1);
				if (!playerOrSleeperOrBot2)
				{
					return;
				}
				if (!playerOrSleeperOrBot2.IsAlive())
				{
					return;
				}
				playerOrSleeperOrBot.Teleport(playerOrSleeperOrBot2);
				return;
			}
			else
			{
				global::BasePlayer basePlayer = args.Player();
				if (!basePlayer)
				{
					return;
				}
				if (!basePlayer.IsAlive())
				{
					return;
				}
				global::BasePlayer playerOrSleeperOrBot3 = args.GetPlayerOrSleeperOrBot(0);
				if (!playerOrSleeperOrBot3)
				{
					return;
				}
				if (!playerOrSleeperOrBot3.IsAlive())
				{
					return;
				}
				basePlayer.Teleport(playerOrSleeperOrBot3);
				return;
			}
		}

		// Token: 0x06008B31 RID: 35633 RVA: 0x0031B930 File Offset: 0x00319B30
		[ServerVar]
		public static void teleport2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer playerOrSleeperOrBot = args.GetPlayerOrSleeperOrBot(0);
			if (playerOrSleeperOrBot == null)
			{
				args.ReplyWith("Player or bot not found");
				return;
			}
			if (!playerOrSleeperOrBot.IsAlive())
			{
				args.ReplyWith("Target is not alive");
				return;
			}
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsAlive())
			{
				return;
			}
			playerOrSleeperOrBot.Teleport(basePlayer);
		}

		// Token: 0x06008B32 RID: 35634 RVA: 0x0031B990 File Offset: 0x00319B90
		[ServerVar]
		public static void teleporteveryone2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			Global.TeleportPlayersToMe(basePlayer, true, true, 0UL);
		}

		// Token: 0x06008B33 RID: 35635 RVA: 0x0031B9B8 File Offset: 0x00319BB8
		[ServerVar]
		public static void teleportsleepers2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			Global.TeleportPlayersToMe(basePlayer, true, false, 0UL);
		}

		// Token: 0x06008B34 RID: 35636 RVA: 0x0031B9E0 File Offset: 0x00319BE0
		[ServerVar]
		public static void teleportnonsleepers2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			Global.TeleportPlayersToMe(basePlayer, false, true, 0UL);
		}

		// Token: 0x06008B35 RID: 35637 RVA: 0x0031BA08 File Offset: 0x00319C08
		[ServerVar]
		public static void teleportteam2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.Team == null)
			{
				args.ReplyWith("Player is not in a team");
				return;
			}
			Global.TeleportPlayersToMe(basePlayer, true, true, basePlayer.Team.teamID);
		}

		// Token: 0x06008B36 RID: 35638 RVA: 0x0031BA4C File Offset: 0x00319C4C
		[ServerVar]
		public static void teleporttargetteam2me(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.Team == null)
			{
				args.ReplyWith("Player is not in a team");
				return;
			}
			ulong @ulong = args.GetULong(0, 0UL);
			Global.TeleportPlayersToMe(basePlayer, true, true, @ulong);
		}

		// Token: 0x06008B37 RID: 35639 RVA: 0x0031BA90 File Offset: 0x00319C90
		private static void TeleportPlayersToMe(global::BasePlayer player, bool includeSleepers, bool includeNonSleepers, ulong filterByTeam = 0UL)
		{
			if (player == null)
			{
				return;
			}
			if (!player)
			{
				return;
			}
			if (!player.IsAlive())
			{
				return;
			}
			foreach (global::BasePlayer basePlayer in global::BasePlayer.allPlayerList)
			{
				if (basePlayer.IsAlive() && !(basePlayer == player) && (!basePlayer.IsSleeping() || includeSleepers) && (basePlayer.IsSleeping() || includeNonSleepers) && (filterByTeam == 0UL || (basePlayer.Team != null && basePlayer.Team.teamID == filterByTeam)))
				{
					basePlayer.Teleport(player);
				}
			}
		}

		// Token: 0x06008B38 RID: 35640 RVA: 0x0031BB38 File Offset: 0x00319D38
		[ServerVar]
		public static void teleportany(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsAlive())
			{
				return;
			}
			basePlayer.Teleport(args.GetString(0, ""), false);
		}

		// Token: 0x06008B39 RID: 35641 RVA: 0x0031BB74 File Offset: 0x00319D74
		[Help("Teleport to the current closest entity matching the first argument name. Add second int argument to teleport to the nth closest entity (teleport2nearest horse 2 will teleport to the 3rd closest horse)")]
		[ServerVar]
		public static void teleport2nearest(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsAlive())
			{
				return;
			}
			string @string = args.GetString(0, "");
			int @int = args.GetInt(1, 0);
			basePlayer.TeleportToNearestTargetEntity(@string, @int);
		}

		// Token: 0x06008B3A RID: 35642 RVA: 0x0031BBB8 File Offset: 0x00319DB8
		[ServerVar]
		public static void teleportpos(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsAlive())
			{
				return;
			}
			bool flag = args.HasArg(Global.TopOfBaseFlag, false);
			bool flag2 = args.HasArg(Global.UndergroundFlag, false);
			string str = args.FullString.Replace(", ", ",").Replace(Global.TopOfBaseFlag, "").Replace(Global.UndergroundFlag, "").Trim('"');
			if (flag)
			{
				Global.TeleportToTopOfBase(basePlayer, str.ToVector3());
				return;
			}
			if (flag2)
			{
				Global.TeleportToUnderground(basePlayer, str.ToVector3());
				return;
			}
			basePlayer.Teleport(str.ToVector3());
		}

		// Token: 0x06008B3B RID: 35643 RVA: 0x0031BC60 File Offset: 0x00319E60
		[ServerVar]
		public static void teleportlos(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (!basePlayer.IsAlive())
			{
				return;
			}
			Ray ray = basePlayer.eyes.HeadRay();
			int @int = args.GetInt(0, 1000);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, (float)@int, 1218652417))
			{
				basePlayer.Teleport(raycastHit.point);
				return;
			}
			basePlayer.Teleport(ray.origin + ray.direction * (float)@int);
		}

		// Token: 0x06008B3C RID: 35644 RVA: 0x0031BCE0 File Offset: 0x00319EE0
		[ServerVar]
		public static void teleport2owneditem(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong ownedBy;
			if (playerOrSleeper != null)
			{
				ownedBy = playerOrSleeper.userID;
			}
			else if (!ulong.TryParse(arg.GetString(0, ""), out ownedBy))
			{
				arg.ReplyWith("No player with that id found");
				return;
			}
			string @string = arg.GetString(1, "");
			global::BaseEntity[] array = global::BaseEntity.Util.FindTargetsOwnedBy(ownedBy, @string);
			if (array.Length == 0)
			{
				arg.ReplyWith("No targets found");
				return;
			}
			int num = UnityEngine.Random.Range(0, array.Length);
			arg.ReplyWith(string.Format("Teleporting to {0} at {1}", array[num].ShortPrefabName, array[num].transform.position));
			basePlayer.Teleport(array[num].transform.position);
		}

		// Token: 0x06008B3D RID: 35645 RVA: 0x0031BDAC File Offset: 0x00319FAC
		[ServerVar(Help = "<steamID/name> <optional: filter> - Teleport to a random entity the player is authed on")]
		public static void teleport2autheditem(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong authId;
			if (playerOrSleeper != null)
			{
				authId = playerOrSleeper.userID;
			}
			else if (!ulong.TryParse(arg.GetString(0, ""), out authId))
			{
				arg.ReplyWith("No player with that id found");
				return;
			}
			string @string = arg.GetString(1, "");
			global::BaseEntity[] array = global::BaseEntity.Util.FindTargetsAuthedTo(authId, @string);
			if (array.Length == 0)
			{
				arg.ReplyWith("No targets found");
				return;
			}
			int num = UnityEngine.Random.Range(0, array.Length);
			arg.ReplyWith(string.Format("Teleporting to {0} at {1}", array[num].ShortPrefabName, array[num].transform.position));
			basePlayer.Teleport(array[num].transform.position);
		}

		// Token: 0x06008B3E RID: 35646 RVA: 0x0031BE78 File Offset: 0x0031A078
		[ServerVar]
		public static void teleport2marker(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be called from a player");
				return;
			}
			if (basePlayer.State.pointsOfInterest == null || basePlayer.State.pointsOfInterest.Count == 0)
			{
				arg.ReplyWith("You don't have a marker set");
				return;
			}
			string @string = arg.GetString(0, "");
			if (arg.HasArgs(1) && @string != "True")
			{
				int num = arg.GetInt(0, 0);
				if (num == -1)
				{
					num = basePlayer.State.pointsOfInterest.Count - 1;
				}
				if (num >= 0 && num < basePlayer.State.pointsOfInterest.Count)
				{
					Global.TeleportToMarker(basePlayer.State.pointsOfInterest[num], basePlayer);
					return;
				}
			}
			if (!string.IsNullOrEmpty(@string))
			{
				foreach (MapNote mapNote in basePlayer.State.pointsOfInterest)
				{
					if (!string.IsNullOrEmpty(mapNote.label) && string.Equals(mapNote.label, @string, StringComparison.InvariantCultureIgnoreCase))
					{
						Global.TeleportToMarker(mapNote, basePlayer);
						return;
					}
				}
			}
			int num2 = basePlayer.DebugMapMarkerIndex;
			num2++;
			if (num2 >= basePlayer.State.pointsOfInterest.Count)
			{
				num2 = 0;
			}
			Global.TeleportToMarker(basePlayer.State.pointsOfInterest[num2], basePlayer);
			basePlayer.DebugMapMarkerIndex = num2;
		}

		// Token: 0x06008B3F RID: 35647 RVA: 0x0031BFF4 File Offset: 0x0031A1F4
		private static void TeleportToMarker(MapNote marker, global::BasePlayer player)
		{
			Global.TeleportToTopOfBase(player, marker.worldPosition);
		}

		// Token: 0x06008B40 RID: 35648 RVA: 0x0031C004 File Offset: 0x0031A204
		private static void TeleportToTopOfBase(global::BasePlayer player, Vector3 position)
		{
			position.y = global::WaterLevel.GetWaterOrTerrainSurface(position, true, true, null);
			RaycastHit raycastHit;
			if (Physics.Raycast(new Ray(position + Vector3.up * 100f, Vector3.down), out raycastHit, 110f, 1218652417))
			{
				position.y = raycastHit.point.y + 0.5f;
			}
			player.Teleport(position);
		}

		// Token: 0x06008B41 RID: 35649 RVA: 0x0031C074 File Offset: 0x0031A274
		private static void TeleportToUnderground(global::BasePlayer player, Vector3 position)
		{
			bool flag = false;
			position.y = global::WaterLevel.GetWaterOrTerrainSurface(position, true, true, null) - 10f;
			BufferList<RaycastHit> bufferList = Pool.Get<BufferList<RaycastHit>>();
			bufferList.Resize(10);
			int num = Physics.RaycastNonAlloc(new Ray(position, Vector3.down), bufferList.Buffer, 200f, 1210263809);
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				float y = bufferList[i].transform.position.y;
				if (y < num2)
				{
					position.y = y + 2f;
					if (!global::AntiHack.TestInsideTerrain(position))
					{
						flag = true;
						num2 = y;
					}
				}
			}
			if (flag)
			{
				position.y = num2 + 2f;
				player.Teleport(position);
			}
			else
			{
				Global.TeleportToTopOfBase(player, position);
			}
			Pool.FreeUnmanaged<RaycastHit>(ref bufferList);
		}

		// Token: 0x06008B42 RID: 35650 RVA: 0x0031C144 File Offset: 0x0031A344
		[ServerVar]
		public static void teleport2grid(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			Vector3? vector = global::MapHelper.StringToPosition(arg.GetString(0, ""));
			if (vector == null)
			{
				arg.ReplyWith("Invalid grid reference, should look like 'A1'");
				return;
			}
			Global.TeleportToTopOfBase(basePlayer, vector.Value);
		}

		// Token: 0x06008B43 RID: 35651 RVA: 0x0031C198 File Offset: 0x0031A398
		[ServerVar]
		public static void teleport2death(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be called from a player");
				return;
			}
			if (basePlayer.State.deathMarker == null)
			{
				arg.ReplyWith("No death marker found");
				return;
			}
			Vector3 worldPosition = basePlayer.ServerCurrentDeathNote.worldPosition;
			basePlayer.Teleport(worldPosition);
		}

		// Token: 0x06008B44 RID: 35652 RVA: 0x0031C1F0 File Offset: 0x0031A3F0
		[ServerVar]
		public static void teleport2mission(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			global::BaseMission.MissionInstance missionInstance;
			if (basePlayer.TryGetActiveMissionInstance(out missionInstance))
			{
				for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
				{
					global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = missionInstance.objectiveStatuses[i];
					if (objectiveStatus.started && !objectiveStatus.completed && !objectiveStatus.failed && !(objectiveStatus.worldLocation == default(Vector3)))
					{
						Global.TeleportToTopOfBase(basePlayer, objectiveStatus.worldLocation);
						return;
					}
				}
			}
		}

		// Token: 0x06008B45 RID: 35653 RVA: 0x0031C278 File Offset: 0x0031A478
		[ClientVar]
		[ServerVar]
		public static void free(ConsoleSystem.Arg args)
		{
			Pool.clear_prefabs(args);
			Pool.clear_assets(args);
			Pool.clear_memory(args);
			ConVar.GC.collect();
			ConVar.GC.unload();
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06008B46 RID: 35654 RVA: 0x0031C298 File Offset: 0x0031A498
		// (set) Token: 0x06008B47 RID: 35655 RVA: 0x0031C2A0 File Offset: 0x0031A4A0
		[ClientVar(ClientInfo = true, Saved = true, Help = "If you're an admin this will enable god mode")]
		public static bool god
		{
			get
			{
				return Global._god;
			}
			set
			{
				Global._god = value;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06008B48 RID: 35656 RVA: 0x0031C2A8 File Offset: 0x0031A4A8
		// (set) Token: 0x06008B49 RID: 35657 RVA: 0x0031C2B0 File Offset: 0x0031A4B0
		[ClientVar(ClientInfo = true, Saved = true, Help = "Media: Forces the global.god overlay to never show if enabled")]
		public static bool godforceoffoverlay
		{
			get
			{
				return Global._godforceoffoverlay;
			}
			set
			{
				Global._godforceoffoverlay = value;
			}
		}

		// Token: 0x06008B4A RID: 35658 RVA: 0x0031C2B8 File Offset: 0x0031A4B8
		[ClientVar]
		[ServerVar(ServerUser = true)]
		public static void version(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(string.Format("Protocol: {0}\nBuild Date: {1}\nUnity Version: {2}\nChangeset: {3}\nBranch: {4}", new object[]
			{
				Protocol.printable,
				BuildInfo.Current.BuildDate,
				UnityEngine.Application.unityVersion,
				BuildInfo.Current.Scm.ChangeId,
				BuildInfo.Current.Scm.Branch
			}));
		}

		// Token: 0x06008B4B RID: 35659 RVA: 0x0031C324 File Offset: 0x0031A524
		[ClientVar]
		[ServerVar]
		public static void sysinfo(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(global::SystemInfoGeneralText.currentInfo);
		}

		// Token: 0x06008B4C RID: 35660 RVA: 0x0031C334 File Offset: 0x0031A534
		[ClientVar]
		[ServerVar]
		public static void sysuid(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(SystemInfo.deviceUniqueIdentifier);
		}

		// Token: 0x06008B4D RID: 35661 RVA: 0x0031C344 File Offset: 0x0031A544
		[ServerVar]
		public static void breakitem(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			global::Item activeItem = basePlayer.GetActiveItem();
			if (activeItem != null)
			{
				activeItem.LoseCondition(activeItem.condition);
			}
		}

		// Token: 0x06008B4E RID: 35662 RVA: 0x0031C378 File Offset: 0x0031A578
		[ServerVar]
		public static void breakclothing(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			foreach (global::Item item in basePlayer.inventory.containerWear.itemList)
			{
				if (item != null)
				{
					item.LoseCondition(item.condition);
				}
			}
		}

		// Token: 0x06008B4F RID: 35663 RVA: 0x0031C3F0 File Offset: 0x0031A5F0
		[ClientVar]
		[ServerVar]
		public static void subscriptions(ConsoleSystem.Arg arg)
		{
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("realm");
				textTable.AddColumn("group");
				global::BasePlayer basePlayer = arg.Player();
				if (basePlayer)
				{
					foreach (Group group in basePlayer.net.subscriber.subscribed)
					{
						textTable.AddRow(new string[]
						{
							"sv",
							group.ID.ToString()
						});
					}
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008B50 RID: 35664 RVA: 0x0031C4DC File Offset: 0x0031A6DC
		public static uint GingerbreadMaterialID()
		{
			if (Global._gingerbreadMaterialID == 0U)
			{
				Global._gingerbreadMaterialID = global::StringPool.Get("Gingerbread");
			}
			return Global._gingerbreadMaterialID;
		}

		// Token: 0x06008B51 RID: 35665 RVA: 0x0031C4FC File Offset: 0x0031A6FC
		[ServerVar]
		public static void ClearAllSprays()
		{
			List<global::SprayCanSpray> list = Pool.Get<List<global::SprayCanSpray>>();
			foreach (global::SprayCanSpray item in global::SprayCanSpray.AllSprays)
			{
				list.Add(item);
			}
			foreach (global::SprayCanSpray sprayCanSpray in list)
			{
				sprayCanSpray.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			Pool.FreeUnmanaged<global::SprayCanSpray>(ref list);
		}

		// Token: 0x06008B52 RID: 35666 RVA: 0x0031C598 File Offset: 0x0031A798
		[ServerVar]
		public static void ClearAllSpraysByPlayer(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				return;
			}
			ulong @ulong = arg.GetULong(0, 0UL);
			List<global::SprayCanSpray> list = Pool.Get<List<global::SprayCanSpray>>();
			foreach (global::SprayCanSpray sprayCanSpray in global::SprayCanSpray.AllSprays)
			{
				if (sprayCanSpray.sprayedByPlayer == @ulong)
				{
					list.Add(sprayCanSpray);
				}
			}
			foreach (global::SprayCanSpray sprayCanSpray2 in list)
			{
				sprayCanSpray2.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			int count = list.Count;
			Pool.FreeUnmanaged<global::SprayCanSpray>(ref list);
			arg.ReplyWith(string.Format("Deleted {0} sprays by {1}", count, @ulong));
		}

		// Token: 0x06008B53 RID: 35667 RVA: 0x0031C678 File Offset: 0x0031A878
		[ServerVar]
		public static void ClearSpraysInRadius(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			float @float = arg.GetFloat(0, 16f);
			int num = Global.ClearSpraysInRadius(basePlayer.transform.position, @float);
			arg.ReplyWith(string.Format("Deleted {0} sprays within {1} of {2}", num, @float, basePlayer.displayName));
		}

		// Token: 0x06008B54 RID: 35668 RVA: 0x0031C6D8 File Offset: 0x0031A8D8
		private static int ClearSpraysInRadius(Vector3 position, float radius)
		{
			List<global::SprayCanSpray> list = Pool.Get<List<global::SprayCanSpray>>();
			foreach (global::SprayCanSpray sprayCanSpray in global::SprayCanSpray.AllSprays)
			{
				if (sprayCanSpray.Distance(position) <= radius)
				{
					list.Add(sprayCanSpray);
				}
			}
			foreach (global::SprayCanSpray sprayCanSpray2 in list)
			{
				sprayCanSpray2.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			int count = list.Count;
			Pool.FreeUnmanaged<global::SprayCanSpray>(ref list);
			return count;
		}

		// Token: 0x06008B55 RID: 35669 RVA: 0x0031C784 File Offset: 0x0031A984
		[ServerVar]
		public static void ClearSpraysAtPositionInRadius(ConsoleSystem.Arg arg)
		{
			Vector3 vector = arg.GetVector3(0, default(Vector3));
			float @float = arg.GetFloat(1, 0f);
			if (@float == 0f)
			{
				return;
			}
			int num = Global.ClearSpraysInRadius(vector, @float);
			arg.ReplyWith(string.Format("Deleted {0} sprays within {1} of {2}", num, @float, vector));
		}

		// Token: 0x06008B56 RID: 35670 RVA: 0x0031C7E4 File Offset: 0x0031A9E4
		[ServerVar]
		public static void ClearDroppedItems()
		{
			List<global::DroppedItem> list = Pool.Get<List<global::DroppedItem>>();
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::DroppedItem droppedItem = baseNetworkable as global::DroppedItem;
				if (droppedItem != null)
				{
					list.Add(droppedItem);
				}
			}
			foreach (global::DroppedItem droppedItem2 in list)
			{
				droppedItem2.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			Pool.FreeUnmanaged<global::DroppedItem>(ref list);
		}

		// Token: 0x06008B57 RID: 35671 RVA: 0x0031C888 File Offset: 0x0031AA88
		[ServerVar]
		[ClientVar]
		public static string printAllScenesInBuild(ConsoleSystem.Arg args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int sceneCountInBuildSettings = SceneManager.sceneCountInBuildSettings;
			stringBuilder.AppendLine(string.Format("Scenes: {0}", sceneCountInBuildSettings));
			for (int i = 0; i < sceneCountInBuildSettings; i++)
			{
				stringBuilder.AppendLine(SceneUtility.GetScenePathByBuildIndex(i));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06008B58 RID: 35672 RVA: 0x0031C8D8 File Offset: 0x0031AAD8
		[ServerVar(Clientside = true, Help = "Immediately update the manifest")]
		public static void UpdateManifest(ConsoleSystem.Arg args)
		{
			Manifest.UpdateManifest();
		}

		// Token: 0x06008B5B RID: 35675 RVA: 0x0031C978 File Offset: 0x0031AB78
		[CompilerGenerated]
		internal static void <respawn_sleepingbag>g__NexusRespawn|30_0(global::BasePlayer player, NexusZoneDetails toZone, NetworkableId sleepingBag)
		{
			Global.<<respawn_sleepingbag>g__NexusRespawn|30_0>d <<respawn_sleepingbag>g__NexusRespawn|30_0>d;
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.player = player;
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.toZone = toZone;
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.sleepingBag = sleepingBag;
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.<>1__state = -1;
			<<respawn_sleepingbag>g__NexusRespawn|30_0>d.<>t__builder.Start<Global.<<respawn_sleepingbag>g__NexusRespawn|30_0>d>(ref <<respawn_sleepingbag>g__NexusRespawn|30_0>d);
		}

		// Token: 0x06008B5C RID: 35676 RVA: 0x0031C9C0 File Offset: 0x0031ABC0
		[CompilerGenerated]
		internal static void <respawn_sleepingbag_remove>g__NexusRemoveBag|31_0(global::BasePlayer player, string zoneKey, NetworkableId sleepingBag)
		{
			Global.<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d <<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d;
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.player = player;
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.zoneKey = zoneKey;
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.sleepingBag = sleepingBag;
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.<>1__state = -1;
			<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d.<>t__builder.Start<Global.<<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d>(ref <<respawn_sleepingbag_remove>g__NexusRemoveBag|31_0>d);
		}

		// Token: 0x040085AE RID: 34222
		private static int _developer;

		// Token: 0x040085AF RID: 34223
		[ServerVar]
		[ClientVar]
		public static int maxthreads = 8;

		// Token: 0x040085B0 RID: 34224
		[ClientVar]
		[ServerVar]
		public static bool forceUnloadBundles = true;

		// Token: 0x040085B1 RID: 34225
		[ServerVar]
		public static bool updateNetworkPositionWithDebugCameraWhileSpectating = false;

		// Token: 0x040085B2 RID: 34226
		public static readonly string TopOfBaseFlag = "--topofbase";

		// Token: 0x040085B3 RID: 34227
		public static readonly string UndergroundFlag = "--underground";

		// Token: 0x040085B4 RID: 34228
		[ServerVar(Saved = true)]
		[ClientVar(Saved = true)]
		public static int perf = 0;

		// Token: 0x040085B5 RID: 34229
		private static bool _god = false;

		// Token: 0x040085B6 RID: 34230
		private static bool _godforceoffoverlay = false;

		// Token: 0x040085B7 RID: 34231
		[ServerVar(ClientAdmin = true, ServerAdmin = true, Help = "When enabled a player wearing a gingerbread suit will gib like the gingerbread NPC's")]
		[ClientVar]
		public static bool cinematicGingerbreadCorpses = false;

		// Token: 0x040085B8 RID: 34232
		private static uint _gingerbreadMaterialID = 0U;

		// Token: 0x040085B9 RID: 34233
		[ServerVar(Saved = true, ShowInAdminUI = true, Help = "Multiplier applied to SprayDuration if a spray isn't in the sprayers auth (cannot go above 1f)")]
		public static float SprayOutOfAuthMultiplier = 0.5f;

		// Token: 0x040085BA RID: 34234
		[ServerVar(Saved = true, ShowInAdminUI = true, Help = "Base time (in seconds) that sprays last")]
		public static float SprayDuration = 10800f;

		// Token: 0x040085BB RID: 34235
		[ServerVar(Saved = true, ShowInAdminUI = true, Help = "If a player sprays more than this, the oldest spray will be destroyed. 0 will disable")]
		public static int MaxSpraysPerPlayer = 40;

		// Token: 0x040085BC RID: 34236
		[ServerVar(Help = "Disables the backpacks that appear after a corpse times out")]
		public static bool disableBagDropping = false;

		// Token: 0x040085BD RID: 34237
		[ServerVar(Help = "Forces old monument event notification behaviour (UI popup, no sounds)")]
		public static bool legacymonumentnotifications = false;

		// Token: 0x040085BE RID: 34238
		[ClientVar(Saved = true, Help = "Disables any emoji animations")]
		public static bool blockEmojiAnimations = false;

		// Token: 0x040085BF RID: 34239
		[ClientVar(Saved = true, Help = "Blocks any emoji from appearing")]
		public static bool blockEmoji = false;

		// Token: 0x040085C0 RID: 34240
		[ClientVar(Saved = true, Help = "Blocks emoji provided by servers from appearing")]
		public static bool blockServerEmoji = false;

		// Token: 0x040085C1 RID: 34241
		[ClientVar(Saved = true, Help = "Displays any emoji rendering errors in the console")]
		public static bool showEmojiErrors = false;
	}
}
