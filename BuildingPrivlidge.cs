using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200016D RID: 365
public class BuildingPrivlidge : global::StorageContainer
{
	// Token: 0x06001C01 RID: 7169 RVA: 0x000A971C File Offset: 0x000A791C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BuildingPrivlidge.OnRpcMessage", 0))
		{
			if (rpc == 82205621U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AddAuthorize ");
				}
				using (TimeWarning.New("AddAuthorize", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(82205621U, "AddAuthorize", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.AddAuthorize(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AddAuthorize", true);
					}
				}
				return true;
			}
			if (rpc == 253307592U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClearList ");
				}
				using (TimeWarning.New("ClearList", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(253307592U, "ClearList", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ClearList(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ClearList", true);
					}
				}
				return true;
			}
			if (rpc == 3617985969U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RemoveSelfAuthorize ");
				}
				using (TimeWarning.New("RemoveSelfAuthorize", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3617985969U, "RemoveSelfAuthorize", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RemoveSelfAuthorize(rpc4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RemoveSelfAuthorize", true);
					}
				}
				return true;
			}
			if (rpc == 2051750736U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Rotate ");
				}
				using (TimeWarning.New("RPC_Rotate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2051750736U, "RPC_Rotate", this, player, 3f))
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
							this.RPC_Rotate(msg2);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_Rotate", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C02 RID: 7170 RVA: 0x000A9D08 File Offset: 0x000A7F08
	public override void OnDeployableCorpseSpawned(global::BaseEntity corpse)
	{
		base.OnDeployableCorpseSpawned(corpse);
		global::BuildingPrivlidge componentInChildren = corpse.GetComponentInChildren<global::BuildingPrivlidge>();
		if (componentInChildren == null)
		{
			Debug.LogError("Not able to transfer auth of TC to corpse: BuildingPrivlidge component not found in child");
			return;
		}
		componentInChildren.SetAuthListFrom(this);
		componentInChildren.AttachToBuilding(this.buildingID);
	}

	// Token: 0x06001C03 RID: 7171 RVA: 0x000A9D4C File Offset: 0x000A7F4C
	public override bool ShouldDropDeployableCorpse(global::HitInfo info)
	{
		global::BuildingManager.Building building = base.GetBuilding();
		return building != null && building.buildingBlocks != null && building.buildingBlocks.Count != 0 && base.ShouldDropDeployableCorpse(info);
	}

	// Token: 0x06001C04 RID: 7172 RVA: 0x000A9D84 File Offset: 0x000A7F84
	public override void ResetState()
	{
		base.ResetState();
		this.authorizedPlayers.Clear();
	}

	// Token: 0x06001C05 RID: 7173 RVA: 0x000A9D98 File Offset: 0x000A7F98
	public bool CanBuild(global::BasePlayer player)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved6) && this.IsAuthed(player);
	}

	// Token: 0x06001C06 RID: 7174 RVA: 0x000A9DB0 File Offset: 0x000A7FB0
	public bool IsAuthed(global::BasePlayer player)
	{
		return this.IsAuthed(player.userID);
	}

	// Token: 0x06001C07 RID: 7175 RVA: 0x000A9DC4 File Offset: 0x000A7FC4
	public bool IsAuthed(ulong userId)
	{
		return this.authorizedPlayers.Contains(userId);
	}

	// Token: 0x06001C08 RID: 7176 RVA: 0x000A9DD4 File Offset: 0x000A7FD4
	public bool AnyAuthed()
	{
		return this.authorizedPlayers.Count > 0;
	}

	// Token: 0x06001C09 RID: 7177 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
	public void SetAuthListFrom(global::BuildingPrivlidge source)
	{
		this.authorizedPlayers = new HashSet<ulong>();
		foreach (ulong item in source.authorizedPlayers)
		{
			this.authorizedPlayers.Add(item);
		}
	}

	// Token: 0x06001C0A RID: 7178 RVA: 0x000A9E48 File Offset: 0x000A8048
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		bool result;
		using (TimeWarning.New("BuildPrivItemFilter", 0))
		{
			if (global::BuildingPrivlidge.allowedConstructionFast == null)
			{
				global::BuildingPrivlidge.allowedConstructionFast = new ListHashSet<global::ItemDefinition>();
				global::BuildingPrivlidge.allowedConstructionFast.AddRange(this.allowedConstructionItems);
			}
			bool flag = global::BuildingPrivlidge.allowedConstructionFast.Contains(item.info);
			if (!flag && targetSlot == -1)
			{
				int num = 0;
				foreach (global::Item item2 in base.inventory.itemList)
				{
					if (!this.allowedConstructionItems.Contains(item2.info) && (item2.info != item.info || item2.amount == item2.MaxStackable()))
					{
						num++;
					}
				}
				if (num >= 24)
				{
					return false;
				}
			}
			if (targetSlot >= 24 && targetSlot <= 28)
			{
				result = flag;
			}
			else
			{
				result = base.ItemFilter(item, targetSlot);
			}
		}
		return result;
	}

	// Token: 0x06001C0B RID: 7179 RVA: 0x000A9F60 File Offset: 0x000A8160
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.buildingPrivilege = Facepunch.Pool.Get<BuildingPrivilege>();
		if (!info.forDisk)
		{
			float num = this.CalculateUpkeepPeriodMinutes();
			float protectedMinutes = this.GetProtectedMinutes(false);
			if ((double)ConVar.Decay.scale > 0.01)
			{
				info.msg.buildingPrivilege.upkeepPeriodMinutes = num / ConVar.Decay.scale;
				info.msg.buildingPrivilege.protectedMinutes = protectedMinutes / ConVar.Decay.scale;
			}
			else
			{
				info.msg.buildingPrivilege.upkeepPeriodMinutes = num;
				info.msg.buildingPrivilege.protectedMinutes = protectedMinutes;
			}
			info.msg.buildingPrivilege.costFraction = this.CalculateUpkeepCostFraction(false);
			info.msg.buildingPrivilege.doorCostFraction = this.CalculateUpkeepCostFraction(true);
			info.msg.buildingPrivilege.clientAuthed = this.IsAuthed(info.forConnection.userid);
			info.msg.buildingPrivilege.clientAnyAuthed = this.AnyAuthed();
		}
		if (info.forDisk || info.msg.buildingPrivilege.clientAuthed)
		{
			info.msg.buildingPrivilege.users = Facepunch.Pool.Get<List<PlayerNameID>>();
			foreach (ulong userid in this.authorizedPlayers)
			{
				PlayerNameID playerNameID = Facepunch.Pool.Get<PlayerNameID>();
				playerNameID.userid = userid;
				info.msg.buildingPrivilege.users.Add(playerNameID);
			}
		}
	}

	// Token: 0x06001C0C RID: 7180 RVA: 0x000AA0FC File Offset: 0x000A82FC
	public override bool CanUseNetworkCache(Connection connection)
	{
		return false;
	}

	// Token: 0x06001C0D RID: 7181 RVA: 0x000AA100 File Offset: 0x000A8300
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.authorizedPlayers.Clear();
		if (info.msg.buildingPrivilege != null)
		{
			if (info.msg.buildingPrivilege.users != null)
			{
				foreach (PlayerNameID playerNameID in info.msg.buildingPrivilege.users)
				{
					this.authorizedPlayers.Add(playerNameID.userid);
				}
			}
			if (!info.fromDisk)
			{
				this.cachedProtectedMinutes = info.msg.buildingPrivilege.protectedMinutes;
			}
		}
	}

	// Token: 0x06001C0E RID: 7182 RVA: 0x000AA1B8 File Offset: 0x000A83B8
	public void BuildingDirty()
	{
		if (base.isServer)
		{
			this.AddDelayedUpdate();
		}
	}

	// Token: 0x06001C0F RID: 7183 RVA: 0x000AA1C8 File Offset: 0x000A83C8
	public bool AtMaxAuthCapacity()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x06001C10 RID: 7184 RVA: 0x000AA1D8 File Offset: 0x000A83D8
	public void UpdateMaxAuthCapacity()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode && activeGameMode.limitTeamAuths)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, this.authorizedPlayers.Count >= activeGameMode.GetMaxRelationshipTeamSize(), false, true);
		}
	}

	// Token: 0x06001C11 RID: 7185 RVA: 0x000AA220 File Offset: 0x000A8420
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		this.AddDelayedUpdate();
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x000AA230 File Offset: 0x000A8430
	public override void OnItemAddedOrRemoved(global::Item item, bool bAdded)
	{
		base.OnItemAddedOrRemoved(item, bAdded);
		this.AddDelayedUpdate();
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x000AA240 File Offset: 0x000A8440
	public void AddDelayedUpdate()
	{
		if (base.IsInvoking(new Action(this.DelayedUpdate)))
		{
			base.CancelInvoke(new Action(this.DelayedUpdate));
		}
		base.Invoke(new Action(this.DelayedUpdate), 1f);
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x000AA280 File Offset: 0x000A8480
	public void DelayedUpdate()
	{
		this.MarkProtectedMinutesDirty(0f);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x000AA294 File Offset: 0x000A8494
	public bool CanAdministrate(global::BasePlayer player)
	{
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		return baseLock == null || baseLock.OnTryToOpen(player);
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x000AA2C0 File Offset: 0x000A84C0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void AddAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanAdministrate(rpc.player))
		{
			return;
		}
		ulong num = rpc.read.UInt64();
		if (Interface.CallHook("IOnCupboardAuthorize", num, rpc.player, this) != null)
		{
			return;
		}
		this.AddPlayer(rpc.player, num);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x000AA328 File Offset: 0x000A8528
	public void AddPlayer(global::BasePlayer granter, ulong targetPlayerId)
	{
		if (this.AtMaxAuthCapacity())
		{
			return;
		}
		this.authorizedPlayers.Add(targetPlayerId);
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, granter, this.authorizedPlayers, "added", targetPlayerId);
		this.UpdateMaxAuthCapacity();
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x000AA35C File Offset: 0x000A855C
	public void RemovePlayer(global::BasePlayer fromPly, ulong targetPlayerId)
	{
		if (!this.authorizedPlayers.Remove(targetPlayerId))
		{
			return;
		}
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, fromPly, this.authorizedPlayers, "removed", targetPlayerId);
		this.UpdateMaxAuthCapacity();
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x000AA388 File Offset: 0x000A8588
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RemoveSelfAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanAdministrate(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnCupboardDeauthorize", this, rpc.player) != null)
		{
			return;
		}
		this.RemovePlayer(rpc.player, rpc.player.userID);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001C1A RID: 7194 RVA: 0x000AA3EC File Offset: 0x000A85EC
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void ClearList(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanAdministrate(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnCupboardClearList", this, rpc.player) != null)
		{
			return;
		}
		this.authorizedPlayers.Clear();
		this.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x000AA444 File Offset: 0x000A8644
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Rotate(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player.CanBuild() && player.GetHeldEntity() && player.GetHeldEntity().GetComponent<global::Hammer>() != null && (base.GetSlot(global::BaseEntity.Slot.Lock) == null || !base.GetSlot(global::BaseEntity.Slot.Lock).IsLocked()) && !base.HasAttachedStorageAdaptor() && !base.HasAttachedStorageMonitor())
		{
			base.transform.rotation = Quaternion.LookRotation(-base.transform.forward, base.transform.up);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			global::Deployable component = base.GetComponent<global::Deployable>();
			if (component != null && component.placeEffect.isValid)
			{
				global::Effect.server.Run(component.placeEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		global::BaseEntity slot = base.GetSlot(global::BaseEntity.Slot.Lock);
		if (slot != null)
		{
			slot.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x000AA548 File Offset: 0x000A8748
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		if (item != null && item.info != null && this.allowedConstructionItems.Contains(item.info))
		{
			if (player != null && player.IsInTutorial)
			{
				return 0;
			}
			for (int i = 24; i <= 27; i++)
			{
				if (base.inventory.GetSlot(i) == null)
				{
					return i;
				}
			}
		}
		return base.GetIdealSlot(player, container, item);
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x000AA5B4 File Offset: 0x000A87B4
	private void UnlinkDoorControllers()
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building == null)
		{
			return;
		}
		foreach (global::DecayEntity decayEntity in building.decayEntities)
		{
			global::Door door = decayEntity as global::Door;
			if (door != null)
			{
				foreach (global::BaseEntity baseEntity in door.children)
				{
					global::CustomDoorManipulator customDoorManipulator = baseEntity as global::CustomDoorManipulator;
					if (customDoorManipulator != null)
					{
						customDoorManipulator.SetTargetDoor(null);
					}
				}
			}
		}
	}

	// Token: 0x06001C1E RID: 7198 RVA: 0x000AA660 File Offset: 0x000A8860
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return slot == global::BaseEntity.Slot.Lock || base.HasSlot(slot);
	}

	// Token: 0x06001C1F RID: 7199 RVA: 0x000AA670 File Offset: 0x000A8870
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06001C20 RID: 7200 RVA: 0x000AA674 File Offset: 0x000A8874
	public float CalculateUpkeepPeriodMinutes()
	{
		if (base.isServer)
		{
			return ConVar.Decay.upkeep_period_minutes;
		}
		return 0f;
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x000AA68C File Offset: 0x000A888C
	public float CalculateUpkeepCostFraction(bool doors)
	{
		if (!base.isServer)
		{
			return 0f;
		}
		if (!doors)
		{
			return this.CalculateBuildingTaxRate();
		}
		return this.CalculateDoorTaxRate();
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x000AA6AC File Offset: 0x000A88AC
	public void CalculateUpkeepCostAmounts(List<global::ItemAmount> itemAmounts)
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building == null)
		{
			return;
		}
		if (!building.HasDecayEntities())
		{
			return;
		}
		float num = this.CalculateUpkeepCostFraction(false);
		float num2 = this.CalculateUpkeepCostFraction(true);
		foreach (global::DecayEntity decayEntity in building.decayEntities)
		{
			float multiplier = (decayEntity is global::Door) ? num2 : num;
			decayEntity.CalculateUpkeepCostAmounts(itemAmounts, multiplier);
		}
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x000AA734 File Offset: 0x000A8934
	public float GetProtectedMinutes(bool force = false)
	{
		if (!base.isServer)
		{
			return 0f;
		}
		if (!force && UnityEngine.Time.realtimeSinceStartup < this.nextProtectedCalcTime)
		{
			return this.cachedProtectedMinutes;
		}
		this.nextProtectedCalcTime = UnityEngine.Time.realtimeSinceStartup + 60f;
		List<global::ItemAmount> list = Facepunch.Pool.Get<List<global::ItemAmount>>();
		this.CalculateUpkeepCostAmounts(list);
		float num = this.CalculateUpkeepPeriodMinutes();
		float num2 = -1f;
		if (base.inventory != null)
		{
			using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
			{
				foreach (global::ItemAmount itemAmount in list)
				{
					pooledList.Clear();
					base.inventory.FindItemsByItemID(pooledList, itemAmount.itemid);
					int num3 = pooledList.Sum((global::Item x) => x.amount);
					if (num3 > 0 && itemAmount.amount > 0f)
					{
						float num4 = (float)num3 / itemAmount.amount * num;
						if (num2 == -1f || num4 < num2)
						{
							num2 = num4;
						}
					}
					else
					{
						num2 = 0f;
					}
				}
				if (num2 == -1f)
				{
					num2 = 0f;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::ItemAmount>(ref list);
		this.cachedProtectedMinutes = num2;
		Interface.CallHook("OnCupboardProtectionCalculated", this, this.cachedProtectedMinutes);
		return this.cachedProtectedMinutes;
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x000AA8B4 File Offset: 0x000A8AB4
	public override void OnDied(global::HitInfo info)
	{
		if (info != null && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc && info.InitiatorPlayer.serverClan != null)
		{
			IEnumerable<ClanMember> members = info.InitiatorPlayer.serverClan.Members;
			bool flag = false;
			using (IEnumerator<ClanMember> enumerator = members.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.SteamId == base.OwnerID)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				this.HandleKilledByClanMember(info.InitiatorPlayer);
			}
		}
		this.UnlinkDoorControllers();
		base.OnDied(info);
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x000AA960 File Offset: 0x000A8B60
	public override void Die(global::HitInfo info = null)
	{
		if (this.IsDead())
		{
			return;
		}
		if (ConVar.Decay.upkeep_grief_protection > 0f)
		{
			this.PurchaseAntiGriefTime(ConVar.Decay.upkeep_grief_protection * 60f);
		}
		base.Die(info);
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x000AA990 File Offset: 0x000A8B90
	private void HandleKilledByClanMember(global::BasePlayer player)
	{
		global::BuildingPrivlidge.<HandleKilledByClanMember>d__48 <HandleKilledByClanMember>d__;
		<HandleKilledByClanMember>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<HandleKilledByClanMember>d__.<>4__this = this;
		<HandleKilledByClanMember>d__.player = player;
		<HandleKilledByClanMember>d__.<>1__state = -1;
		<HandleKilledByClanMember>d__.<>t__builder.Start<global::BuildingPrivlidge.<HandleKilledByClanMember>d__48>(ref <HandleKilledByClanMember>d__);
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x000AA9D0 File Offset: 0x000A8BD0
	public override void DecayTick()
	{
		global::BuildingBlock nearbyBuildingBlock = base.GetNearbyBuildingBlock();
		if (nearbyBuildingBlock != null)
		{
			global::BuildingManager.Building building = nearbyBuildingBlock.GetBuilding();
			if (building != null && building.ID != this.buildingID)
			{
				base.AttachToBuilding(building.ID);
			}
		}
		else
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
		if (this.EnsurePrimary())
		{
			base.DecayTick();
		}
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x000AAA28 File Offset: 0x000A8C28
	public bool EnsurePrimary()
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building != null)
		{
			global::BuildingPrivlidge dominatingBuildingPrivilege = building.GetDominatingBuildingPrivilege();
			if (dominatingBuildingPrivilege != null && dominatingBuildingPrivilege != this)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.Gib);
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x000AAA64 File Offset: 0x000A8C64
	public void MarkProtectedMinutesDirty(float delay = 0f)
	{
		this.nextProtectedCalcTime = UnityEngine.Time.realtimeSinceStartup + delay;
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x000AAA74 File Offset: 0x000A8C74
	private static float CalculateTaxRate(int entityCount, bool blocks)
	{
		if (entityCount != 0)
		{
			int num = entityCount;
			float num2 = 0f;
			for (int i = 0; i < 4; i++)
			{
				float num3 = blocks ? ConVar.Decay.bracket_0_costfraction : ConVar.Decay.bracket_0_doorfraction;
				int b = blocks ? ConVar.Decay.bracket_0_blockcount : ConVar.Decay.bracket_0_doorcount;
				switch (i)
				{
				case 1:
					num3 = (blocks ? ConVar.Decay.bracket_1_costfraction : ConVar.Decay.bracket_1_doorfraction);
					b = (blocks ? ConVar.Decay.bracket_1_blockcount : ConVar.Decay.bracket_1_doorcount);
					break;
				case 2:
					num3 = (blocks ? ConVar.Decay.bracket_2_costfraction : ConVar.Decay.bracket_1_doorfraction);
					b = (blocks ? ConVar.Decay.bracket_2_blockcount : ConVar.Decay.bracket_1_doorcount);
					break;
				case 3:
					num3 = (blocks ? ConVar.Decay.bracket_3_costfraction : ConVar.Decay.bracket_1_doorfraction);
					b = int.MaxValue;
					break;
				}
				if (num > 0)
				{
					int num4 = Mathf.Min(num, b);
					num -= num4;
					num2 += (float)num4 * num3;
				}
			}
			return num2 / (float)entityCount;
		}
		if (!blocks)
		{
			return ConVar.Decay.bracket_0_doorfraction;
		}
		return ConVar.Decay.bracket_0_costfraction;
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000AAB6C File Offset: 0x000A8D6C
	private float CalculateDoorTaxRate()
	{
		if (!ConVar.Decay.use_door_upkeep_brackets)
		{
			return this.CalculateBuildingTaxRate();
		}
		global::BuildingManager.Building building = base.GetBuilding();
		if (building == null)
		{
			return ConVar.Decay.bracket_0_doorfraction;
		}
		if (!building.HasDecayEntities())
		{
			return ConVar.Decay.bracket_0_doorfraction;
		}
		return global::BuildingPrivlidge.CalculateTaxRate(building.doors.Count, false);
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000AABB8 File Offset: 0x000A8DB8
	public float CalculateBuildingTaxRate()
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building == null)
		{
			return ConVar.Decay.bracket_0_costfraction;
		}
		if (!building.HasBuildingBlocks())
		{
			return ConVar.Decay.bracket_0_costfraction;
		}
		return global::BuildingPrivlidge.CalculateTaxRate(building.buildingBlocks.Count, true);
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000AABF4 File Offset: 0x000A8DF4
	public void ApplyUpkeepPayment()
	{
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		for (int i = 0; i < this.upkeepBuffer.Count; i++)
		{
			global::ItemAmount itemAmount = this.upkeepBuffer[i];
			int num = (int)itemAmount.amount;
			if (num >= 1)
			{
				base.inventory.Take(list, itemAmount.itemid, num, true);
				Facepunch.Rust.Analytics.Azure.AddPendingItems(this, itemAmount.itemDef.shortname, num, "upkeep", true, true);
				foreach (global::Item item in list)
				{
					if (this.IsDebugging())
					{
						Debug.Log(string.Concat(new string[]
						{
							this.ToString(),
							": Using ",
							item.amount.ToString(),
							" of ",
							item.info.shortname
						}));
					}
					item.UseItem(item.amount);
				}
				list.Clear();
				itemAmount.amount -= (float)num;
				this.upkeepBuffer[i] = itemAmount;
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x000AAD30 File Offset: 0x000A8F30
	public void QueueUpkeepPayment(List<global::ItemAmount> itemAmounts)
	{
		for (int i = 0; i < itemAmounts.Count; i++)
		{
			global::ItemAmount itemAmount = itemAmounts[i];
			bool flag = false;
			foreach (global::ItemAmount itemAmount2 in this.upkeepBuffer)
			{
				if (itemAmount2.itemDef == itemAmount.itemDef)
				{
					itemAmount2.amount += itemAmount.amount;
					if (this.IsDebugging())
					{
						Debug.Log(string.Concat(new string[]
						{
							this.ToString(),
							": Adding ",
							itemAmount.amount.ToString(),
							" of ",
							itemAmount.itemDef.shortname,
							" to ",
							itemAmount2.amount.ToString()
						}));
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (this.IsDebugging())
				{
					Debug.Log(string.Concat(new string[]
					{
						this.ToString(),
						": Adding ",
						itemAmount.amount.ToString(),
						" of ",
						itemAmount.itemDef.shortname
					}));
				}
				this.upkeepBuffer.Add(new global::ItemAmount(itemAmount.itemDef, itemAmount.amount));
			}
		}
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x000AAEA0 File Offset: 0x000A90A0
	public bool CanAffordUpkeepPayment(List<global::ItemAmount> itemAmounts)
	{
		for (int i = 0; i < itemAmounts.Count; i++)
		{
			global::ItemAmount itemAmount = itemAmounts[i];
			if ((float)base.inventory.GetAmount(itemAmount.itemid, true) < itemAmount.amount)
			{
				if (this.IsDebugging())
				{
					Debug.Log(string.Concat(new string[]
					{
						this.ToString(),
						": Can't afford ",
						itemAmount.amount.ToString(),
						" of ",
						itemAmount.itemDef.shortname
					}));
				}
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000AAF34 File Offset: 0x000A9134
	public float PurchaseUpkeepTime(global::DecayEntity entity, float deltaTime)
	{
		float num = this.CalculateUpkeepCostFraction(false);
		float num2 = this.CalculateUpkeepCostFraction(true);
		float num3 = this.CalculateUpkeepPeriodMinutes() * 60f;
		float multiplier = ((entity is global::Door) ? num2 : num) * deltaTime / num3;
		List<global::ItemAmount> itemAmounts = Facepunch.Pool.Get<List<global::ItemAmount>>();
		entity.CalculateUpkeepCostAmounts(itemAmounts, multiplier);
		bool flag = this.CanAffordUpkeepPayment(itemAmounts);
		this.QueueUpkeepPayment(itemAmounts);
		Facepunch.Pool.FreeUnmanaged<global::ItemAmount>(ref itemAmounts);
		this.ApplyUpkeepPayment();
		if (!flag)
		{
			return 0f;
		}
		return deltaTime;
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x000AAFA8 File Offset: 0x000A91A8
	public void PurchaseUpkeepTime(float deltaTime)
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building != null && building.HasDecayEntities())
		{
			float num = Mathf.Min(this.GetProtectedMinutes(true) * 60f, deltaTime);
			if (num > 0f)
			{
				foreach (global::DecayEntity decayEntity in building.decayEntities)
				{
					float protectedSeconds = decayEntity.GetProtectedSeconds();
					if (num > protectedSeconds)
					{
						float time = this.PurchaseUpkeepTime(decayEntity, num - protectedSeconds);
						decayEntity.AddUpkeepTime(time);
						if (this.IsDebugging())
						{
							Debug.Log(string.Concat(new string[]
							{
								this.ToString(),
								" purchased upkeep time for ",
								decayEntity.ToString(),
								": ",
								protectedSeconds.ToString(),
								" + ",
								time.ToString(),
								" = ",
								decayEntity.GetProtectedSeconds().ToString()
							}));
						}
					}
				}
			}
		}
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x000AB0C8 File Offset: 0x000A92C8
	public void PurchaseAntiGriefTime(float deltaTime)
	{
		global::BuildingManager.Building building = base.GetBuilding();
		if (building == null || !building.HasDecayEntities())
		{
			return;
		}
		foreach (global::DecayEntity decayEntity in building.decayEntities)
		{
			float protectedSeconds = decayEntity.GetProtectedSeconds();
			float num = Mathf.Max(0f, deltaTime - protectedSeconds);
			if (num > 0f)
			{
				float time = this.PurchaseUpkeepTime(decayEntity, num);
				decayEntity.AddUpkeepTime(time);
				if (this.IsDebugging())
				{
					Debug.Log(string.Concat(new string[]
					{
						this.ToString(),
						" purchased upkeep time for ",
						decayEntity.ToString(),
						": ",
						protectedSeconds.ToString(),
						" + ",
						time.ToString(),
						" = ",
						decayEntity.GetProtectedSeconds().ToString()
					}));
				}
			}
		}
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x000AB1D4 File Offset: 0x000A93D4
	public static string FormatUpkeepMinutes(float minutes)
	{
		int num = Mathf.FloorToInt(minutes / 60f);
		int num2 = Mathf.FloorToInt(minutes - (float)num * 60f);
		int num3 = Mathf.FloorToInt(minutes * 60f % 60f);
		if (num >= 72)
		{
			string text = Translate.Get("days", "days", false);
			int num4 = num / 24;
			if (num4 >= 30)
			{
				return "> 30 " + text;
			}
			return string.Format("{0:N0} {1}", num4, text);
		}
		else
		{
			if (num >= 12)
			{
				return string.Format("{0:N0} hrs", num);
			}
			if (num >= 1)
			{
				return string.Format("{0:N0}h{1:N0}m", num, num2);
			}
			if (minutes >= 1f)
			{
				return string.Format("{0:N0}m{1:N0}s", num2, num3);
			}
			return string.Format("{0:N0}s", minutes * 60f);
		}
	}

	// Token: 0x04000CA6 RID: 3238
	public GameObject assignDialog;

	// Token: 0x04000CA7 RID: 3239
	[NonSerialized]
	public HashSet<ulong> authorizedPlayers = new HashSet<ulong>();

	// Token: 0x04000CA8 RID: 3240
	public const global::BaseEntity.Flags Flag_MaxAuths = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000CA9 RID: 3241
	public const global::BaseEntity.Flags Flag_BlockAllFromBuilding = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000CAA RID: 3242
	public List<global::ItemDefinition> allowedConstructionItems = new List<global::ItemDefinition>();

	// Token: 0x04000CAB RID: 3243
	private static ListHashSet<global::ItemDefinition> allowedConstructionFast = null;

	// Token: 0x04000CAC RID: 3244
	public float cachedProtectedMinutes;

	// Token: 0x04000CAD RID: 3245
	public float nextProtectedCalcTime;

	// Token: 0x04000CAE RID: 3246
	public static global::BuildingPrivlidge.UpkeepBracket[] upkeepBrackets = new global::BuildingPrivlidge.UpkeepBracket[]
	{
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_0_blockcount, ConVar.Decay.bracket_0_costfraction),
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_1_blockcount, ConVar.Decay.bracket_1_costfraction),
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_2_blockcount, ConVar.Decay.bracket_2_costfraction),
		new global::BuildingPrivlidge.UpkeepBracket(0, ConVar.Decay.bracket_3_costfraction)
	};

	// Token: 0x04000CAF RID: 3247
	private static global::BuildingPrivlidge.UpkeepBracket[] doorUpkeepBrackets = new global::BuildingPrivlidge.UpkeepBracket[]
	{
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_0_doorcount, ConVar.Decay.bracket_0_doorfraction),
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_1_doorcount, ConVar.Decay.bracket_1_doorfraction),
		new global::BuildingPrivlidge.UpkeepBracket(ConVar.Decay.bracket_2_doorcount, ConVar.Decay.bracket_2_doorfraction),
		new global::BuildingPrivlidge.UpkeepBracket(0, ConVar.Decay.bracket_3_doorfraction)
	};

	// Token: 0x04000CB0 RID: 3248
	public List<global::ItemAmount> upkeepBuffer = new List<global::ItemAmount>();

	// Token: 0x0200016E RID: 366
	public class UpkeepBracket
	{
		// Token: 0x06001C36 RID: 7222 RVA: 0x000AB398 File Offset: 0x000A9598
		public UpkeepBracket(int numObjs, float frac)
		{
			this.objectsUpTo = numObjs;
			this.fraction = frac;
			this.blocksTaxPaid = 0f;
		}

		// Token: 0x04000CB1 RID: 3249
		public int objectsUpTo;

		// Token: 0x04000CB2 RID: 3250
		public float fraction;

		// Token: 0x04000CB3 RID: 3251
		public float blocksTaxPaid;
	}
}
