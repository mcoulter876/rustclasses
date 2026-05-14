using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Development.Attributes;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Unity;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001756 RID: 5974
	[ConsoleSystem.Factory("debug")]
	[Development.Attributes.ResetStaticFields]
	public class Debugging : ConsoleSystem
	{
		// Token: 0x060089F8 RID: 35320 RVA: 0x00315108 File Offset: 0x00313308
		[ClientVar(ClientAdmin = true)]
		[ServerVar]
		public static void renderinfo(ConsoleSystem.Arg arg)
		{
			Facepunch.Unity.RenderInfo.GenerateReport();
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x060089FA RID: 35322 RVA: 0x00315138 File Offset: 0x00313338
		// (set) Token: 0x060089F9 RID: 35321 RVA: 0x00315110 File Offset: 0x00313310
		[ClientVar]
		[ServerVar]
		public static bool log
		{
			get
			{
				return UnityEngine.Debug.unityLogger.logEnabled;
			}
			set
			{
				if (!value)
				{
					UnityEngine.Debug.Log("Logging disabled");
				}
				UnityEngine.Debug.unityLogger.logEnabled = value;
				if (value)
				{
					UnityEngine.Debug.Log("Logging enabled");
				}
			}
		}

		// Token: 0x060089FB RID: 35323 RVA: 0x00315144 File Offset: 0x00313344
		[ServerVar]
		public static void enable_player_movement(ConsoleSystem.Arg arg)
		{
			if (!arg.IsAdmin)
			{
				return;
			}
			bool @bool = arg.GetBool(0, true);
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be called from client with player model");
				return;
			}
			basePlayer.ClientRPC(global::RpcTarget.Player("TogglePlayerMovement", basePlayer), @bool);
			arg.ReplyWith((@bool ? "enabled" : "disabled") + " player movement");
		}

		// Token: 0x060089FC RID: 35324 RVA: 0x003151B0 File Offset: 0x003133B0
		[ServerVar]
		public static void console_spam(ConsoleSystem.Arg arg)
		{
			int num = Mathf.Clamp(arg.GetInt(0, 100), 1, 100000);
			int @int = arg.GetInt(1, 50);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			for (int i = 0; i < num; i++)
			{
				UnityEngine.Debug.Log(new string((char)(97 + i % 26), @int));
			}
			stopwatch.Stop();
			UnityEngine.Debug.Log(string.Format("Took {0}ms to log {1} lines", stopwatch.ElapsedMilliseconds, num));
		}

		// Token: 0x060089FD RID: 35325 RVA: 0x00315230 File Offset: 0x00313430
		[ServerVar]
		public static void console_print_color(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "This is a test colored message");
			int @int = arg.GetInt(1, 2);
			global::ServerConsole.PrintColoured(@string, (ConsoleColor)@int);
		}

		// Token: 0x060089FE RID: 35326 RVA: 0x00315258 File Offset: 0x00313458
		[ServerVar]
		[ClientVar]
		public static void stall(ConsoleSystem.Arg arg)
		{
			float num = Mathf.Clamp(arg.GetFloat(0, 0f), 0f, 1f);
			arg.ReplyWith("Stalling for " + num.ToString() + " seconds...");
			Thread.Sleep(Mathf.RoundToInt(num * 1000f));
		}

		// Token: 0x060089FF RID: 35327 RVA: 0x003152B0 File Offset: 0x003134B0
		[ServerVar(Help = "Repair all items in inventory")]
		public static void repair_inventory(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			List<global::Item> list = Pool.Get<List<global::Item>>();
			basePlayer.inventory.GetAllItems(list);
			foreach (global::Item item in list)
			{
				if (item != null)
				{
					item.maxCondition = item.info.condition.max;
					item.condition = item.maxCondition;
					item.MarkDirty();
				}
				if (item.contents != null)
				{
					foreach (global::Item item2 in item.contents.itemList)
					{
						item2.maxCondition = item2.info.condition.max;
						item2.condition = item2.maxCondition;
						item2.MarkDirty();
					}
				}
			}
			Pool.Free<global::Item>(ref list, false);
		}

		// Token: 0x06008A00 RID: 35328 RVA: 0x003153C4 File Offset: 0x003135C4
		[ServerVar]
		public static void spawnParachuteTester(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, 50f);
			global::BasePlayer basePlayer = arg.Player();
			global::BasePlayer basePlayer2 = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", basePlayer.transform.position + Vector3.up * @float, Quaternion.LookRotation(basePlayer.eyes.BodyForward()), true) as global::BasePlayer;
			basePlayer2.Spawn();
			basePlayer2.eyes.rotation = basePlayer.eyes.rotation;
			basePlayer2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			Inventory.copyTo(basePlayer, basePlayer2);
			if (!basePlayer2.HasValidParachuteEquipped())
			{
				basePlayer2.inventory.containerWear.GiveItem(global::ItemManager.CreateByName("parachute", 1, 0UL), null, global::GiveItemOptions.None);
			}
			basePlayer2.RequestParachuteDeploy();
		}

		// Token: 0x06008A01 RID: 35329 RVA: 0x00315480 File Offset: 0x00313680
		[ServerVar]
		public static string testTutorialCinematic(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || !basePlayer.IsInTutorial)
			{
				return "Requires a player";
			}
			global::TutorialIsland currentTutorialIsland = basePlayer.GetCurrentTutorialIsland();
			if (currentTutorialIsland == null)
			{
				return "Invalid island";
			}
			Transform transform = currentTutorialIsland.transform.FindChildRecursive("KayakMissionPoint");
			if (transform == null)
			{
				return "Can't find KayakMissionPoint on island";
			}
			global::Kayak kayak = global::GameManager.server.CreateEntity("assets/content/vehicles/boats/kayak/kayak.prefab", transform.position, transform.rotation, true) as global::Kayak;
			kayak.Spawn();
			kayak.WantsMount(basePlayer);
			currentTutorialIsland.StartEndingCinematic(basePlayer);
			return "Playing cinematic";
		}

		// Token: 0x06008A02 RID: 35330 RVA: 0x0031551C File Offset: 0x0031371C
		[ServerVar(Help = "If a player ends up stuck on a tutorial for any reason this will clear the island and reset the player (will also kill player)")]
		public static void clearTutorialForPlayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			if (player == null)
			{
				arg.ReplyWith("Please provide a player");
				return;
			}
			if (player.IsInTutorial)
			{
				global::TutorialIsland currentTutorialIsland = player.GetCurrentTutorialIsland();
				if (currentTutorialIsland != null)
				{
					currentTutorialIsland.Return();
				}
				player.ClearTutorial();
				player.Hurt(99999f);
				player.ClearTutorial_PostDeath();
			}
		}

		// Token: 0x06008A03 RID: 35331 RVA: 0x0031557C File Offset: 0x0031377C
		[ServerVar(Help = "<shortname> (optional: <radius>) - Delete entities with the given short prefab name")]
		public static void deleteEntitiesByShortname(ConsoleSystem.Arg arg)
		{
			string text = arg.GetString(0, "").ToLower();
			float @float = arg.GetFloat(1, 0f);
			global::BasePlayer basePlayer = arg.Player();
			using (PooledList<global::BaseNetworkable> pooledList = Pool.Get<PooledList<global::BaseNetworkable>>())
			{
				foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
				{
					if (baseNetworkable.ShortPrefabName == text && (@float == 0f || (basePlayer != null && basePlayer.Distance(baseNetworkable as global::BaseEntity) <= @float)))
					{
						pooledList.Add(baseNetworkable);
					}
				}
				if (pooledList.IsEmpty<global::BaseNetworkable>())
				{
					arg.ReplyWith("Did not find any " + text);
				}
				else
				{
					arg.ReplyWith(string.Format("Deleting {0} {1}", pooledList.Count, text));
					foreach (global::BaseNetworkable baseNetworkable2 in pooledList)
					{
						baseNetworkable2.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
			}
		}

		// Token: 0x06008A04 RID: 35332 RVA: 0x003156B8 File Offset: 0x003138B8
		[ServerVar(Help = "Delete entities by id. Supports multiple arguments")]
		public static void deleteEntityById(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < arg.Args.Length; i++)
			{
				NetworkableId entityID = arg.GetEntityID(i, default(NetworkableId));
				global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(entityID);
				if (baseNetworkable != null)
				{
					stringBuilder.AppendLine(string.Format("Deleting {0}", baseNetworkable));
					baseNetworkable.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A05 RID: 35333 RVA: 0x0031572C File Offset: 0x0031392C
		[ServerVar]
		public static void printgroups(ConsoleSystem.Arg arg)
		{
			UnityEngine.Debug.Log("Server");
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				UnityEngine.Debug.Log(string.Format("{0}:{1}{2}", baseNetworkable.PrefabName, baseNetworkable.net.group.ID, baseNetworkable.net.group.restricted ? "/Restricted" : string.Empty));
			}
		}

		// Token: 0x06008A06 RID: 35334 RVA: 0x003157CC File Offset: 0x003139CC
		[ServerVar(Help = "Takes you in and out of your current network group, causing you to delete and then download all entities in your PVS again")]
		public static void flushgroup(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			basePlayer.net.SwitchGroup(global::BaseNetworkable.LimboNetworkGroup);
			basePlayer.UpdateNetworkGroup();
		}

		// Token: 0x06008A07 RID: 35335 RVA: 0x00315804 File Offset: 0x00313A04
		[ServerVar(Help = "Break the current held object")]
		public static void breakheld(ConsoleSystem.Arg arg)
		{
			global::Item activeItem = arg.Player().GetActiveItem();
			if (activeItem == null)
			{
				return;
			}
			activeItem.LoseCondition(activeItem.condition * 2f);
		}

		// Token: 0x06008A08 RID: 35336 RVA: 0x00315834 File Offset: 0x00313A34
		[ServerVar(Help = "Breaks the currently held shield")]
		public static void breakshield(ConsoleSystem.Arg arg)
		{
			global::Shield shield;
			if (arg.Player().GetActiveShield(out shield) && shield.GetItem() != null)
			{
				shield.GetItem().LoseCondition(999f);
			}
		}

		// Token: 0x06008A09 RID: 35337 RVA: 0x00315868 File Offset: 0x00313A68
		[ServerVar(Help = "Almost break the current held object")]
		public static void breakheld_almost(ConsoleSystem.Arg arg)
		{
			global::Item activeItem = arg.Player().GetActiveItem();
			if (activeItem == null)
			{
				return;
			}
			if (!activeItem.hasCondition)
			{
				return;
			}
			activeItem.condition = 1f;
		}

		// Token: 0x06008A0A RID: 35338 RVA: 0x0031589C File Offset: 0x00313A9C
		[ServerVar(Help = "Reset all puzzles. Optionally provide a number to only reset puzzles within a radius.")]
		public static void puzzlereset(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (global::PuzzleReset puzzleReset in global::PuzzleReset.AllResets)
			{
				global::BasePlayer basePlayer = arg.Player();
				if (basePlayer != null)
				{
					string[] args = arg.Args;
					if (args != null && args.Length != 0)
					{
						int @int = arg.GetInt(0, int.MaxValue);
						if (Vector3.Distance(puzzleReset.transform.position, basePlayer.transform.position) > (float)@int)
						{
							continue;
						}
					}
				}
				stringBuilder.AppendLine(string.Format("Resetting puzzle at: {0}", puzzleReset.transform.position));
				puzzleReset.DoReset();
				puzzleReset.ResetTimer();
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A0B RID: 35339 RVA: 0x00315980 File Offset: 0x00313B80
		[ServerVar(EditorOnly = true, Help = "respawn all puzzles from their prefabs")]
		public static void puzzleprefabrespawn(ConsoleSystem.Arg arg)
		{
			foreach (global::BaseNetworkable baseNetworkable in (from x in global::BaseNetworkable.serverEntities
			where x is global::IOEntity && global::PrefabAttribute.server.Find<global::Construction>(x.prefabID) == null
			select x).ToList<global::BaseNetworkable>())
			{
				baseNetworkable.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				GameObject gameObject = global::GameManager.server.FindPrefab(monumentInfo.gameObject.name);
				if (!(gameObject == null))
				{
					Dictionary<global::IOEntity, global::IOEntity> dictionary = new Dictionary<global::IOEntity, global::IOEntity>();
					global::IOEntity[] componentsInChildren = gameObject.GetComponentsInChildren<global::IOEntity>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						global::IOEntity ioentity = componentsInChildren[i];
						Quaternion rot = monumentInfo.transform.rotation * ioentity.transform.rotation;
						Vector3 pos = monumentInfo.transform.TransformPoint(ioentity.transform.position);
						global::BaseEntity newEntity = global::GameManager.server.CreateEntity(ioentity.PrefabName, pos, rot, true);
						global::IOEntity ioentity2 = newEntity as global::IOEntity;
						if (ioentity2 != null)
						{
							dictionary.Add(ioentity, ioentity2);
							global::DoorManipulator doorManipulator = newEntity as global::DoorManipulator;
							if (doorManipulator != null)
							{
								List<global::Door> list = Pool.Get<List<global::Door>>();
								global::Vis.Entities<global::Door>(newEntity.transform.position, 10f, list, -1, QueryTriggerInteraction.Collide);
								global::Door door = (from x in list
								orderby x.Distance(newEntity.transform.position)
								select x).FirstOrDefault<global::Door>();
								if (door != null)
								{
									doorManipulator.targetDoor = door;
								}
								Pool.FreeUnmanaged<global::Door>(ref list);
							}
							global::CardReader cardReader = newEntity as global::CardReader;
							if (cardReader != null)
							{
								global::CardReader cardReader2 = ioentity as global::CardReader;
								if (cardReader2 != null)
								{
									cardReader.accessLevel = cardReader2.accessLevel;
									cardReader.accessDuration = cardReader2.accessDuration;
								}
							}
							global::TimerSwitch timerSwitch = newEntity as global::TimerSwitch;
							if (timerSwitch != null)
							{
								global::TimerSwitch timerSwitch2 = ioentity as global::TimerSwitch;
								if (timerSwitch2 != null)
								{
									timerSwitch.timerLength = timerSwitch2.timerLength;
								}
							}
						}
					}
					foreach (KeyValuePair<global::IOEntity, global::IOEntity> keyValuePair in dictionary)
					{
						global::IOEntity key = keyValuePair.Key;
						global::IOEntity value = keyValuePair.Value;
						for (int j = 0; j < key.outputs.Length; j++)
						{
							if (!(key.outputs[j].connectedTo.ioEnt == null))
							{
								value.outputs[j].connectedTo.ioEnt = dictionary[key.outputs[j].connectedTo.ioEnt];
								value.outputs[j].connectedToSlot = key.outputs[j].connectedToSlot;
							}
						}
					}
					foreach (global::IOEntity ioentity3 in dictionary.Values)
					{
						ioentity3.Spawn();
					}
				}
			}
		}

		// Token: 0x06008A0C RID: 35340 RVA: 0x00315D48 File Offset: 0x00313F48
		[ServerVar(Help = "Break all the items in your inventory whose name match the passed string")]
		public static void breakitem(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "");
			foreach (global::Item item in arg.Player().inventory.containerMain.itemList)
			{
				if (item.info.shortname.Contains(@string, CompareOptions.IgnoreCase) && item.hasCondition)
				{
					item.LoseCondition(item.condition * 2f);
				}
			}
		}

		// Token: 0x06008A0D RID: 35341 RVA: 0x00315DE0 File Offset: 0x00313FE0
		[ServerVar(ClientAdmin = true, Help = "Refills the vital of a target player. eg. debug.refillsvital jim - leave blank to target yourself, can take multiple players at once. Will revive players if they are injured. To disable this, pass in --no-recover as the first argument.")]
		public static void refillvitals(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			int num = 0;
			bool shouldPlayerRecover = true;
			if (arg.GetString(0, "") == "--no-recover")
			{
				shouldPlayerRecover = false;
				num++;
			}
			arg.TryRemoveKeyBindEventArgs();
			if (arg.Args == null || num >= arg.Args.Length)
			{
				Debugging.RefillPlayerVitals(basePlayer, shouldPlayerRecover);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = num; i < arg.Args.Length; i++)
			{
				string @string = arg.GetString(i, "");
				global::BasePlayer basePlayer2;
				if (@string == basePlayer.displayName)
				{
					basePlayer2 = basePlayer;
				}
				else
				{
					basePlayer2 = (string.IsNullOrEmpty(@string) ? null : arg.GetPlayerOrSleeperOrBot(i));
				}
				if (basePlayer2 == null)
				{
					stringBuilder.AppendLine("Could not find player '" + @string + "'");
				}
				else
				{
					Debugging.RefillPlayerVitals(basePlayer2, shouldPlayerRecover);
					stringBuilder.AppendLine("Refilled '" + @string + "' vitals");
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A0E RID: 35342 RVA: 0x00315EF0 File Offset: 0x003140F0
		[ServerVar(ClientAdmin = true, Help = "Refills the vitals of all active players on the server. Will revive players if they are injured. To disable this, pass in --no-recover as the first argument.")]
		public static void refillvitalsall(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool shouldPlayerRecover = arg.GetString(0, "") != "--no-recover";
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer == null))
				{
					Debugging.RefillPlayerVitals(basePlayer, shouldPlayerRecover);
					stringBuilder.AppendLine("Refilled player '" + basePlayer.displayName + "' vitals");
				}
			}
			foreach (global::BasePlayer basePlayer2 in global::BasePlayer.bots)
			{
				if (!(basePlayer2 == null))
				{
					Debugging.RefillPlayerVitals(basePlayer2, shouldPlayerRecover);
					stringBuilder.AppendLine("Refilled bot '" + basePlayer2.displayName + "' vitals");
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A0F RID: 35343 RVA: 0x00315FFC File Offset: 0x003141FC
		private static void RefillPlayerVitals(global::BasePlayer player, bool shouldPlayerRecover)
		{
			if (shouldPlayerRecover && player.IsWounded())
			{
				player.StopWounded(null);
			}
			Debugging.AdjustHealth(player, 1000f, null);
			Debugging.AdjustCalories(player, 1000f, 1f);
			Debugging.AdjustHydration(player, 1000f, 1f);
			Debugging.AdjustRadiation(player, -10000f, 1f);
			Debugging.AdjustBleeding(player, -10000f, 1f);
		}

		// Token: 0x06008A10 RID: 35344 RVA: 0x00316068 File Offset: 0x00314268
		[ServerVar(Help = "To disable revival if player is downed, pass in --no-recover as the first argument.")]
		public static void heal(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			bool flag = true;
			int num = 0;
			if (arg.GetString(0, "") == "--no-recover")
			{
				flag = false;
				num++;
			}
			if (flag && basePlayer.IsWounded())
			{
				basePlayer.StopWounded(null);
			}
			Debugging.AdjustHealth(basePlayer, (float)arg.GetInt(num, 1), null);
		}

		// Token: 0x06008A11 RID: 35345 RVA: 0x003160C0 File Offset: 0x003142C0
		[ServerVar]
		public static void hurt(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			int @int = arg.GetInt(0, 1);
			string @string = arg.GetString(1, string.Empty);
			global::HitInfo hitInfo = new global::HitInfo(basePlayer, basePlayer, Rust.DamageType.Bullet, (float)@int);
			if (!string.IsNullOrEmpty(@string))
			{
				hitInfo.HitBone = global::StringPool.Get(@string);
			}
			basePlayer.OnAttacked(hitInfo);
		}

		// Token: 0x06008A12 RID: 35346 RVA: 0x00316114 File Offset: 0x00314314
		[ServerVar]
		public static void eat(ConsoleSystem.Arg arg)
		{
			Debugging.AdjustCalories(arg.Player(), (float)arg.GetInt(0, 1), (float)arg.GetInt(1, 1));
		}

		// Token: 0x06008A13 RID: 35347 RVA: 0x00316134 File Offset: 0x00314334
		[ServerVar]
		public static void drink(ConsoleSystem.Arg arg)
		{
			Debugging.AdjustHydration(arg.Player(), (float)arg.GetInt(0, 1), (float)arg.GetInt(1, 1));
		}

		// Token: 0x06008A14 RID: 35348 RVA: 0x00316154 File Offset: 0x00314354
		[ServerVar]
		public static void sethealth(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Please enter an amount.");
				return;
			}
			int @int = arg.GetInt(0, 0);
			global::BasePlayer usePlayer = Debugging.GetUsePlayer(arg, 1);
			if (usePlayer)
			{
				usePlayer.SetHealth((float)@int);
			}
		}

		// Token: 0x06008A15 RID: 35349 RVA: 0x00316198 File Offset: 0x00314398
		[ServerVar]
		public static void setmaxhealth(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Please enter an amount.");
				return;
			}
			int @int = arg.GetInt(0, 0);
			global::BasePlayer usePlayer = Debugging.GetUsePlayer(arg, 1);
			if (usePlayer == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			usePlayer.OverrideMaxHealth((float)@int, true, true);
			if (@int <= 0)
			{
				arg.ReplyWith("Reset max health");
				return;
			}
			arg.ReplyWith(string.Format("Set max health to {0}", @int));
		}

		// Token: 0x06008A16 RID: 35350 RVA: 0x00316210 File Offset: 0x00314410
		[ServerVar]
		public static void setdamage(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Please enter an amount.");
				return;
			}
			int @int = arg.GetInt(0, 0);
			global::BasePlayer usePlayer = Debugging.GetUsePlayer(arg, 1);
			if (usePlayer)
			{
				float damageAmount = usePlayer.health - (float)@int;
				global::HitInfo info = new global::HitInfo(basePlayer, basePlayer, Rust.DamageType.Bullet, damageAmount);
				usePlayer.OnAttacked(info);
			}
		}

		// Token: 0x06008A17 RID: 35351 RVA: 0x00316270 File Offset: 0x00314470
		[ServerVar]
		public static void setfood(ConsoleSystem.Arg arg)
		{
			Debugging.setattribute(arg, global::MetabolismAttribute.Type.Calories);
		}

		// Token: 0x06008A18 RID: 35352 RVA: 0x0031627C File Offset: 0x0031447C
		[ServerVar]
		public static void setwater(ConsoleSystem.Arg arg)
		{
			Debugging.setattribute(arg, global::MetabolismAttribute.Type.Hydration);
		}

		// Token: 0x06008A19 RID: 35353 RVA: 0x00316288 File Offset: 0x00314488
		[ServerVar]
		public static void setradiation(ConsoleSystem.Arg arg)
		{
			Debugging.setattribute(arg, global::MetabolismAttribute.Type.Radiation);
		}

		// Token: 0x06008A1A RID: 35354 RVA: 0x00316294 File Offset: 0x00314494
		private static void AdjustHealth(global::BasePlayer player, float amount, string bone = null)
		{
			player.health += amount;
		}

		// Token: 0x06008A1B RID: 35355 RVA: 0x003162A4 File Offset: 0x003144A4
		private static void AdjustCalories(global::BasePlayer player, float amount, float time = 1f)
		{
			player.metabolism.ApplyChange(global::MetabolismAttribute.Type.Calories, amount, time);
		}

		// Token: 0x06008A1C RID: 35356 RVA: 0x003162B4 File Offset: 0x003144B4
		private static void AdjustHydration(global::BasePlayer player, float amount, float time = 1f)
		{
			player.metabolism.ApplyChange(global::MetabolismAttribute.Type.Hydration, amount, time);
		}

		// Token: 0x06008A1D RID: 35357 RVA: 0x003162C4 File Offset: 0x003144C4
		private static void AdjustRadiation(global::BasePlayer player, float amount, float time = 1f)
		{
			player.metabolism.SetAttribute(global::MetabolismAttribute.Type.Radiation, amount);
		}

		// Token: 0x06008A1E RID: 35358 RVA: 0x003162D4 File Offset: 0x003144D4
		private static void AdjustBleeding(global::BasePlayer player, float amount, float time = 1f)
		{
			player.metabolism.SetAttribute(global::MetabolismAttribute.Type.Bleeding, amount);
		}

		// Token: 0x06008A1F RID: 35359 RVA: 0x003162E4 File Offset: 0x003144E4
		private static void setattribute(ConsoleSystem.Arg arg, global::MetabolismAttribute.Type type)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Please enter an amount.");
				return;
			}
			int @int = arg.GetInt(0, 0);
			global::BasePlayer usePlayer = Debugging.GetUsePlayer(arg, 1);
			if (usePlayer)
			{
				usePlayer.metabolism.SetAttribute(type, (float)@int);
			}
		}

		// Token: 0x06008A20 RID: 35360 RVA: 0x00316330 File Offset: 0x00314530
		private static global::BasePlayer GetUsePlayer(ConsoleSystem.Arg arg, int playerArgument)
		{
			global::BasePlayer result;
			if (arg.HasArgs(playerArgument + 1))
			{
				global::BasePlayer player = arg.GetPlayer(playerArgument);
				if (!player)
				{
					return null;
				}
				result = player;
			}
			else
			{
				result = arg.Player();
			}
			return result;
		}

		// Token: 0x06008A21 RID: 35361 RVA: 0x00316368 File Offset: 0x00314568
		[ServerVar]
		public static void ResetSleepingBagTimers(ConsoleSystem.Arg arg)
		{
			global::SleepingBag.ResetTimersForPlayer(arg.Player());
		}

		// Token: 0x06008A22 RID: 35362 RVA: 0x00316378 File Offset: 0x00314578
		[ServerVar(Help = "Deducts the given number of hours from all spoilable food on the server")]
		public static void FoodSpoilingDeductTimeHours(ConsoleSystem.Arg arg)
		{
			global::ItemModFoodSpoiling.DeductTimeFromAll(TimeSpan.FromHours((double)arg.GetFloat(0, 0f)));
		}

		// Token: 0x06008A23 RID: 35363 RVA: 0x00316394 File Offset: 0x00314594
		[ServerVar(Help = "Spoils all food on the server")]
		public static void FoodSpoilingSpoilAll()
		{
			global::ItemModFoodSpoiling.DeductTimeFromAll(TimeSpan.MaxValue);
		}

		// Token: 0x06008A24 RID: 35364 RVA: 0x003163A0 File Offset: 0x003145A0
		[ServerVar(Help = "Applies the given number of hours to all food in the players inventory")]
		public static void FoodSpoilingInventoryHours(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			int @int = arg.GetInt(0, 0);
			Debugging.<>c__DisplayClass51_0 CS$<>8__locals1;
			CS$<>8__locals1.spoilList = Pool.Get<PooledList<global::Item>>();
			try
			{
				Debugging.<FoodSpoilingInventoryHours>g__FindSpoilableItems|51_0(basePlayer.inventory.containerMain.itemList, ref CS$<>8__locals1);
				Debugging.<FoodSpoilingInventoryHours>g__FindSpoilableItems|51_0(basePlayer.inventory.containerBelt.itemList, ref CS$<>8__locals1);
				foreach (global::Item foodItem in CS$<>8__locals1.spoilList)
				{
					global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.DeductTimeFromFoodItem(foodItem, (float)@int * 60f * 60f, true);
				}
			}
			finally
			{
				if (CS$<>8__locals1.spoilList != null)
				{
					((IDisposable)CS$<>8__locals1.spoilList).Dispose();
				}
			}
		}

		// Token: 0x06008A25 RID: 35365 RVA: 0x00316474 File Offset: 0x00314674
		[ServerVar]
		public static void ForceChickensSpawnEgg(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, 50f);
			if (arg.Player() == null)
			{
				return;
			}
			using (PooledList<global::Chicken> pooledList = Pool.Get<PooledList<global::Chicken>>())
			{
				global::Vis.Entities<global::Chicken>(arg.Player().transform.position, @float, pooledList, 2048, QueryTriggerInteraction.Collide);
				foreach (global::Chicken chicken in pooledList)
				{
					if (chicken.isServer)
					{
						chicken.SpawnEgg();
					}
				}
			}
		}

		// Token: 0x06008A26 RID: 35366 RVA: 0x00316520 File Offset: 0x00314720
		[ServerVar]
		public static void dropWorldItems(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			int @int = arg.GetInt(0, 0);
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(arg.GetString(1, ""));
			Vector3 vector = basePlayer.eyes.HeadRay().GetPoint(1f);
			if (itemDefinition == null)
			{
				return;
			}
			for (int i = 0; i < @int; i++)
			{
				global::ItemManager.Create(itemDefinition, 1, 0UL, true).Drop(vector, Vector3.zero, Quaternion.identity);
				vector += Vector3.up * 0.3f;
			}
		}

		// Token: 0x06008A27 RID: 35367 RVA: 0x003165C0 File Offset: 0x003147C0
		[ServerVar(Help = "Spawns one of every deployable in a grid")]
		public static void spawn_all_deployables(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || (!basePlayer.IsAdmin && !basePlayer.IsDeveloper))
			{
				arg.ReplyWith("Must be called by admin player");
				return;
			}
			arg.ReplyWith("Spawning all deployables");
			bool stability = ConVar.Server.stability;
			ConVar.Server.stability = false;
			try
			{
				Vector3 position = basePlayer.transform.position;
				List<global::ItemModDeployable> list = (from x in global::ItemManager.itemList
				select x.GetComponent<global::ItemModDeployable>() into x
				where x != null
				select x).ToList<global::ItemModDeployable>();
				int num = 12;
				float num2 = Mathf.Ceil(Mathf.Sqrt((float)list.Count));
				float num3 = num2 * (float)num / 2f;
				for (int i = 0; i < list.Count; i++)
				{
					Vector3 pos = new Vector3(position.x - num3 + (float)num * ((float)i % num2), position.y, position.z - num3 + (float)num * Mathf.Floor((float)i / num2));
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(list[i].entityPrefab.resourcePath, pos, default(Quaternion), true);
					if (baseEntity != null)
					{
						baseEntity.Spawn();
					}
				}
			}
			finally
			{
				ConVar.Server.stability = stability;
			}
		}

		// Token: 0x06008A28 RID: 35368 RVA: 0x0031673C File Offset: 0x0031493C
		[ServerVar]
		public static void removeOverlappingStaticSpawnPoints(ConsoleSystem.Arg arg)
		{
			using (PooledList<global::StaticRespawnArea> pooledList = Pool.Get<PooledList<global::StaticRespawnArea>>())
			{
				foreach (global::StaticRespawnArea item in global::StaticRespawnArea.staticRespawnAreas)
				{
					pooledList.Add(item);
				}
				int num = 0;
				for (int i = 0; i < pooledList.Count; i++)
				{
					global::StaticRespawnArea staticRespawnArea = pooledList[i];
					bool flag = false;
					foreach (global::StaticRespawnArea staticRespawnArea2 in pooledList)
					{
						if (staticRespawnArea2 != staticRespawnArea && staticRespawnArea2.Distance(staticRespawnArea) < 1f)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						pooledList.RemoveAt(i);
						i--;
						num++;
						staticRespawnArea.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
				arg.ReplyWith(string.Format("Destroyed {0} overlapping static spawn points", num));
			}
		}

		// Token: 0x06008A29 RID: 35369 RVA: 0x00316860 File Offset: 0x00314A60
		[ServerVar]
		public static void setUnloadableCarFillPercent(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			Vector3 position = basePlayer.transform.position;
			using (PooledList<global::TrainCarUnloadable> pooledList = Pool.Get<PooledList<global::TrainCarUnloadable>>())
			{
				global::Vis.Entities<global::TrainCarUnloadable>(position, 3f, pooledList, 8192, QueryTriggerInteraction.Collide);
				float num = Mathf.Clamp01(arg.GetFloat(0, 0f));
				foreach (global::TrainCarUnloadable trainCarUnloadable in pooledList)
				{
					if (trainCarUnloadable.isServer)
					{
						foreach (global::Item item in trainCarUnloadable.GetStorageContainer().inventory.itemList)
						{
							item.amount = Mathf.Max(Mathf.RoundToInt(num), 1);
						}
						trainCarUnloadable.SetLootPercentage(num);
						trainCarUnloadable.SetVisualOreLevel(num);
						trainCarUnloadable.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
						arg.ReplyWith(string.Format("Set ore level to {0} on {1}", num, trainCarUnloadable.PrefabName));
					}
				}
			}
		}

		// Token: 0x06008A2A RID: 35370 RVA: 0x003169A4 File Offset: 0x00314BA4
		[ServerVar(Help = "fillmounts <radius> - Spawns and mounts a player on every mount point in radius")]
		public static void fillmounts(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			Vector3 position = basePlayer.transform.position;
			int num = Mathf.Clamp(arg.GetInt(0, 0), 0, 100);
			int layerMask = 1218519297;
			using (PooledList<global::BaseMountable> pooledList = Pool.Get<PooledList<global::BaseMountable>>())
			{
				global::Vis.Entities<global::BaseMountable>(position, (float)num, pooledList, layerMask, QueryTriggerInteraction.Collide);
				foreach (global::BaseMountable baseMountable in pooledList)
				{
					if (baseMountable.isServer)
					{
						global::BaseVehicle baseVehicle = baseMountable as global::BaseVehicle;
						if (baseVehicle != null)
						{
							using (global::BaseVehicle.Enumerator enumerator2 = baseVehicle.allMountPoints.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									global::BaseVehicle.MountPointInfo mountPointInfo = enumerator2.Current;
									if (mountPointInfo != null && mountPointInfo.mountable != null && !mountPointInfo.mountable.AnyMounted())
									{
										Debugging.SpawnAndMountPlayer(mountPointInfo.mountable, arg);
									}
								}
								continue;
							}
						}
						if (!baseMountable.AnyMounted())
						{
							Debugging.SpawnAndMountPlayer(baseMountable, arg);
						}
					}
				}
			}
		}

		// Token: 0x06008A2B RID: 35371 RVA: 0x00316AF0 File Offset: 0x00314CF0
		private static void SpawnAndMountPlayer(global::BaseMountable mountable, ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", default(Vector3), default(Quaternion), true) as global::BasePlayer;
			basePlayer.Spawn();
			mountable.AttemptMount(basePlayer, false);
			if (!basePlayer.isMounted)
			{
				arg.ReplyWith("Failed to mount: " + mountable.ShortPrefabName);
				basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06008A2C RID: 35372 RVA: 0x00316B58 File Offset: 0x00314D58
		[ServerVar(Help = "Spawn lots of IO entities to lag the server")]
		public static void bench_io(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || !basePlayer.IsAdmin)
			{
				return;
			}
			int @int = arg.GetInt(0, 50);
			string name = arg.GetString(1, "water_catcher_small");
			List<global::IOEntity> list = new List<global::IOEntity>();
			global::WaterCatcher waterCatcher = null;
			Vector3 position = arg.Player().transform.position;
			string[] array = (from x in global::GameManifest.Current.entities
			where Path.GetFileNameWithoutExtension(x).Contains(name, CompareOptions.IgnoreCase)
			select x.ToLower()).ToArray<string>();
			if (array.Length == 0)
			{
				arg.ReplyWith("Couldn't find io prefab \"" + array[0] + "\"");
				return;
			}
			if (array.Length > 1)
			{
				string text = array.FirstOrDefault((string x) => string.Compare(Path.GetFileNameWithoutExtension(x), name, StringComparison.OrdinalIgnoreCase) == 0);
				if (text == null)
				{
					UnityEngine.Debug.Log(string.Format("{0} failed to find io entity \"{1}\"", arg, name));
					arg.ReplyWith("Unknown entity - could be:\n\n" + string.Join("\n", array.Select(new Func<string, string>(Path.GetFileNameWithoutExtension)).ToArray<string>()));
					return;
				}
				array[0] = text;
			}
			for (int i = 0; i < @int; i++)
			{
				Vector3 pos = position + new Vector3((float)(i * 5), 0f, 0f);
				Quaternion identity = Quaternion.identity;
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(array[0], pos, identity, true);
				if (baseEntity)
				{
					baseEntity.Spawn();
					global::WaterCatcher component = baseEntity.GetComponent<global::WaterCatcher>();
					if (component)
					{
						list.Add(component);
						if (waterCatcher != null)
						{
							Debugging.<bench_io>g__Connect|59_0(waterCatcher, component);
						}
						if (i == @int - 1)
						{
							Debugging.<bench_io>g__Connect|59_0(component, list.First<global::IOEntity>());
						}
						waterCatcher = component;
					}
				}
			}
		}

		// Token: 0x06008A2D RID: 35373 RVA: 0x00316D34 File Offset: 0x00314F34
		[ServerVar]
		[Help("Arg0: mission stage (int), Arg1: block objective resetting (bool, default false)")]
		public static void completeMissionStage(ConsoleSystem.Arg arg)
		{
			int @int = arg.GetInt(0, -1);
			bool @bool = arg.GetBool(1, false);
			global::BasePlayer basePlayer = arg.Player();
			global::BaseMission.MissionInstance missionInstance;
			if (basePlayer != null && basePlayer.TryGetActiveMissionInstance(out missionInstance))
			{
				int i = 0;
				while (i < missionInstance.objectiveStatuses.Count)
				{
					global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = missionInstance.objectiveStatuses[i];
					if (!objectiveStatus.completed && (i == @int || (@int == -1 && !objectiveStatus.completed)))
					{
						global::MissionObjective missionObjective = missionInstance.GetMission().objectives[i].Get();
						missionObjective.ServerObjectiveStarted(basePlayer, i, missionInstance);
						missionObjective.CompleteObjective(i, missionInstance, basePlayer);
						if (@bool)
						{
							objectiveStatus.blockReset = true;
							return;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
		}

		// Token: 0x06008A2E RID: 35374 RVA: 0x00316DE8 File Offset: 0x00314FE8
		[ServerVar]
		public static void completeMission(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			global::BaseMission.MissionInstance missionInstance;
			if (basePlayer != null && basePlayer.TryGetActiveMissionInstance(out missionInstance))
			{
				for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
				{
					if (!missionInstance.objectiveStatuses[i].completed)
					{
						missionInstance.GetMission().objectives[i].objective.CompleteObjective(i, missionInstance, basePlayer);
					}
				}
			}
		}

		// Token: 0x06008A2F RID: 35375 RVA: 0x00316E54 File Offset: 0x00315054
		[ServerVar(Help = "Prints out the topologies at your position")]
		public static void print_topologies(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			StringBuilder stringBuilder = Pool.Get<StringBuilder>();
			int topology = global::TerrainMeta.TopologyMap.GetTopology(basePlayer.transform.position);
			foreach (object obj in Enum.GetValues(typeof(TerrainTopology.Enum)))
			{
				TerrainTopology.Enum @enum = (TerrainTopology.Enum)obj;
				int num = (int)@enum;
				if ((topology & num) == num)
				{
					stringBuilder.AppendLine(@enum.ToString());
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
			Pool.FreeUnmanaged(ref stringBuilder);
		}

		// Token: 0x06008A30 RID: 35376 RVA: 0x00316F14 File Offset: 0x00315114
		[ServerUserVar]
		public static void startTutorial(ConsoleSystem.Arg arg)
		{
			if (!ConVar.Server.tutorialEnabled)
			{
				arg.ReplyWith("Tutorial is not enabled on this server");
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null && !basePlayer.IsInTutorial)
			{
				basePlayer.StartTutorial(false);
			}
		}

		// Token: 0x06008A31 RID: 35377 RVA: 0x00316F54 File Offset: 0x00315154
		[ServerVar]
		public static void completeTutorial(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null && basePlayer.IsInTutorial)
			{
				global::TutorialIsland currentTutorialIsland = basePlayer.GetCurrentTutorialIsland();
				if (currentTutorialIsland != null)
				{
					currentTutorialIsland.OnPlayerCompletedTutorial(basePlayer, false, false);
				}
			}
		}

		// Token: 0x06008A32 RID: 35378 RVA: 0x00316F94 File Offset: 0x00315194
		[ServerUserVar(ServerAdmin = false)]
		public static void quitTutorial(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null && basePlayer.IsInTutorial)
			{
				global::TutorialIsland currentTutorialIsland = basePlayer.GetCurrentTutorialIsland();
				if (currentTutorialIsland != null)
				{
					currentTutorialIsland.OnPlayerCompletedTutorial(basePlayer, true, true);
				}
			}
		}

		// Token: 0x06008A33 RID: 35379 RVA: 0x00316FD4 File Offset: 0x003151D4
		[ServerVar]
		public static void tutorialStatus(ConsoleSystem.Arg arg)
		{
			ListHashSet<global::TutorialIsland> tutorialList = global::TutorialIsland.GetTutorialList(true);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Index",
					"ID",
					"Player Name",
					"Duration",
					"IsConnected"
				});
				int num = 0;
				foreach (global::TutorialIsland tutorialIsland in tutorialList)
				{
					global::BasePlayer basePlayer = tutorialIsland.ForPlayer.Get(true);
					textTable.AddRow(new string[]
					{
						num++.ToString(),
						(tutorialIsland.net.group.ID - 1U).ToString(),
						(basePlayer != null) ? basePlayer.displayName : "NULL",
						tutorialIsland.TutorialDuration.ToShortString(),
						(basePlayer != null) ? basePlayer.IsConnected.ToString() : "NULL"
					});
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(string.Format("Tutorial islands in use: {0}/{1}", num, global::TutorialIsland.MaxTutorialIslandCount));
				stringBuilder.AppendLine(textTable.ToString());
				arg.ReplyWith(stringBuilder.ToString());
			}
		}

		// Token: 0x06008A34 RID: 35380 RVA: 0x00317170 File Offset: 0x00315370
		[ServerVar(Help = "Make admin invisible")]
		public static void invis(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			bool @bool = arg.GetBool(0, !basePlayer.isInvisible);
			if (@bool && !basePlayer.isInvisible)
			{
				if (Interface.CallHook("OnPlayerVanish", basePlayer) != null)
				{
					return;
				}
				foreach (Connection connection in basePlayer.net.group.subscribers)
				{
					global::BasePlayer basePlayer2 = connection.player as global::BasePlayer;
					if (connection != basePlayer.net.connection && basePlayer.ShouldNetworkTo(basePlayer2) && !basePlayer2.IsSpectating())
					{
						basePlayer.DestroyOnClient(connection);
					}
				}
				if (global::ServerOcclusion.OcclusionEnabled && global::BasePlayer.UseOcclusionV2)
				{
					basePlayer.OcclusionMakeSubscribersForget();
				}
				basePlayer.isInvisible = true;
				global::BasePlayer.invisPlayers.Add(basePlayer);
				basePlayer.DisablePlayerCollider();
				Rust.Ai.SimpleAIMemory.AddIgnorePlayer(basePlayer);
				global::BaseEntity.Query.Server.RemovePlayer(basePlayer);
				Interface.CallHook("OnPlayerVanished", basePlayer);
			}
			else if (!@bool && basePlayer.isInvisible)
			{
				if (Interface.CallHook("OnPlayerUnvanish", basePlayer) != null)
				{
					return;
				}
				basePlayer.isInvisible = false;
				global::BasePlayer.invisPlayers.Remove(basePlayer);
				basePlayer.EnablePlayerCollider();
				if (!global::ServerOcclusion.OcclusionEnabled || !global::BasePlayer.UseOcclusionV2)
				{
					foreach (Connection connection2 in basePlayer.net.group.subscribers)
					{
						global::BasePlayer player = connection2.player as global::BasePlayer;
						if (basePlayer.ShouldNetworkTo(player))
						{
							basePlayer.SendAsSnapshotWithChildren(player, true);
						}
					}
				}
				Rust.Ai.SimpleAIMemory.RemoveIgnorePlayer(basePlayer);
				global::BaseEntity.Query.Server.RemovePlayer(basePlayer);
				global::BaseEntity.Query.Server.AddPlayer(basePlayer);
				Interface.CallHook("OnPlayerUnvanished", basePlayer);
			}
			arg.ReplyWith("Invis: " + basePlayer.isInvisible.ToString());
			basePlayer.Command("debug.setinvis_ui", new object[]
			{
				basePlayer.isInvisible
			});
		}

		// Token: 0x06008A35 RID: 35381 RVA: 0x003173A0 File Offset: 0x003155A0
		[ServerVar]
		public static void clearPlayerModifiers(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			int count = basePlayer.modifiers.All.Count;
			basePlayer.modifiers.RemoveAll();
			arg.ReplyWith(string.Format("Removed {0} modifiers", count));
		}

		// Token: 0x06008A36 RID: 35382 RVA: 0x003173F0 File Offset: 0x003155F0
		[ServerVar]
		public static void applyBuildingBlockRandomisation(ConsoleSystem.Arg arg)
		{
			int @int = arg.GetInt(0, 0);
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			RaycastHit hit;
			if (global::GamePhysics.Trace(basePlayer.eyes.HeadRay(), 0f, out hit, 3f, 2097408, QueryTriggerInteraction.UseGlobal, null))
			{
				global::SimpleBuildingBlock simpleBuildingBlock = hit.GetEntity() as global::SimpleBuildingBlock;
				if (simpleBuildingBlock != null)
				{
					simpleBuildingBlock.SetVariant(@int);
				}
			}
		}

		// Token: 0x06008A37 RID: 35383 RVA: 0x00317454 File Offset: 0x00315654
		[ServerVar]
		public static void vineSwingingReport(ConsoleSystem.Arg arg)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				if (baseNetworkable is global::VineSwingingTree)
				{
					num++;
				}
				global::VineMountable vineMountable = baseNetworkable as global::VineMountable;
				if (vineMountable != null)
				{
					num2++;
					num3 += vineMountable.DestinationCount;
				}
			}
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Entity",
					"Count"
				});
				textTable.AddRow(new string[]
				{
					"VineTrees",
					num.ToString()
				});
				textTable.AddRow(new string[]
				{
					"VineMountables",
					num2.ToString()
				});
				textTable.AddRow(new string[]
				{
					"VineMountableDirections",
					((float)num3 / (float)num2).ToString()
				});
				arg.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008A38 RID: 35384 RVA: 0x00317574 File Offset: 0x00315774
		[ServerVar]
		public static void vineSwingingHighlight(ConsoleSystem.Arg arg)
		{
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::VineMountable vineMountable = baseNetworkable as global::VineMountable;
				if (vineMountable != null)
				{
					vineMountable.Highlight(arg.Player());
				}
			}
		}

		// Token: 0x06008A39 RID: 35385 RVA: 0x003175D4 File Offset: 0x003157D4
		[ServerVar]
		public static void respawnVineTreesInRadius(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			float @float = arg.GetFloat(0, 0f);
			using (PooledList<Collider> pooledList = Pool.Get<PooledList<Collider>>())
			{
				global::GamePhysics.OverlapSphere(basePlayer.transform.position, @float, pooledList, 1073741824, QueryTriggerInteraction.Ignore);
				int num = 0;
				int num2 = 0;
				using (PooledList<global::VineSwingingTreeStump> pooledList2 = Pool.Get<PooledList<global::VineSwingingTreeStump>>())
				{
					foreach (Collider collider in pooledList)
					{
						global::VineSwingingTreeStump vineSwingingTreeStump = collider.ToBaseEntity(false) as global::VineSwingingTreeStump;
						if (vineSwingingTreeStump != null && vineSwingingTreeStump.isServer && !pooledList2.Contains(vineSwingingTreeStump))
						{
							pooledList2.Add(vineSwingingTreeStump);
							if (vineSwingingTreeStump.RespawnTree())
							{
								num++;
							}
							else
							{
								num2++;
							}
						}
					}
					arg.ReplyWith(string.Format("Respawned {0} trees in {1}m, {2} were blocked by players", num, @float, num2));
				}
			}
		}

		// Token: 0x06008A3A RID: 35386 RVA: 0x00317700 File Offset: 0x00315900
		[ServerVar]
		public static void conveyorStrictModeReport(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (global::IndustrialConveyor industrialConveyor in global::BaseEntity.Util.FindAll<global::IndustrialConveyor>())
			{
				if (industrialConveyor.strictMode)
				{
					stringBuilder.AppendLine(string.Format("{0}", industrialConveyor.transform.position));
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008A3B RID: 35387 RVA: 0x00317760 File Offset: 0x00315960
		[ServerVar]
		public static void test_custom_vitals(ConsoleSystem.Arg arg)
		{
			int num = Mathf.Clamp(arg.GetInt(0, 1), 0, 100);
			int @int = arg.GetInt(1, 60);
			string @string = arg.GetString(2, "ss");
			CustomVitals customVitals = new CustomVitals
			{
				vitals = new List<CustomVitalInfo>()
			};
			for (int i = 0; i < num; i++)
			{
				customVitals.vitals.Add(new CustomVitalInfo
				{
					active = true,
					backgroundColor = Color.red,
					iconColor = Color.green,
					leftTextColor = Color.blue,
					rightTextColor = Color.yellow,
					leftText = "Left",
					rightText = "Right {timeleft:" + @string + "}",
					timeLeft = @int
				});
			}
			global::CommunityEntity.ServerInstance.SendCustomVitals(arg.Player(), customVitals);
		}

		// Token: 0x06008A3C RID: 35388 RVA: 0x00317834 File Offset: 0x00315A34
		[ServerVar(Help = "0 = can't throw, 1 = can throw & melee, 2 = only throwable")]
		public static void setthrowable(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("This can only be ran by players");
				return;
			}
			global::BaseMelee baseMelee = basePlayer.GetHeldEntity() as global::BaseMelee;
			if (baseMelee == null)
			{
				arg.ReplyWith("You must be holding a melee weapon");
				return;
			}
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Format is 'setthrowable {0-2}");
				return;
			}
			int @int = arg.GetInt(0, 0);
			switch (@int)
			{
			case 0:
				baseMelee.canThrowAsProjectile = false;
				baseMelee.onlyThrowAsProjectile = false;
				break;
			case 1:
				baseMelee.canThrowAsProjectile = true;
				baseMelee.onlyThrowAsProjectile = false;
				break;
			case 2:
				baseMelee.canThrowAsProjectile = true;
				baseMelee.onlyThrowAsProjectile = true;
				break;
			default:
				arg.ReplyWith(string.Format("Invalid throwable value {0}, must be 0 (not throwable), 1 (throwable) or 2 (only throwable)", @int));
				return;
			}
			baseMelee.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			arg.ReplyWith(string.Format("Set canThrowAsProjectile to {0} on {1}", @int, baseMelee.ShortPrefabName));
		}

		// Token: 0x06008A3D RID: 35389 RVA: 0x0031791C File Offset: 0x00315B1C
		[ServerVar]
		public static void applyPuzzleResetTime(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, 0f);
			global::PuzzleReset[] array = UnityEngine.Object.FindObjectsByType<global::PuzzleReset>(FindObjectsSortMode.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].DebugApplyPuzzleResetTime(@float);
			}
		}

		// Token: 0x06008A3E RID: 35390 RVA: 0x00317954 File Offset: 0x00315B54
		[ServerVar]
		public static void puzzleResetInfo(ConsoleSystem.Arg arg)
		{
			global::BasePlayer bp = arg.Player();
			foreach (global::PuzzleReset puzzleReset in global::PuzzleReset.AllResets)
			{
				if (puzzleReset.IsPlayerInRange(bp))
				{
					List<string> list = new List<string>();
					puzzleReset.GetDebugInfo(list);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(puzzleReset.transform.GetRecursiveName(""));
					foreach (string value in list)
					{
						stringBuilder.AppendLine(value);
					}
					arg.ReplyWith(stringBuilder.ToString());
					return;
				}
			}
			arg.ReplyWith("Player is not inside any PuzzleResets");
		}

		// Token: 0x06008A3F RID: 35391 RVA: 0x00317A40 File Offset: 0x00315C40
		[ServerVar]
		public static void spawnOvenStressTest(ConsoleSystem.Arg arg)
		{
			Vector3 position = arg.Player().transform.position;
			for (int i = 0; i < 100; i++)
			{
				for (int j = 0; j < 10; j++)
				{
					Vector3 pos = position + new Vector3((float)i * 1f, 0f, (float)j * 1f);
					global::BaseOven baseOven = global::GameManager.server.CreateEntity("Assets/Prefabs/Deployable/Furnace/furnace.prefab", pos, Quaternion.identity, true) as global::BaseOven;
					baseOven.Spawn();
					global::ItemManager.CreateByName("wood", 1000, 0UL).MoveToContainer(baseOven.inventory, 0, true, false, null, true);
					global::ItemManager.CreateByName("metal.ore", 1000, 0UL).MoveToContainer(baseOven.inventory, baseOven.fuelSlots, true, false, null, true);
					baseOven.StartCooking();
				}
			}
		}

		// Token: 0x06008A40 RID: 35392 RVA: 0x00317B1C File Offset: 0x00315D1C
		[ClientVar(ClientAdmin = true)]
		[ServerVar]
		public static void printqueues(ConsoleSystem.Arg arg)
		{
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"Name",
					"Processed",
					"Size",
					"Execution Time"
				});
				foreach (ObjectWorkQueue objectWorkQueue in from x in ObjectWorkQueue.All
				orderby x.Name
				select x)
				{
					string text = (objectWorkQueue.TotalExecutionTime.TotalMilliseconds < 1000.0) ? string.Format("{0}ms", Math.Floor(objectWorkQueue.TotalExecutionTime.TotalMilliseconds)) : string.Format("{0}s", Math.Round(objectWorkQueue.TotalExecutionTime.TotalSeconds, 2));
					textTable.AddRow(new string[]
					{
						objectWorkQueue.Name,
						objectWorkQueue.TotalProcessedCount.ToString(),
						objectWorkQueue.QueueLength.ToString(),
						text
					});
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008A43 RID: 35395 RVA: 0x00317D0C File Offset: 0x00315F0C
		[CompilerGenerated]
		internal static void <FoodSpoilingInventoryHours>g__FindSpoilableItems|51_0(List<global::Item> items, ref Debugging.<>c__DisplayClass51_0 A_1)
		{
			foreach (global::Item item in items)
			{
				global::ItemModFoodSpoiling itemModFoodSpoiling;
				if (item.info.TryGetComponent<global::ItemModFoodSpoiling>(out itemModFoodSpoiling))
				{
					A_1.spoilList.Add(item);
				}
			}
		}

		// Token: 0x06008A44 RID: 35396 RVA: 0x00317D70 File Offset: 0x00315F70
		[CompilerGenerated]
		internal static void <bench_io>g__Connect|59_0(global::IOEntity InputIOEnt, global::IOEntity OutputIOEnt)
		{
			int num = 0;
			int num2 = 0;
			global::WireTool.WireColour wireColour = global::WireTool.WireColour.Gray;
			global::IOEntity.IOSlot ioslot = InputIOEnt.inputs[num];
			global::IOEntity.IOSlot ioslot2 = OutputIOEnt.outputs[num2];
			ioslot.connectedTo.Set(OutputIOEnt);
			ioslot.connectedToSlot = num2;
			ioslot.wireColour = wireColour;
			ioslot.connectedTo.Init();
			ioslot2.connectedTo.Set(InputIOEnt);
			ioslot2.connectedToSlot = num;
			ioslot2.wireColour = wireColour;
			ioslot2.connectedTo.Init();
			ioslot2.linePoints = new Vector3[]
			{
				Vector3.zero,
				OutputIOEnt.transform.InverseTransformPoint(InputIOEnt.transform.TransformPoint(ioslot.handlePosition))
			};
			OutputIOEnt.MarkDirtyForceUpdateOutputs();
			OutputIOEnt.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			InputIOEnt.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			OutputIOEnt.SendChangedToRoot(true);
		}

		// Token: 0x0400850B RID: 34059
		private const string NO_RECOVER_ARG = "--no-recover";

		// Token: 0x0400850C RID: 34060
		[ServerVar]
		[ClientVar]
		public static bool checktriggers = false;

		// Token: 0x0400850D RID: 34061
		[ServerVar]
		public static bool checkparentingtriggers = true;

		// Token: 0x0400850E RID: 34062
		[ClientVar(Saved = false, Help = "Shows some debug info for dismount attempts.")]
		[ServerVar]
		public static bool DebugDismounts = false;

		// Token: 0x0400850F RID: 34063
		[ServerVar(Help = "Shows debug info for what objects are causing clipping checks to fail.")]
		public static bool DebugClippingChecks = false;

		// Token: 0x04008510 RID: 34064
		[ServerVar(Help = "Do not damage any items")]
		public static bool disablecondition = false;

		// Token: 0x04008511 RID: 34065
		[ServerVar]
		public static int tutorial_start_cooldown = 60;

		// Token: 0x04008512 RID: 34066
		[ServerVar]
		public static bool printMissionSpeakInfo = false;

		// Token: 0x04008513 RID: 34067
		[ServerVar]
		public static float puzzleResetTimeMultiplier = 1f;

		// Token: 0x04008514 RID: 34068
		[ServerVar(Help = "Whether to parent players immediately on spawning to a boat if the bag is on a boat")]
		public static bool bag_respawn_parenting = true;

		// Token: 0x04008515 RID: 34069
		[ServerVar]
		public static bool disableLootNavObstaclesInDeepSea = true;

		// Token: 0x04008516 RID: 34070
		[ServerVar]
		[ClientVar]
		public static bool callbacks = false;
	}
}
