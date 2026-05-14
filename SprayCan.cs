using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x020002C1 RID: 705
public class SprayCan : global::HeldEntity
{
	// Token: 0x06002E2B RID: 11819 RVA: 0x001249D8 File Offset: 0x00122BD8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SprayCan.OnRpcMessage", 0))
		{
			if (rpc == 3490735573U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BeginFreehandSpray ");
				}
				using (TimeWarning.New("BeginFreehandSpray", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Read<int>();
						msg.read.Position = position;
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3490735573U, "BeginFreehandSpray", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.BeginFreehandSpray(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BeginFreehandSpray", true);
					}
				}
				return true;
			}
			if (rpc == 151738090U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ChangeItemSkin ");
				}
				using (TimeWarning.New("ChangeItemSkin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(151738090U, "ChangeItemSkin", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(151738090U, "ChangeItemSkin", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ChangeItemSkin(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ChangeItemSkin", true);
					}
				}
				return true;
			}
			if (rpc == 688080035U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ChangeWallpaper ");
				}
				using (TimeWarning.New("ChangeWallpaper", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(688080035U, "ChangeWallpaper", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(688080035U, "ChangeWallpaper", this, player))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(688080035U, "ChangeWallpaper", this, player, 5f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ChangeWallpaper(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in ChangeWallpaper", true);
					}
				}
				return true;
			}
			if (rpc == 396000799U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CreateSpray ");
				}
				using (TimeWarning.New("CreateSpray", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position2 = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Position = position2;
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(396000799U, "CreateSpray", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.CreateSpray(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in CreateSpray", true);
					}
				}
				return true;
			}
			if (rpc == 14517645U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetBlockColourId ");
				}
				using (TimeWarning.New("Server_SetBlockColourId", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(14517645U, "Server_SetBlockColourId", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(14517645U, "Server_SetBlockColourId", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_SetBlockColourId(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in Server_SetBlockColourId", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x0012526C File Offset: 0x0012346C
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(Vector3),
		typeof(int),
		typeof(int)
	})]
	[global::BaseEntity.RPC_Server]
	private void BeginFreehandSpray(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsBusy())
		{
			return;
		}
		if (!this.CanSprayFreehand(msg.player))
		{
			return;
		}
		Vector3 vector = msg.read.Vector3();
		Vector3 atNormal = msg.read.Vector3();
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		if (num < 0 || num >= this.SprayColours.Length || num2 < 0 || num2 >= this.SprayWidths.Length)
		{
			return;
		}
		if (Vector3.Distance(vector, base.GetOwnerPlayer().transform.position) > 3f)
		{
			return;
		}
		global::SprayCanSpray_Freehand sprayCanSpray_Freehand = global::GameManager.server.CreateEntity(this.LinePrefab.resourcePath, vector, Quaternion.identity, true) as global::SprayCanSpray_Freehand;
		sprayCanSpray_Freehand.AddInitialPoint(atNormal);
		sprayCanSpray_Freehand.SetColour(this.SprayColours[num]);
		sprayCanSpray_Freehand.SetWidth(this.SprayWidths[num2]);
		sprayCanSpray_Freehand.EnableChanges(msg.player);
		sprayCanSpray_Freehand.Spawn();
		this.paintingLine = sprayCanSpray_Freehand;
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ChangeSprayColour"), num);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		this.CheckAchievementPosition(vector);
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x0012539C File Offset: 0x0012359C
	public void ClearPaintingLine(bool allowNewSprayImmediately)
	{
		this.paintingLine = null;
		if (!base.UsingInfiniteAmmoCheat)
		{
			this.LoseCondition(this.ConditionLossPerSpray);
		}
		if (allowNewSprayImmediately)
		{
			this.ClearBusy();
			return;
		}
		base.Invoke(new Action(this.ClearBusy), 0.1f);
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x001253DC File Offset: 0x001235DC
	public bool CanSprayFreehand(global::BasePlayer player)
	{
		if (!player.DefaultSkinAccess)
		{
			return player.AllSkinsUnlocked;
		}
		return this.FreeSprayUnlockItem != null && (player.blueprints.steamInventory.HasItem(this.FreeSprayUnlockItem.id) || this.FreeSprayUnlockItem.HasUnlocked(player.userID));
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x00125440 File Offset: 0x00123640
	private bool IsSprayBlockedByTrigger(Vector3 pos)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return true;
		}
		global::TriggerNoSpray triggerNoSpray = ownerPlayer.FindTrigger<global::TriggerNoSpray>();
		return !(triggerNoSpray == null) && !triggerNoSpray.IsPositionValid(pos);
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x0012547C File Offset: 0x0012367C
	private bool ValidateEntityAndSkin(global::BasePlayer player, global::BaseNetworkable targetEnt, int targetSkin)
	{
		if (base.IsBusy())
		{
			return false;
		}
		if (player == null || !player.CanBuild())
		{
			return false;
		}
		if (!player.IsOnGround())
		{
			player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.PlayerInAir, false, Array.Empty<string>());
			return false;
		}
		if (player.AllSkinsLocked)
		{
			return false;
		}
		bool allSkinsUnlocked = player.AllSkinsUnlocked;
		if (targetSkin != 0 && !allSkinsUnlocked && !player.blueprints.CheckSkinOwnership(targetSkin, player.userID))
		{
			this.SprayFailResponse(global::SprayCan.SprayFailReason.SkinNotOwned);
			return false;
		}
		if (targetEnt != null)
		{
			global::BaseEntity baseEntity = targetEnt as global::BaseEntity;
			if (baseEntity != null)
			{
				Vector3 position = baseEntity.WorldSpaceBounds().ClosestPoint(player.eyes.position);
				if (!player.IsVisible(position, 3f))
				{
					this.SprayFailResponse(global::SprayCan.SprayFailReason.LineOfSight);
					return false;
				}
				global::Door door = targetEnt as global::Door;
				if (door != null)
				{
					if (!door.GetPlayerLockPermission(player))
					{
						player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.NeedDoorAccess, false, Array.Empty<string>());
						return false;
					}
					if (door.IsOpen())
					{
						player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.DoorMustBeClosed, false, Array.Empty<string>());
						return false;
					}
					if (door.GetParentEntity() != null && door.GetParentEntity() is global::HotAirBalloonArmor)
					{
						player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.CannotReskinThatDoor, false, Array.Empty<string>());
						return false;
					}
				}
				global::BaseCombatEntity baseCombatEntity = targetEnt as global::BaseCombatEntity;
				if (baseCombatEntity != null && baseCombatEntity.SecondsSinceAttacked < 30f)
				{
					player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.RecentlyDamaged, false, new string[]
					{
						(30f - baseCombatEntity.SecondsSinceAttacked).ToString("N0")
					});
					return false;
				}
				using (List<global::BaseEntity>.Enumerator enumerator = targetEnt.children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current is global::TimedExplosive)
						{
							player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.ExplosivesActive, false, Array.Empty<string>());
							return false;
						}
					}
				}
				if (targetEnt is global::SimpleBuildingBlock || targetEnt is global::Gate)
				{
					using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
					{
						global::Vis.Entities<global::BaseEntity>(baseEntity.WorldSpaceBounds(), pooledList, -2145386240, QueryTriggerInteraction.Collide);
						foreach (global::BaseEntity baseEntity2 in pooledList)
						{
							if (!(baseEntity2 == null) && !baseEntity2.isClient && !(baseEntity2 == baseEntity) && !(baseEntity2 is global::BuildingBlock) && !(baseEntity2 is global::SimpleBuildingBlock) && !(baseEntity2 is global::Door) && !(baseEntity2 is global::BaseOven) && !(baseEntity2 is global::Barricade))
							{
								player.ShowBlockedByEntityToast(baseEntity2, global::SprayCan.BlockedBySomething);
								return false;
							}
						}
					}
				}
			}
		}
		if (targetEnt != null)
		{
			global::BaseLock baseLock = targetEnt as global::BaseLock;
			if (baseLock != null)
			{
				return baseLock.GetPlayerLockPermission(player);
			}
		}
		return true;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x00125764 File Offset: 0x00123964
	private bool ValidateWallpaperReskin(global::BasePlayer player, global::BuildingBlock block, int side, int targetSkin)
	{
		if (player == null || !player.CanBuild())
		{
			return false;
		}
		if (!player.IsOnGround())
		{
			player.ShowToast(global::GameTip.Styles.Error, global::SprayCan.PlayerInAir, false, Array.Empty<string>());
			return false;
		}
		if (player.AllSkinsLocked)
		{
			return false;
		}
		bool allSkinsUnlocked = player.AllSkinsUnlocked;
		if (targetSkin != 0 && !allSkinsUnlocked && !player.blueprints.CheckSkinOwnership(targetSkin, player.userID))
		{
			this.SprayFailResponse(global::SprayCan.SprayFailReason.SkinNotOwned);
			return false;
		}
		return block.HasWallpaper(side) && block.CanSeeWallpaperSocket(player, side);
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x001257F4 File Offset: 0x001239F4
	private void SprayFailResponse(global::SprayCan.SprayFailReason reason)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ReskinResult"), 0, (int)reason);
	}

	// Token: 0x06002E33 RID: 11827 RVA: 0x00125808 File Offset: 0x00123A08
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	private void ChangeItemSkin(global::BaseEntity.RPCMessage msg)
	{
		global::SprayCan.<>c__DisplayClass48_0 CS$<>8__locals1 = new global::SprayCan.<>c__DisplayClass48_0();
		CS$<>8__locals1.<>4__this = this;
		NetworkableId uid = msg.read.EntityID();
		CS$<>8__locals1.targetSkin = msg.read.Int32();
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(uid);
		if (!this.ValidateEntityAndSkin(msg.player, baseNetworkable, CS$<>8__locals1.targetSkin))
		{
			return;
		}
		if (baseNetworkable != null)
		{
			global::BaseEntity baseEntity = baseNetworkable as global::BaseEntity;
			if (baseEntity != null)
			{
				global::ItemDefinition itemDefinition;
				if (!global::SprayCan.GetItemDefinitionForEntity(baseEntity, out itemDefinition, false))
				{
					CS$<>8__locals1.<ChangeItemSkin>g__FailResponse|2(global::SprayCan.SprayFailReason.InvalidItem);
					return;
				}
				global::ItemDefinition itemDefinition2 = null;
				ulong skinID = global::ItemDefinition.FindSkin((itemDefinition.isRedirectOf != null) ? itemDefinition.isRedirectOf.itemid : itemDefinition.itemid, CS$<>8__locals1.targetSkin);
				global::ItemSkinDirectory.Skin skin = ((itemDefinition.isRedirectOf != null) ? itemDefinition.isRedirectOf : itemDefinition).skins.FirstOrDefault((global::ItemSkinDirectory.Skin x) => x.id == CS$<>8__locals1.targetSkin);
				if (Interface.CallHook("OnEntityReskin", baseEntity, skin, msg.player) != null)
				{
					return;
				}
				if (skin.invItem != null)
				{
					global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
					if (itemSkin != null)
					{
						if (itemSkin.Redirect != null)
						{
							itemDefinition2 = itemSkin.Redirect;
							goto IL_188;
						}
						if (itemDefinition && itemDefinition.isRedirectOf != null)
						{
							itemDefinition2 = itemDefinition.isRedirectOf;
							goto IL_188;
						}
						goto IL_188;
					}
				}
				if (itemDefinition.isRedirectOf != null || (itemDefinition && itemDefinition.isRedirectOf != null))
				{
					itemDefinition2 = itemDefinition.isRedirectOf;
				}
				IL_188:
				if (itemDefinition2 == null)
				{
					baseEntity.skinID = skinID;
					baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					Facepunch.Rust.Analytics.Azure.OnEntitySkinChanged(msg.player, baseNetworkable, CS$<>8__locals1.targetSkin);
				}
				else
				{
					global::SprayCan.SprayFailReason sprayFailReason;
					global::BasePlayer target;
					if (!this.CanEntityBeRespawned(baseEntity, out sprayFailReason, out target))
					{
						if (sprayFailReason == global::SprayCan.SprayFailReason.MountedBlocked)
						{
							this.lastSprayError = string.Format(global::SprayCan.PlayerIsMounted.translated, global::NameHelper.GetPlayerNameStreamSafe(msg.player, target));
							msg.player.ShowToast(global::GameTip.Styles.Error, this.lastSprayError, false, Array.Empty<string>());
						}
						CS$<>8__locals1.<ChangeItemSkin>g__FailResponse|2(sprayFailReason);
						return;
					}
					string strPrefab;
					if (!this.GetEntityPrefabPath(itemDefinition2, out strPrefab))
					{
						Debug.LogWarning("Cannot find resource path of redirect entity to spawn! " + itemDefinition2.gameObject.name);
						CS$<>8__locals1.<ChangeItemSkin>g__FailResponse|2(global::SprayCan.SprayFailReason.InvalidItem);
						return;
					}
					if (SimpleUpgrade.IsUpgradeBlocked(baseEntity, itemDefinition2, msg.player))
					{
						if (global::DeployVolume.LastDeployHit != null)
						{
							global::BaseEntity baseEntity2 = global::DeployVolume.LastDeployHit.ToBaseEntity(false);
							if (baseEntity2 != null)
							{
								msg.player.ShowBlockedByEntityToast(baseEntity2, global::Construction.lastPlacementError);
								return;
							}
						}
						else
						{
							msg.player.ShowToast(global::GameTip.Styles.Error, global::Construction.lastPlacementError, false, Array.Empty<string>());
						}
						return;
					}
					global::SprayCan.CodeLockPreserveInfo codeLockPreserveInfo = default(global::SprayCan.CodeLockPreserveInfo);
					global::CodeLock codeLock = baseEntity as global::CodeLock;
					if (codeLock != null)
					{
						codeLockPreserveInfo.code = codeLock.code;
						codeLockPreserveInfo.guestCode = codeLock.guestCode;
						codeLockPreserveInfo.isLocked = codeLock.IsLocked();
						codeLockPreserveInfo.whitelistPlayers = Facepunch.Pool.Get<List<ulong>>();
						codeLockPreserveInfo.guestPlayers = Facepunch.Pool.Get<List<ulong>>();
						codeLockPreserveInfo.whitelistPlayers.AddRange(codeLock.whitelistPlayers);
						codeLockPreserveInfo.guestPlayers.AddRange(codeLock.guestPlayers);
					}
					Vector3 localPosition = baseEntity.transform.localPosition;
					Quaternion localRotation = baseEntity.transform.localRotation;
					global::BaseEntity parentEntity = baseEntity.GetParentEntity();
					float health = baseEntity.Health();
					global::EntityRef[] slots = baseEntity.GetSlots();
					ulong ownerID = baseEntity.OwnerID;
					global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
					float lastAttackedTime = (baseCombatEntity != null) ? baseCombatEntity.lastAttackedTime : 0f;
					global::PlanterBox planterBox = baseEntity as global::PlanterBox;
					int soilSaturation = (planterBox != null) ? planterBox.soilSaturation : 0;
					global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
					bool flag = decayEntity != null && decayEntity.HasFlag(global::BaseEntity.Flags.Reserved2);
					HashSet<ulong> hashSet = null;
					global::BuildingPrivlidge buildingPrivlidge = baseEntity as global::BuildingPrivlidge;
					if (buildingPrivlidge != null)
					{
						hashSet = new HashSet<ulong>(buildingPrivlidge.authorizedPlayers);
					}
					bool flag2 = baseEntity is global::Door || baseEntity is global::BuildingPrivlidge || baseEntity is global::BoxStorage || baseEntity is global::PlanterBox;
					Dictionary<global::SprayCan.ContainerSet, List<global::Item>> dictionary = new Dictionary<global::SprayCan.ContainerSet, List<global::Item>>();
					global::SprayCan.<ChangeItemSkin>g__SaveEntityStorage|48_0(baseEntity, dictionary, 0);
					List<global::SprayCan.ChildPreserveInfo> list = Facepunch.Pool.Get<List<global::SprayCan.ChildPreserveInfo>>();
					if (flag2)
					{
						foreach (global::BaseEntity baseEntity3 in baseEntity.children)
						{
							list.Add(new global::SprayCan.ChildPreserveInfo
							{
								TargetEntity = baseEntity3,
								TargetBone = baseEntity3.parentBone,
								LocalPosition = baseEntity3.transform.localPosition,
								LocalRotation = baseEntity3.transform.localRotation
							});
						}
						using (List<global::SprayCan.ChildPreserveInfo>.Enumerator enumerator2 = list.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								global::SprayCan.ChildPreserveInfo childPreserveInfo = enumerator2.Current;
								childPreserveInfo.TargetEntity.SetParent(null, true, false);
							}
							goto IL_4EE;
						}
					}
					for (int i = 0; i < baseEntity.children.Count; i++)
					{
						global::SprayCan.<ChangeItemSkin>g__SaveEntityStorage|48_0(baseEntity.children[i], dictionary, -1);
					}
					IL_4EE:
					global::SprayCan.IOPreserveInfo[] array = null;
					global::SprayCan.IOPreserveInfo[] array2 = null;
					List<global::SprayCan.OtherEntityPreserveInfo> list2 = new List<global::SprayCan.OtherEntityPreserveInfo>();
					global::IOEntity ioentity = baseEntity as global::IOEntity;
					if (ioentity != null)
					{
						array = new global::SprayCan.IOPreserveInfo[ioentity.outputs.Length];
						for (int j = 0; j < ioentity.outputs.Length; j++)
						{
							global::IOEntity.IOSlot ioslot = ioentity.outputs[j];
							global::IOEntity ioentity2 = ioslot.connectedTo.Get(true);
							if (ioentity2 != null)
							{
								ioslot.Preserve(ref array[j]);
								global::SprayCan.IOPreserveInfo info = default(global::SprayCan.IOPreserveInfo);
								ioentity2.inputs[ioslot.connectedToSlot].Preserve(ref info);
								list2.Add(new global::SprayCan.OtherEntityPreserveInfo
								{
									info = info,
									connectedEntity = ioentity2,
									index = ioslot.connectedToSlot,
									isOutput = false
								});
							}
						}
						array2 = new global::SprayCan.IOPreserveInfo[ioentity.inputs.Length];
						for (int k = 0; k < ioentity.inputs.Length; k++)
						{
							global::IOEntity.IOSlot ioslot2 = ioentity.inputs[k];
							global::IOEntity ioentity3 = ioslot2.connectedTo.Get(true);
							if (ioentity3 != null)
							{
								ioslot2.Preserve(ref array2[k]);
								global::SprayCan.IOPreserveInfo info2 = default(global::SprayCan.IOPreserveInfo);
								ioentity3.outputs[ioslot2.connectedToSlot].Preserve(ref info2);
								list2.Add(new global::SprayCan.OtherEntityPreserveInfo
								{
									info = info2,
									connectedEntity = ioentity3,
									index = ioslot2.connectedToSlot,
									isOutput = true
								});
							}
						}
					}
					baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
					baseEntity = global::GameManager.server.CreateEntity(strPrefab, (parentEntity != null) ? parentEntity.transform.TransformPoint(localPosition) : localPosition, (parentEntity != null) ? (parentEntity.transform.rotation * localRotation) : localRotation, true);
					baseEntity.SetParent(parentEntity, false, false);
					baseEntity.transform.localPosition = localPosition;
					baseEntity.transform.localRotation = localRotation;
					baseEntity.OwnerID = ownerID;
					global::ItemDefinition itemDefinition3;
					if (global::SprayCan.GetItemDefinitionForEntity(baseEntity, out itemDefinition3, false) && itemDefinition3.isRedirectOf != null)
					{
						baseEntity.skinID = 0UL;
					}
					else
					{
						baseEntity.skinID = skinID;
					}
					global::DecayEntity decayEntity2 = baseEntity as global::DecayEntity;
					if (decayEntity2 != null)
					{
						decayEntity2.AttachToBuilding(null);
					}
					global::PlanterBox planterBox2 = baseEntity as global::PlanterBox;
					if (planterBox2 != null)
					{
						planterBox2.soilSaturation = soilSaturation;
					}
					baseEntity.Spawn();
					global::IOEntity ioentity4 = baseEntity as global::IOEntity;
					if (ioentity4 != null)
					{
						if (array != null)
						{
							for (int l = 0; l < ioentity4.outputs.Length; l++)
							{
								ioentity4.outputs[l].Restore(array[l]);
							}
						}
						if (array2 != null)
						{
							for (int m = 0; m < ioentity4.inputs.Length; m++)
							{
								if (array2[m].connectedTo != null)
								{
									ioentity4.inputs[m].Restore(array2[m]);
								}
							}
						}
						using (PooledList<global::IOEntity> pooledList = Facepunch.Pool.Get<PooledList<global::IOEntity>>())
						{
							foreach (global::SprayCan.OtherEntityPreserveInfo otherEntityPreserveInfo in list2)
							{
								global::SprayCan.IOPreserveInfo info3 = otherEntityPreserveInfo.info;
								info3.connectedTo = ioentity4;
								if (otherEntityPreserveInfo.connectedEntity != null)
								{
									if (otherEntityPreserveInfo.isOutput)
									{
										otherEntityPreserveInfo.connectedEntity.outputs[otherEntityPreserveInfo.index].Restore(info3);
										pooledList.Add(otherEntityPreserveInfo.connectedEntity);
									}
									else
									{
										otherEntityPreserveInfo.connectedEntity.inputs[otherEntityPreserveInfo.index].Restore(info3);
										pooledList.Add(otherEntityPreserveInfo.connectedEntity);
									}
								}
							}
							foreach (global::IOEntity ioentity5 in pooledList)
							{
								ioentity5.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
							}
						}
					}
					global::BaseCombatEntity baseCombatEntity2 = baseEntity as global::BaseCombatEntity;
					if (baseCombatEntity2 != null)
					{
						baseCombatEntity2.SetHealth(health);
						baseCombatEntity2.lastAttackedTime = lastAttackedTime;
					}
					global::BuildingPrivlidge buildingPrivlidge2 = baseEntity as global::BuildingPrivlidge;
					if (buildingPrivlidge2 != null && hashSet != null)
					{
						buildingPrivlidge2.authorizedPlayers = hashSet;
					}
					global::CodeLock codeLock2 = baseEntity as global::CodeLock;
					if (codeLock2 != null)
					{
						parentEntity.SetSlot(global::BaseEntity.Slot.Lock, codeLock2);
						codeLock2.SetParent(parentEntity, parentEntity.GetSlotAnchorName(global::BaseEntity.Slot.Lock), false, false);
						codeLock2.code = codeLockPreserveInfo.code;
						codeLock2.guestCode = codeLockPreserveInfo.guestCode;
						codeLock2.SetFlag(global::BaseEntity.Flags.Locked, codeLockPreserveInfo.isLocked, false, true);
						codeLock2.whitelistPlayers.AddRange(codeLockPreserveInfo.whitelistPlayers);
						codeLock2.guestPlayers.AddRange(codeLockPreserveInfo.guestPlayers);
						Facepunch.Pool.FreeUnmanaged<ulong>(ref codeLockPreserveInfo.whitelistPlayers);
						Facepunch.Pool.FreeUnmanaged<ulong>(ref codeLockPreserveInfo.guestPlayers);
					}
					if (dictionary.Count > 0)
					{
						global::SprayCan.<ChangeItemSkin>g__RestoreEntityStorage|48_1(baseEntity, 0, dictionary);
						if (!flag2)
						{
							for (int n = 0; n < baseEntity.children.Count; n++)
							{
								global::SprayCan.<ChangeItemSkin>g__RestoreEntityStorage|48_1(baseEntity.children[n], -1, dictionary);
							}
						}
						foreach (KeyValuePair<global::SprayCan.ContainerSet, List<global::Item>> keyValuePair in dictionary)
						{
							foreach (global::Item item in keyValuePair.Value)
							{
								Debug.Log(string.Format("Deleting {0} as it has no new container", item));
								item.Remove(0f);
							}
						}
						Facepunch.Rust.Analytics.Azure.OnEntitySkinChanged(msg.player, baseNetworkable, CS$<>8__locals1.targetSkin);
					}
					if (flag2)
					{
						foreach (global::SprayCan.ChildPreserveInfo childPreserveInfo2 in list)
						{
							childPreserveInfo2.TargetEntity.SetParent(baseEntity, childPreserveInfo2.TargetBone, true, false);
							childPreserveInfo2.TargetEntity.transform.localPosition = childPreserveInfo2.LocalPosition;
							childPreserveInfo2.TargetEntity.transform.localRotation = childPreserveInfo2.LocalRotation;
							childPreserveInfo2.TargetEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
						}
						baseEntity.SetSlots(slots);
					}
					Facepunch.Pool.FreeUnmanaged<global::SprayCan.ChildPreserveInfo>(ref list);
					global::ISprayCallback sprayCallback = baseEntity as global::ISprayCallback;
					if (sprayCallback != null)
					{
						sprayCallback.OnReskinned(msg.player);
					}
					global::DecayEntity decayEntity3 = baseEntity as global::DecayEntity;
					if (decayEntity3 != null && !flag)
					{
						decayEntity3.StopBeingDemolishable();
					}
				}
				Interface.CallHook("OnEntityReskinned", baseEntity, skin, msg.player);
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ReskinResult"), 1, baseEntity.net.ID);
			}
		}
		if (!base.UsingInfiniteAmmoCheat)
		{
			this.LoseCondition(this.ConditionLossPerReskin);
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ChangeSprayColour"), -1);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), this.SprayCooldown);
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x00126440 File Offset: 0x00124640
	[global::BaseEntity.RPC_Server.MaxDistance(5f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void ChangeWallpaper(global::BaseEntity.RPCMessage msg)
	{
		NetworkableId uid = msg.read.EntityID();
		int num = msg.read.Int32();
		int side = msg.read.Bool() ? 0 : 1;
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(uid);
		global::BuildingBlock buildingBlock = baseNetworkable as global::BuildingBlock;
		if (buildingBlock == null || !buildingBlock.HasWallpaper(side))
		{
			this.SprayFailResponse(global::SprayCan.SprayFailReason.InvalidItem);
			return;
		}
		if (!this.ValidateWallpaperReskin(msg.player, baseNetworkable as global::BuildingBlock, side, num))
		{
			return;
		}
		ulong num2 = global::ItemDefinition.FindSkin(global::WallpaperSettings.GetItemDefForCategory(global::WallpaperPlanner.Settings.GetCategory(buildingBlock, side)).itemid, num);
		buildingBlock.SetWallpaper(num2, side, 0f);
		Facepunch.Rust.Analytics.Azure.OnWallpaperPlaced(msg.player, buildingBlock, num2, side, true);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ReskinResult"), 1, buildingBlock.net.ID);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), this.SprayCooldown);
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x0012653C File Offset: 0x0012473C
	private bool GetEntityPrefabPath(global::ItemDefinition def, out string resourcePath)
	{
		resourcePath = string.Empty;
		global::ItemModDeployable itemModDeployable;
		if (def.TryGetComponent<global::ItemModDeployable>(out itemModDeployable))
		{
			resourcePath = itemModDeployable.entityPrefab.resourcePath;
			return true;
		}
		global::ItemModEntity itemModEntity;
		if (def.TryGetComponent<global::ItemModEntity>(out itemModEntity))
		{
			resourcePath = itemModEntity.entityPrefab.resourcePath;
			return true;
		}
		global::ItemModEntityReference itemModEntityReference;
		if (def.TryGetComponent<global::ItemModEntityReference>(out itemModEntityReference))
		{
			resourcePath = itemModEntityReference.entityPrefab.resourcePath;
			return true;
		}
		return false;
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x0012659C File Offset: 0x0012479C
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(Vector3),
		typeof(Vector3),
		typeof(int)
	})]
	[global::BaseEntity.RPC_Server]
	private void CreateSpray(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsBusy())
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ChangeSprayColour"), -1);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), this.SprayCooldown);
		Vector3 vector = msg.read.Vector3();
		Vector3 vector2 = msg.read.Vector3();
		Vector3 point = msg.read.Vector3();
		int num = msg.read.Int32();
		if (Vector3.Distance(vector, base.transform.position) > 4.5f)
		{
			return;
		}
		Plane plane = new Plane(vector2, vector);
		Quaternion quaternion = Quaternion.LookRotation((plane.ClosestPointOnPlane(point) - vector).normalized, vector2);
		quaternion *= Quaternion.Euler(0f, 0f, 90f);
		bool flag = false;
		if (msg.player.IsDeveloper)
		{
			flag = true;
		}
		if (num != 0 && !flag && !msg.player.blueprints.CheckSkinOwnership(num, msg.player.userID))
		{
			Debug.Log(string.Format("SprayCan.ChangeItemSkin player does not have item :{0}:", num));
			return;
		}
		if (Interface.CallHook("OnSprayCreate", this, vector, quaternion) != null)
		{
			return;
		}
		ulong skinID = global::ItemDefinition.FindSkin(this.SprayDecalItem.itemid, num);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.SprayDecalEntityRef.resourcePath, vector, quaternion, true);
		baseEntity.skinID = skinID;
		baseEntity.OnDeployed(null, base.GetOwnerPlayer(), this.GetItem());
		baseEntity.Spawn();
		this.CheckAchievementPosition(vector);
		if (!base.UsingInfiniteAmmoCheat)
		{
			this.LoseCondition(this.ConditionLossPerSpray);
		}
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x00126750 File Offset: 0x00124950
	private void CheckAchievementPosition(Vector3 pos)
	{
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x00126754 File Offset: 0x00124954
	private void LoseCondition(float amount)
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		ownerItem.LoseCondition(amount);
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x00126774 File Offset: 0x00124974
	public void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x00126794 File Offset: 0x00124994
	public override void OnHeldChanged()
	{
		if (base.IsDisabled())
		{
			this.ClearBusy();
			if (this.paintingLine != null)
			{
				this.paintingLine.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			this.paintingLine = null;
		}
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x001267C8 File Offset: 0x001249C8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	private void Server_SetBlockColourId(global::BaseEntity.RPCMessage msg)
	{
		NetworkableId uid = msg.read.EntityID();
		uint num = msg.read.UInt32();
		global::BasePlayer player = msg.player;
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), 0.1f);
		if (player == null || !player.CanBuild())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		global::BuildingBlock buildingBlock = global::BaseNetworkable.serverEntities.Find(uid) as global::BuildingBlock;
		if (buildingBlock != null)
		{
			if (player.Distance(buildingBlock) > 4f)
			{
				return;
			}
			uint customColour = buildingBlock.customColour;
			buildingBlock.SetCustomColour(num);
			Facepunch.Rust.Analytics.Azure.OnBuildingBlockColorChanged(ownerPlayer, buildingBlock, customColour, num);
		}
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x0012687C File Offset: 0x00124A7C
	private bool CanEntityBeRespawned(global::BaseEntity targetEntity, out global::SprayCan.SprayFailReason reason, out global::BasePlayer culpritPlayer)
	{
		global::BaseMountable baseMountable = targetEntity as global::BaseMountable;
		if (baseMountable != null && baseMountable.AnyMounted())
		{
			reason = global::SprayCan.SprayFailReason.MountedBlocked;
			culpritPlayer = baseMountable.GetMounted();
			return false;
		}
		if (targetEntity.isServer)
		{
			global::BaseVehicle baseVehicle = targetEntity as global::BaseVehicle;
			if (baseVehicle != null && (baseVehicle.HasDriver() || baseVehicle.AnyMounted()))
			{
				reason = global::SprayCan.SprayFailReason.MountedBlocked;
				culpritPlayer = baseVehicle.GetMounted();
				return false;
			}
		}
		reason = global::SprayCan.SprayFailReason.None;
		culpritPlayer = null;
		return true;
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x001268E0 File Offset: 0x00124AE0
	public static bool GetItemDefinitionForEntity(global::BaseEntity be, out global::ItemDefinition def, bool useRedirect = true)
	{
		def = null;
		global::BaseCombatEntity baseCombatEntity = be as global::BaseCombatEntity;
		if (baseCombatEntity != null)
		{
			if (baseCombatEntity.pickup.enabled && baseCombatEntity.pickup.itemTarget != null)
			{
				def = baseCombatEntity.pickup.itemTarget;
			}
			else if (baseCombatEntity.repair.enabled && baseCombatEntity.repair.itemTarget != null)
			{
				def = baseCombatEntity.repair.itemTarget;
			}
		}
		global::CodeLock codeLock = be as global::CodeLock;
		if (codeLock != null)
		{
			def = codeLock.itemType;
		}
		if (useRedirect && def != null && def.isRedirectOf != null)
		{
			def = def.isRedirectOf;
		}
		return def != null;
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x00126B04 File Offset: 0x00124D04
	[CompilerGenerated]
	internal static void <ChangeItemSkin>g__SaveEntityStorage|48_0(global::BaseEntity baseEntity, Dictionary<global::SprayCan.ContainerSet, List<global::Item>> dictionary, int index)
	{
		global::IItemContainerEntity itemContainerEntity = baseEntity as global::IItemContainerEntity;
		if (itemContainerEntity != null)
		{
			global::SprayCan.ContainerSet key = new global::SprayCan.ContainerSet
			{
				ContainerIndex = index,
				PrefabId = ((index == 0) ? 0U : baseEntity.prefabID)
			};
			if (dictionary.ContainsKey(key))
			{
				Debug.Log("Multiple containers with the same prefab id being added during vehicle reskin");
				return;
			}
			dictionary.Add(key, new List<global::Item>());
			foreach (global::Item item in itemContainerEntity.inventory.itemList)
			{
				dictionary[key].Add(item);
			}
			foreach (global::Item item2 in dictionary[key])
			{
				item2.RemoveFromContainer();
			}
		}
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x00126BF8 File Offset: 0x00124DF8
	[CompilerGenerated]
	internal static void <ChangeItemSkin>g__RestoreEntityStorage|48_1(global::BaseEntity baseEntity, int index, Dictionary<global::SprayCan.ContainerSet, List<global::Item>> copy)
	{
		global::IItemContainerEntity itemContainerEntity = baseEntity as global::IItemContainerEntity;
		if (itemContainerEntity != null)
		{
			global::SprayCan.ContainerSet key = new global::SprayCan.ContainerSet
			{
				ContainerIndex = index,
				PrefabId = ((index == 0) ? 0U : baseEntity.prefabID)
			};
			if (copy.ContainsKey(key))
			{
				foreach (global::Item item in copy[key])
				{
					item.MoveToContainer(itemContainerEntity.inventory, -1, true, false, null, true);
				}
				copy.Remove(key);
			}
		}
	}

	// Token: 0x040019DC RID: 6620
	public const float MaxFreeSprayDistanceFromStart = 10f;

	// Token: 0x040019DD RID: 6621
	public const float MaxFreeSprayStartingDistance = 3f;

	// Token: 0x040019DE RID: 6622
	private global::SprayCanSpray_Freehand paintingLine;

	// Token: 0x040019DF RID: 6623
	public const global::BaseEntity.Flags IsFreeSpraying = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040019E0 RID: 6624
	public global::SoundDefinition SpraySound;

	// Token: 0x040019E1 RID: 6625
	public global::GameObjectRef SkinSelectPanel;

	// Token: 0x040019E2 RID: 6626
	public float SprayCooldown = 2f;

	// Token: 0x040019E3 RID: 6627
	public float ConditionLossPerSpray = 10f;

	// Token: 0x040019E4 RID: 6628
	public float ConditionLossPerReskin = 10f;

	// Token: 0x040019E5 RID: 6629
	public global::GameObjectRef LinePrefab;

	// Token: 0x040019E6 RID: 6630
	public Color[] SprayColours = new Color[0];

	// Token: 0x040019E7 RID: 6631
	public float[] SprayWidths = new float[]
	{
		0.1f,
		0.2f,
		0.3f
	};

	// Token: 0x040019E8 RID: 6632
	public ParticleSystem worldSpaceSprayFx;

	// Token: 0x040019E9 RID: 6633
	public global::GameObjectRef ReskinEffect;

	// Token: 0x040019EA RID: 6634
	public global::ItemDefinition SprayDecalItem;

	// Token: 0x040019EB RID: 6635
	public global::GameObjectRef SprayDecalEntityRef;

	// Token: 0x040019EC RID: 6636
	public global::SteamInventoryItem FreeSprayUnlockItem;

	// Token: 0x040019ED RID: 6637
	public ParticleSystem.MinMaxGradient DecalSprayGradient;

	// Token: 0x040019EE RID: 6638
	public global::SoundDefinition SprayLoopDef;

	// Token: 0x040019EF RID: 6639
	public static Translate.Phrase FreeSprayNamePhrase = new Translate.Phrase("freespray_radial", "Free Spray");

	// Token: 0x040019F0 RID: 6640
	public static Translate.Phrase FreeSprayDescPhrase = new Translate.Phrase("freespray_radial_desc", "Spray shapes freely with various colors");

	// Token: 0x040019F1 RID: 6641
	public static Translate.Phrase BuildingSkinColourPhrase = new Translate.Phrase("buildingskin_colour", "Set colour");

	// Token: 0x040019F2 RID: 6642
	public static Translate.Phrase BuildingSkinColourDescPhrase = new Translate.Phrase("buildingskin_colour_desc", "Set the block to the highlighted colour");

	// Token: 0x040019F3 RID: 6643
	public static readonly Translate.Phrase DoorMustBeClosed = new Translate.Phrase("error_doormustbeclosed", "Door must be closed");

	// Token: 0x040019F4 RID: 6644
	public static readonly Translate.Phrase NeedDoorAccess = new Translate.Phrase("error_needdooraccess", "Need door access");

	// Token: 0x040019F5 RID: 6645
	public static readonly Translate.Phrase CannotReskinThatDoor = new Translate.Phrase("error_cannotreskindoor", "Cannot reskin that door");

	// Token: 0x040019F6 RID: 6646
	public static readonly Translate.Phrase RecentlyDamaged = new Translate.Phrase("error_reskin_recentlydamaged", "Cannot reskin an object that was recently damaged");

	// Token: 0x040019F7 RID: 6647
	public static readonly Translate.Phrase ExplosivesActive = new Translate.Phrase("error_explosivesactive", "Cannot reskin an object with explosives attached");

	// Token: 0x040019F8 RID: 6648
	public static readonly Translate.Phrase PlayerInAir = new Translate.Phrase("error_playerinair", "You must be on the ground");

	// Token: 0x040019F9 RID: 6649
	public static readonly Translate.Phrase BlockedByPlayer = new Translate.Phrase("error_blockedbyplayer_reskin", "Blocked by intersecting player");

	// Token: 0x040019FA RID: 6650
	public static readonly Translate.Phrase BlockedBySomething = new Translate.Phrase("error_blockedbysomething", "Blocked by something");

	// Token: 0x040019FB RID: 6651
	public static readonly Translate.Phrase PlayerIsMounted = new Translate.Phrase("error_playerismounted", "Player {0} is mounted");

	// Token: 0x040019FC RID: 6652
	[FormerlySerializedAs("ShippingCOntainerColourLookup")]
	public global::ConstructionSkin_ColourLookup ShippingContainerColourLookup;

	// Token: 0x040019FD RID: 6653
	public const string ENEMY_BASE_STAT = "sprayed_enemy_base";

	// Token: 0x040019FE RID: 6654
	private Translate.Phrase lastSprayError;

	// Token: 0x020002C2 RID: 706
	private enum SprayFailReason
	{
		// Token: 0x04001A00 RID: 6656
		None,
		// Token: 0x04001A01 RID: 6657
		MountedBlocked,
		// Token: 0x04001A02 RID: 6658
		IOConnection,
		// Token: 0x04001A03 RID: 6659
		LineOfSight,
		// Token: 0x04001A04 RID: 6660
		SkinNotOwned,
		// Token: 0x04001A05 RID: 6661
		InvalidItem
	}

	// Token: 0x020002C3 RID: 707
	private struct ContainerSet
	{
		// Token: 0x04001A06 RID: 6662
		public int ContainerIndex;

		// Token: 0x04001A07 RID: 6663
		public uint PrefabId;
	}

	// Token: 0x020002C4 RID: 708
	public struct IOPreserveInfo
	{
		// Token: 0x04001A08 RID: 6664
		public global::IOEntity connectedTo;

		// Token: 0x04001A09 RID: 6665
		public int connectedToSlot;

		// Token: 0x04001A0A RID: 6666
		public Vector3[] linePoints;

		// Token: 0x04001A0B RID: 6667
		public float[] slackLevels;

		// Token: 0x04001A0C RID: 6668
		public global::IOEntity.LineAnchor[] lineAnchors;

		// Token: 0x04001A0D RID: 6669
		public Vector3 worldSpaceLineEndRotation;

		// Token: 0x04001A0E RID: 6670
		public Vector3 originPosition;

		// Token: 0x04001A0F RID: 6671
		public Vector3 originRotation;

		// Token: 0x04001A10 RID: 6672
		public global::WireTool.WireColour wireColour;
	}

	// Token: 0x020002C5 RID: 709
	private struct CodeLockPreserveInfo
	{
		// Token: 0x04001A11 RID: 6673
		public string code;

		// Token: 0x04001A12 RID: 6674
		public string guestCode;

		// Token: 0x04001A13 RID: 6675
		public bool isLocked;

		// Token: 0x04001A14 RID: 6676
		public List<ulong> whitelistPlayers;

		// Token: 0x04001A15 RID: 6677
		public List<ulong> guestPlayers;
	}

	// Token: 0x020002C6 RID: 710
	private struct OtherEntityPreserveInfo
	{
		// Token: 0x04001A16 RID: 6678
		public global::SprayCan.IOPreserveInfo info;

		// Token: 0x04001A17 RID: 6679
		public global::IOEntity connectedEntity;

		// Token: 0x04001A18 RID: 6680
		public int index;

		// Token: 0x04001A19 RID: 6681
		public bool isOutput;
	}

	// Token: 0x020002C7 RID: 711
	public struct ChildPreserveInfo
	{
		// Token: 0x04001A1A RID: 6682
		public global::BaseEntity TargetEntity;

		// Token: 0x04001A1B RID: 6683
		public uint TargetBone;

		// Token: 0x04001A1C RID: 6684
		public Vector3 LocalPosition;

		// Token: 0x04001A1D RID: 6685
		public Quaternion LocalRotation;
	}
}
