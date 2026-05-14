using System;
using System.Collections.Generic;
using System.Text;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017A7 RID: 6055
	[ConsoleSystem.Factory("player")]
	public class Player : ConsoleSystem
	{
		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06008C43 RID: 35907 RVA: 0x00321388 File Offset: 0x0031F588
		// (set) Token: 0x06008C44 RID: 35908 RVA: 0x00321390 File Offset: 0x0031F590
		[ReplicatedVar(Default = "16")]
		public static int tickrate_sv
		{
			get
			{
				return Player.serverTickRate;
			}
			set
			{
				Player.serverTickRate = Mathf.Clamp(value, 16, 128);
				Player.serverTickInterval = 1f / (float)Player.serverTickRate;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06008C45 RID: 35909 RVA: 0x003213B8 File Offset: 0x0031F5B8
		// (set) Token: 0x06008C46 RID: 35910 RVA: 0x003213C4 File Offset: 0x0031F5C4
		[ReplicatedVar(Default = "32")]
		public static int tickrate_cl
		{
			get
			{
				return Player.clientTickRate;
			}
			set
			{
				Player.clientTickRate = Mathf.Clamp(value, 16, 128);
				Player.clientTickInterval = 1f / (float)Player.clientTickRate;
			}
		}

		// Token: 0x06008C47 RID: 35911 RVA: 0x003213F8 File Offset: 0x0031F5F8
		[ClientVar(AllowRunFromServer = true)]
		[ServerUserVar]
		public static void cinematic_play(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				return;
			}
			if (arg.IsServerside)
			{
				global::BasePlayer basePlayer = arg.Player();
				if (basePlayer == null)
				{
					return;
				}
				string strCommand = string.Empty;
				if (basePlayer.IsAdmin || basePlayer.IsDeveloper)
				{
					strCommand = string.Concat(new string[]
					{
						arg.cmd.FullName,
						" ",
						arg.FullString,
						" ",
						basePlayer.UserIDString
					});
				}
				else if (Server.cinematic)
				{
					strCommand = string.Concat(new string[]
					{
						arg.cmd.FullName,
						" ",
						arg.GetString(0, ""),
						" ",
						basePlayer.UserIDString
					});
				}
				if (Server.cinematic)
				{
					global::ConsoleNetwork.BroadcastToAllClients(strCommand, Array.Empty<object>());
					return;
				}
				if (basePlayer.IsAdmin || basePlayer.IsDeveloper)
				{
					global::ConsoleNetwork.SendClientCommand(arg.Connection, strCommand, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06008C48 RID: 35912 RVA: 0x003214FC File Offset: 0x0031F6FC
		[ClientVar(AllowRunFromServer = true)]
		[ServerUserVar]
		public static void cinematic_stop(ConsoleSystem.Arg arg)
		{
			if (arg.IsServerside)
			{
				global::BasePlayer basePlayer = arg.Player();
				if (basePlayer == null)
				{
					return;
				}
				string strCommand = string.Empty;
				if (basePlayer.IsAdmin || basePlayer.IsDeveloper)
				{
					strCommand = string.Concat(new string[]
					{
						arg.cmd.FullName,
						" ",
						arg.FullString,
						" ",
						basePlayer.UserIDString
					});
				}
				else if (Server.cinematic)
				{
					strCommand = arg.cmd.FullName + " " + basePlayer.UserIDString;
				}
				if (Server.cinematic)
				{
					global::ConsoleNetwork.BroadcastToAllClients(strCommand, Array.Empty<object>());
					return;
				}
				if (basePlayer.IsAdmin || basePlayer.IsDeveloper)
				{
					global::ConsoleNetwork.SendClientCommand(arg.Connection, strCommand, Array.Empty<object>());
				}
			}
		}

		// Token: 0x06008C49 RID: 35913 RVA: 0x003215D0 File Offset: 0x0031F7D0
		[ServerUserVar]
		public static void cinematic_gesture(ConsoleSystem.Arg arg)
		{
			if (!Server.cinematic)
			{
				return;
			}
			string @string = arg.GetString(0, "");
			global::BasePlayer basePlayer = arg.GetPlayer(1);
			if (basePlayer == null)
			{
				basePlayer = arg.Player();
			}
			basePlayer.UpdateActiveItem(default(ItemId));
			basePlayer.SignalBroadcast(global::BaseEntity.Signal.Gesture, @string, null);
		}

		// Token: 0x06008C4A RID: 35914 RVA: 0x00321624 File Offset: 0x0031F824
		[ServerUserVar]
		public static void copyrotation(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			global::BasePlayer basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
			if (basePlayer2 == null)
			{
				basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
			}
			if (basePlayer2 != null)
			{
				basePlayer2.CopyRotation(basePlayer);
				Debug.Log("Copied rotation of " + basePlayer2.UserIDString);
			}
		}

		// Token: 0x06008C4B RID: 35915 RVA: 0x00321698 File Offset: 0x0031F898
		[ServerUserVar]
		public static void abandonmission(ConsoleSystem.Arg arg)
		{
			arg.Player().AbandonActiveMission();
		}

		// Token: 0x06008C4C RID: 35916 RVA: 0x003216A8 File Offset: 0x0031F8A8
		[ServerUserVar]
		public static void mount(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			global::BasePlayer basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
			if (basePlayer2 == null)
			{
				basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
			}
			if (!basePlayer2)
			{
				return;
			}
			RaycastHit hit;
			if (Physics.Raycast(basePlayer.eyes.position, basePlayer.eyes.HeadForward(), out hit, 5f, 10496, QueryTriggerInteraction.Ignore))
			{
				global::BaseEntity entity = hit.GetEntity();
				if (entity)
				{
					global::BaseMountable baseMountable = entity.GetComponent<global::BaseMountable>();
					if (!baseMountable)
					{
						global::BaseVehicle baseVehicle = entity.GetComponentInParent<global::BaseVehicle>();
						if (baseVehicle)
						{
							if (!baseVehicle.isServer)
							{
								baseVehicle = (global::BaseNetworkable.serverEntities.Find(baseVehicle.net.ID) as global::BaseVehicle);
							}
							baseVehicle.AttemptMount(basePlayer2, true);
							return;
						}
					}
					if (baseMountable && !baseMountable.isServer)
					{
						baseMountable = (global::BaseNetworkable.serverEntities.Find(baseMountable.net.ID) as global::BaseMountable);
					}
					if (baseMountable)
					{
						baseMountable.AttemptMount(basePlayer2, true);
					}
				}
			}
		}

		// Token: 0x06008C4D RID: 35917 RVA: 0x003217D8 File Offset: 0x0031F9D8
		[ServerVar]
		public static void gotosleep(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			global::BasePlayer basePlayer2 = global::BasePlayer.FindSleeping(@uint.ToString());
			if (!basePlayer2)
			{
				basePlayer2 = global::BasePlayer.FindBotClosestMatch(@uint.ToString());
				if (basePlayer2.IsSleeping())
				{
					basePlayer2 = null;
				}
			}
			if (!basePlayer2)
			{
				return;
			}
			basePlayer2.StartSleeping();
		}

		// Token: 0x06008C4E RID: 35918 RVA: 0x00321848 File Offset: 0x0031FA48
		[ServerVar(Help = "optional param {player}", ClientAdmin = true)]
		public static void ragdoll(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			global::BasePlayer basePlayer2 = arg.GetPlayerOrSleeperOrBot(0) ?? basePlayer;
			if (basePlayer2 == null)
			{
				return;
			}
			basePlayer2.Ragdoll(default(Vector3), true, false, false, null);
		}

		// Token: 0x06008C4F RID: 35919 RVA: 0x003218A0 File Offset: 0x0031FAA0
		[ServerVar(Help = "Ragdolls a player you're looking at", ClientAdmin = true)]
		public static void ragdollother(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			RaycastHit hit;
			if (global::GamePhysics.Trace(basePlayer.eyes.HeadRay(), 0.5f, out hit, 5f, 1218652417, QueryTriggerInteraction.UseGlobal, basePlayer))
			{
				global::BasePlayer basePlayer2 = hit.GetEntity() as global::BasePlayer;
				if (basePlayer2 != null)
				{
					if (basePlayer2.isClient)
					{
						return;
					}
					basePlayer2.Ragdoll(default(Vector3), true, false, false, null);
				}
			}
		}

		// Token: 0x06008C50 RID: 35920 RVA: 0x0032191C File Offset: 0x0031FB1C
		[ServerVar(Help = "ragdolls")]
		public static void ragdollall(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			foreach (global::BasePlayer basePlayer2 in global::BasePlayer.activePlayerList)
			{
				basePlayer2.Ragdoll(default(Vector3), true, false, false, null);
			}
			foreach (global::BasePlayer basePlayer3 in global::BasePlayer.bots)
			{
				basePlayer3.Ragdoll(default(Vector3), true, false, false, null);
			}
		}

		// Token: 0x06008C51 RID: 35921 RVA: 0x003219E4 File Offset: 0x0031FBE4
		[ServerVar(Help = "ragdolls everyone except player")]
		public static void ragdollallbutme(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			foreach (global::BasePlayer basePlayer2 in global::BasePlayer.activePlayerList)
			{
				if (!(basePlayer2 == basePlayer))
				{
					basePlayer2.Ragdoll(default(Vector3), true, false, false, null);
				}
			}
			foreach (global::BasePlayer basePlayer3 in global::BasePlayer.bots)
			{
				basePlayer3.Ragdoll(default(Vector3), true, false, false, null);
			}
		}

		// Token: 0x06008C52 RID: 35922 RVA: 0x00321AB8 File Offset: 0x0031FCB8
		[ServerVar]
		public static void dismount(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			global::BasePlayer basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
			if (basePlayer2 == null)
			{
				basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
			}
			if (!basePlayer2)
			{
				return;
			}
			if (basePlayer2 && basePlayer2.isMounted)
			{
				basePlayer2.GetMounted().DismountPlayer(basePlayer2, false);
			}
		}

		// Token: 0x06008C53 RID: 35923 RVA: 0x00321B2C File Offset: 0x0031FD2C
		[ServerVar]
		public static void swapseat(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			global::BasePlayer basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
			if (basePlayer2 == null)
			{
				basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
			}
			if (!basePlayer2)
			{
				return;
			}
			int @int = arg.GetInt(1, 0);
			if (basePlayer2 && basePlayer2.isMounted && basePlayer2.GetMounted().VehicleParent())
			{
				basePlayer2.GetMounted().VehicleParent().SwapSeats(basePlayer2, @int, false);
			}
		}

		// Token: 0x06008C54 RID: 35924 RVA: 0x00321BC4 File Offset: 0x0031FDC4
		[ServerVar]
		public static void wakeup(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			global::BasePlayer basePlayer2 = global::BasePlayer.FindSleeping(arg.GetUInt(0, 0U).ToString());
			if (!basePlayer2)
			{
				return;
			}
			basePlayer2.EndSleeping();
		}

		// Token: 0x06008C55 RID: 35925 RVA: 0x00321C18 File Offset: 0x0031FE18
		[ServerVar]
		public static void wakeupall(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			foreach (global::BasePlayer item in global::BasePlayer.sleepingPlayerList)
			{
				list.Add(item);
			}
			foreach (global::BasePlayer basePlayer2 in list)
			{
				basePlayer2.EndSleeping();
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}

		// Token: 0x06008C56 RID: 35926 RVA: 0x00321CD4 File Offset: 0x0031FED4
		[ServerVar]
		public static void printstats(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("{0:F1}s alive", basePlayer.lifeStory.secondsAlive));
			stringBuilder.AppendLine(string.Format("{0:F1}s sleeping", basePlayer.lifeStory.secondsSleeping));
			stringBuilder.AppendLine(string.Format("{0:F1}s swimming", basePlayer.lifeStory.secondsSwimming));
			stringBuilder.AppendLine(string.Format("{0:F1}s in base", basePlayer.lifeStory.secondsInBase));
			stringBuilder.AppendLine(string.Format("{0:F1}s in wilderness", basePlayer.lifeStory.secondsWilderness));
			stringBuilder.AppendLine(string.Format("{0:F1}s in monuments", basePlayer.lifeStory.secondsInMonument));
			stringBuilder.AppendLine(string.Format("{0:F1}s flying", basePlayer.lifeStory.secondsFlying));
			stringBuilder.AppendLine(string.Format("{0:F1}s boating", basePlayer.lifeStory.secondsBoating));
			stringBuilder.AppendLine(string.Format("{0:F1}s driving", basePlayer.lifeStory.secondsDriving));
			stringBuilder.AppendLine(string.Format("{0:F1}m run", basePlayer.lifeStory.metersRun));
			stringBuilder.AppendLine(string.Format("{0:F1}m walked", basePlayer.lifeStory.metersWalked));
			stringBuilder.AppendLine(string.Format("{0:F1} damage taken", basePlayer.lifeStory.totalDamageTaken));
			stringBuilder.AppendLine(string.Format("{0:F1} damage healed", basePlayer.lifeStory.totalHealing));
			stringBuilder.AppendLine("===");
			stringBuilder.AppendLine(string.Format("{0} other players killed", basePlayer.lifeStory.killedPlayers));
			stringBuilder.AppendLine(string.Format("{0} scientists killed", basePlayer.lifeStory.killedScientists));
			stringBuilder.AppendLine(string.Format("{0} animals killed", basePlayer.lifeStory.killedAnimals));
			stringBuilder.AppendLine("===");
			stringBuilder.AppendLine("Weapon stats:");
			if (basePlayer.lifeStory.weaponStats != null)
			{
				foreach (PlayerLifeStory.WeaponStats weaponStats in basePlayer.lifeStory.weaponStats)
				{
					float num = weaponStats.shotsHit / weaponStats.shotsFired;
					num *= 100f;
					stringBuilder.AppendLine(string.Format("{0} - shots fired: {1} shots hit: {2} accuracy: {3:F1}%", new object[]
					{
						weaponStats.weaponName,
						weaponStats.shotsFired,
						weaponStats.shotsHit,
						num
					}));
				}
			}
			stringBuilder.AppendLine("===");
			stringBuilder.AppendLine("Misc stats:");
			if (basePlayer.lifeStory.genericStats != null)
			{
				foreach (PlayerLifeStory.GenericStat genericStat in basePlayer.lifeStory.genericStats)
				{
					stringBuilder.AppendLine(string.Format("{0} = {1}", genericStat.key, genericStat.value));
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008C57 RID: 35927 RVA: 0x0032207C File Offset: 0x0032027C
		[ServerVar]
		public static void printpresence(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			bool flag = (basePlayer.currentTimeCategory & 1) != 0;
			bool flag2 = (basePlayer.currentTimeCategory & 4) != 0;
			bool flag3 = (basePlayer.currentTimeCategory & 2) != 0;
			bool flag4 = (basePlayer.currentTimeCategory & 32) != 0;
			bool flag5 = (basePlayer.currentTimeCategory & 16) != 0;
			bool flag6 = (basePlayer.currentTimeCategory & 8) != 0;
			arg.ReplyWith(string.Format("Wilderness:{0} Base:{1} Monument:{2} Swimming: {3} Boating: {4} Flying: {5}", new object[]
			{
				flag,
				flag2,
				flag3,
				flag4,
				flag5,
				flag6
			}));
		}

		// Token: 0x06008C58 RID: 35928 RVA: 0x00322128 File Offset: 0x00320328
		[ServerVar(Help = "Resets the PlayerState of the given player")]
		public static void resetstate(ConsoleSystem.Arg args)
		{
			global::BasePlayer playerOrSleeper = args.GetPlayerOrSleeper(0);
			if (playerOrSleeper == null)
			{
				args.ReplyWith("Player not found");
				return;
			}
			playerOrSleeper.ResetPlayerState();
			args.ReplyWith("Player state reset");
		}

		// Token: 0x06008C59 RID: 35929 RVA: 0x00322164 File Offset: 0x00320364
		[ServerVar(Help = "<fresh/salt/rads> - Fills up liquid container items in your hotbar as well as any liquid containers you are looking at")]
		public static void fillwater(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be called from a player!");
				return;
			}
			string @string = arg.GetString(0, "");
			global::ItemDefinition itemDefinition;
			if (!(@string == "salt"))
			{
				if (!(@string == "rads"))
				{
					itemDefinition = global::WaterTypes.WaterItemDef;
				}
				else
				{
					itemDefinition = global::WaterTypes.RadioactiveWaterItemDef;
				}
			}
			else
			{
				itemDefinition = global::WaterTypes.SaltWaterItemDef;
			}
			global::ItemDefinition itemDefinition2 = itemDefinition;
			int num = 0;
			for (int i = 0; i < global::PlayerBelt.MaxBeltSlots; i++)
			{
				global::Item itemInSlot = basePlayer.Belt.GetItemInSlot(i);
				if (itemInSlot != null)
				{
					global::BaseLiquidVessel baseLiquidVessel = itemInSlot.GetHeldEntity() as global::BaseLiquidVessel;
					if (baseLiquidVessel != null && (baseLiquidVessel.hasLid || !basePlayer.GetHeldEntity() != baseLiquidVessel))
					{
						int amount = 999;
						global::ItemModContainer itemModContainer;
						if (itemInSlot.info.TryGetComponent<global::ItemModContainer>(out itemModContainer))
						{
							amount = itemModContainer.maxStackSize;
						}
						itemInSlot.contents.Clear();
						baseLiquidVessel.AddLiquid(itemDefinition2, amount);
						num++;
					}
				}
			}
			string text = string.Format("Filled {0} items in the hotbar", num);
			global::LiquidContainer liquidContainer = global::GamePhysics.TraceRealmEntity(global::GamePhysics.Realm.Server, basePlayer.eyes.HeadRay(), 0f, 3f, 1218652417, QueryTriggerInteraction.UseGlobal, null) as global::LiquidContainer;
			if (liquidContainer != null)
			{
				liquidContainer.inventory.Clear();
				global::Item item = global::ItemManager.Create(itemDefinition2, liquidContainer.inventory.maxStackSize, 0UL, true);
				if (liquidContainer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
				{
					text = text + "\nFilled up the " + liquidContainer.ShortPrefabName;
				}
				else
				{
					item.Remove(0f);
					text = text + "\nThe " + liquidContainer.ShortPrefabName + " does not accept this water type";
				}
			}
			arg.ReplyWith(text);
		}

		// Token: 0x06008C5A RID: 35930 RVA: 0x00322324 File Offset: 0x00320524
		[ServerVar(ServerAdmin = true)]
		public static void reloadweapons(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			for (int i = 0; i < global::PlayerBelt.MaxBeltSlots; i++)
			{
				global::Item itemInSlot = basePlayer.Belt.GetItemInSlot(i);
				if (itemInSlot != null)
				{
					global::BaseProjectile baseProjectile = itemInSlot.GetHeldEntity() as global::BaseProjectile;
					if (baseProjectile != null)
					{
						if (baseProjectile.primaryMagazine != null)
						{
							baseProjectile.SetAmmoCount(baseProjectile.primaryMagazine.capacity);
							baseProjectile.SendNetworkUpdateImmediate();
						}
					}
					else
					{
						global::FlameThrower flameThrower = itemInSlot.GetHeldEntity() as global::FlameThrower;
						if (flameThrower != null)
						{
							flameThrower.ammo = flameThrower.maxAmmo;
							flameThrower.SendNetworkUpdateImmediate();
						}
						else
						{
							global::LiquidWeapon liquidWeapon = itemInSlot.GetHeldEntity() as global::LiquidWeapon;
							if (liquidWeapon != null)
							{
								liquidWeapon.AddLiquid(global::WaterTypes.WaterItemDef, 999);
							}
						}
					}
				}
			}
		}

		// Token: 0x06008C5B RID: 35931 RVA: 0x003223D8 File Offset: 0x003205D8
		[ServerVar(ServerAdmin = true)]
		public static void unloadweapons(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			for (int i = 0; i < global::PlayerBelt.MaxBeltSlots; i++)
			{
				global::Item itemInSlot = basePlayer.Belt.GetItemInSlot(i);
				if (itemInSlot != null)
				{
					global::BaseProjectile baseProjectile = itemInSlot.GetHeldEntity() as global::BaseProjectile;
					if (baseProjectile != null)
					{
						if (baseProjectile.primaryMagazine != null)
						{
							baseProjectile.SetAmmoCount(0);
							baseProjectile.SendNetworkUpdateImmediate();
						}
					}
					else
					{
						global::FlameThrower flameThrower = itemInSlot.GetHeldEntity() as global::FlameThrower;
						if (flameThrower != null)
						{
							flameThrower.ammo = 0;
							flameThrower.SendNetworkUpdateImmediate();
						}
						else
						{
							global::LiquidWeapon liquidWeapon = itemInSlot.GetHeldEntity() as global::LiquidWeapon;
							if (liquidWeapon != null)
							{
								liquidWeapon.LoseWater(999);
							}
						}
					}
				}
			}
		}

		// Token: 0x06008C5C RID: 35932 RVA: 0x00322474 File Offset: 0x00320674
		[ServerVar]
		public static void createskull(ConsoleSystem.Arg arg)
		{
			string text = arg.GetString(0, "");
			global::BasePlayer basePlayer = arg.Player();
			if (string.IsNullOrEmpty(text))
			{
				text = RandomUsernames.Get(UnityEngine.Random.Range(0, 1000));
			}
			global::Item item = global::ItemManager.Create(global::ItemManager.FindItemDefinition("skull.human"), 1, 0UL, true);
			item.name = global::HumanBodyResourceDispenser.CreateSkullName(text);
			item.streamerName = item.name;
			basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None);
		}

		// Token: 0x06008C5D RID: 35933 RVA: 0x003224E8 File Offset: 0x003206E8
		[ServerVar]
		public static string createTrophy(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			Entity.EntitySpawnRequest spawnEntityFromName = Entity.GetSpawnEntityFromName(arg.GetString(0, ""));
			if (!spawnEntityFromName.Valid)
			{
				return spawnEntityFromName.Error;
			}
			global::BaseCombatEntity baseCombatEntity;
			if (global::GameManager.server.FindPrefab(spawnEntityFromName.PrefabName).TryGetComponent<global::BaseCombatEntity>(out baseCombatEntity))
			{
				global::Item item = global::ItemManager.CreateByName("head.bag", 1, 0UL);
				global::HeadEntity associatedEntity = global::ItemModAssociatedEntity<global::HeadEntity>.GetAssociatedEntity(item, true);
				if (associatedEntity != null)
				{
					associatedEntity.SetupSourceId(baseCombatEntity.prefabID);
				}
				if (basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
				{
					basePlayer.Command("note.inv", new object[]
					{
						item.info.itemid,
						1
					});
				}
				else
				{
					item.DropAndTossUpwards(basePlayer.eyes.position, 2f);
				}
			}
			return "Created head";
		}

		// Token: 0x06008C5E RID: 35934 RVA: 0x003225C4 File Offset: 0x003207C4
		[ServerVar]
		public static void trigger_wildlife_trap(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || !basePlayer.IsAdmin)
			{
				return;
			}
			RaycastHit hit;
			if (global::GamePhysics.Trace(basePlayer.eyes.HeadRay(), 0.5f, out hit, 5f, 1218652417, QueryTriggerInteraction.UseGlobal, basePlayer))
			{
				global::WildlifeTrap wildlifeTrap = hit.GetEntity() as global::WildlifeTrap;
				if (wildlifeTrap != null)
				{
					if (wildlifeTrap.isClient)
					{
						wildlifeTrap = (global::BaseNetworkable.serverEntities.Find(wildlifeTrap.net.ID) as global::WildlifeTrap);
					}
					if (!wildlifeTrap.IsTrapActive())
					{
						arg.ReplyWith("Trap is not loaded or active");
						return;
					}
					wildlifeTrap.TrapThink();
					arg.ReplyWith("Trap think triggered");
					return;
				}
			}
			arg.ReplyWith("Not looking at a trap");
		}

		// Token: 0x06008C5F RID: 35935 RVA: 0x00322674 File Offset: 0x00320874
		[ServerVar]
		public static void gesture_radius(ConsoleSystem.Arg arg)
		{
			Player.gesture_radius(arg, true);
		}

		// Token: 0x06008C60 RID: 35936 RVA: 0x00322680 File Offset: 0x00320880
		[ServerVar]
		public static void gesture_radius_notme(ConsoleSystem.Arg arg)
		{
			Player.gesture_radius(arg, false);
		}

		// Token: 0x06008C61 RID: 35937 RVA: 0x0032268C File Offset: 0x0032088C
		public static void gesture_radius(ConsoleSystem.Arg arg, bool includeMe)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || !basePlayer.IsAdmin)
			{
				return;
			}
			float @float = arg.GetFloat(0, 0f);
			List<string> list = Pool.Get<List<string>>();
			for (int i = 0; i < 5; i++)
			{
				if (!string.IsNullOrEmpty(arg.GetString(i + 1, "")))
				{
					list.Add(arg.GetString(i + 1, ""));
				}
			}
			if (list.Count == 0)
			{
				arg.ReplyWith("No gestures provided. eg. player.gesture_radius 10f cabbagepatch raiseroof");
				return;
			}
			List<global::BasePlayer> list2 = Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(basePlayer.transform.position, @float, list2, 131072, QueryTriggerInteraction.Collide);
			foreach (global::BasePlayer basePlayer2 in list2)
			{
				if (includeMe || (!(basePlayer2 == basePlayer) && !basePlayer2.isClient))
				{
					global::GestureConfig toPlay = global::GestureCollection.Instance.StringToGesture(list[UnityEngine.Random.Range(0, list.Count)]);
					basePlayer2.Server_StartGesture(toPlay, global::BasePlayer.GestureStartSource.Player, true);
				}
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list2);
		}

		// Token: 0x06008C62 RID: 35938 RVA: 0x003227B4 File Offset: 0x003209B4
		[ServerVar]
		public static void stopgesture_radius(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null || !basePlayer.IsAdmin)
			{
				return;
			}
			float @float = arg.GetFloat(0, 0f);
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(basePlayer.transform.position, @float, list, 131072, QueryTriggerInteraction.Collide);
			foreach (global::BasePlayer basePlayer2 in list)
			{
				basePlayer2.Server_CancelGesture();
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}

		// Token: 0x06008C63 RID: 35939 RVA: 0x0032284C File Offset: 0x00320A4C
		[ServerVar]
		public static void markhostile(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null)
			{
				basePlayer.MarkHostileFor(60f);
			}
		}

		// Token: 0x04008669 RID: 34409
		public const string serverTickRateDefaultString = "16";

		// Token: 0x0400866A RID: 34410
		public static int serverTickRate = 16;

		// Token: 0x0400866B RID: 34411
		public const int serverTickRateDefault = 16;

		// Token: 0x0400866C RID: 34412
		public const int serverTickRateMin = 16;

		// Token: 0x0400866D RID: 34413
		public const int serverTickRateMax = 128;

		// Token: 0x0400866E RID: 34414
		public static float serverTickInterval = 0.0625f;

		// Token: 0x0400866F RID: 34415
		public const string clientTickRateDefaultString = "32";

		// Token: 0x04008670 RID: 34416
		public const int clientTickRateDefault = 32;

		// Token: 0x04008671 RID: 34417
		public const int clientTickRateMin = 16;

		// Token: 0x04008672 RID: 34418
		public const int clientTickRateMax = 128;

		// Token: 0x04008673 RID: 34419
		public static global::EncryptedValue<int> clientTickRate = 32;

		// Token: 0x04008674 RID: 34420
		public static global::EncryptedValue<float> clientTickInterval = 0.03125f;

		// Token: 0x04008675 RID: 34421
		[ClientVar(ClientInfo = true)]
		public static bool InfiniteAmmo = false;

		// Token: 0x04008676 RID: 34422
		[ServerVar]
		public static bool keepteaondeath = false;

		// Token: 0x04008677 RID: 34423
		[ServerVar]
		public static bool dropbackpackondeath = true;

		// Token: 0x04008678 RID: 34424
		[ServerVar]
		public static bool dropbackpackondowned = true;

		// Token: 0x04008679 RID: 34425
		[ServerVar(Saved = true, ShowInAdminUI = true, Help = "Whether the crawling state expires")]
		public static bool woundforever = false;
	}
}
