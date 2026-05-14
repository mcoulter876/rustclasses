using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000228 RID: 552
public class KeyLock : global::BaseLock
{
	// Token: 0x0600247D RID: 9341 RVA: 0x000E2E60 File Offset: 0x000E1060
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("KeyLock.OnRpcMessage", 0))
		{
			if (rpc == 4135414453U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_CreateKey ");
				}
				using (TimeWarning.New("RPC_CreateKey", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4135414453U, "RPC_CreateKey", this, player, 3f, true))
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
							this.RPC_CreateKey(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_CreateKey", true);
					}
				}
				return true;
			}
			if (rpc == 954115386U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Lock ");
				}
				using (TimeWarning.New("RPC_Lock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(954115386U, "RPC_Lock", this, player, 3f, true))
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
							this.RPC_Lock(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Lock", true);
					}
				}
				return true;
			}
			if (rpc == 1663222372U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Unlock ");
				}
				using (TimeWarning.New("RPC_Unlock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1663222372U, "RPC_Unlock", this, player, 3f, true))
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
							this.RPC_Unlock(rpc4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_Unlock", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600247E RID: 9342 RVA: 0x000E32E4 File Offset: 0x000E14E4
	public override bool HasLockPermission(global::BasePlayer player)
	{
		if (player.IsDead())
		{
			return false;
		}
		if (player.userID == base.OwnerID)
		{
			return true;
		}
		bool result;
		using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
		{
			player.inventory.FindItemsByItemID(pooledList, this.keyItemType.itemid);
			for (int i = 0; i < pooledList.Count; i++)
			{
				if (this.CanKeyUnlockUs(pooledList[i]))
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	// Token: 0x0600247F RID: 9343 RVA: 0x000E3370 File Offset: 0x000E1570
	private bool CanKeyUnlockUs(global::Item key)
	{
		return key.instanceData != null && key.instanceData.dataInt == this.keyCode;
	}

	// Token: 0x06002480 RID: 9344 RVA: 0x000E3394 File Offset: 0x000E1594
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.keyLock != null)
		{
			this.LoadKeylockData(info.msg.keyLock);
		}
	}

	// Token: 0x06002481 RID: 9345 RVA: 0x000E33BC File Offset: 0x000E15BC
	public void LoadKeylockData(ProtoBuf.KeyLock keyLock)
	{
		if (keyLock != null)
		{
			this.keyCode = keyLock.code;
		}
	}

	// Token: 0x06002482 RID: 9346 RVA: 0x000E33D0 File Offset: 0x000E15D0
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x06002483 RID: 9347 RVA: 0x000E33D4 File Offset: 0x000E15D4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.OwnerID == 0UL && base.GetParentEntity())
		{
			base.OwnerID = base.GetParentEntity().OwnerID;
		}
	}

	// Token: 0x06002484 RID: 9348 RVA: 0x000E3404 File Offset: 0x000E1604
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.keyLock = Facepunch.Pool.Get<ProtoBuf.KeyLock>();
			info.msg.keyLock.code = this.keyCode;
		}
	}

	// Token: 0x06002485 RID: 9349 RVA: 0x000E343C File Offset: 0x000E163C
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.keyCode = UnityEngine.Random.Range(1, 100000);
		this.Lock(deployedBy);
	}

	// Token: 0x06002486 RID: 9350 RVA: 0x000E3460 File Offset: 0x000E1660
	public override bool OnTryToOpen(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseLockedEntity", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.HasLockPermission(player) || !base.IsLocked();
	}

	// Token: 0x06002487 RID: 9351 RVA: 0x000E34A0 File Offset: 0x000E16A0
	public override bool OnTryToClose(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseLockedEntity", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.HasLockPermission(player) || !base.IsLocked();
	}

	// Token: 0x06002488 RID: 9352 RVA: 0x000E34E0 File Offset: 0x000E16E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	private void RPC_Unlock(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!base.IsLocked())
		{
			return;
		}
		if (Interface.CallHook("CanUnlock", rpc.player, this) != null)
		{
			return;
		}
		if (!this.HasLockPermission(rpc.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002489 RID: 9353 RVA: 0x000E353C File Offset: 0x000E173C
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Lock(global::BaseEntity.RPCMessage rpc)
	{
		this.Lock(rpc.player);
	}

	// Token: 0x0600248A RID: 9354 RVA: 0x000E354C File Offset: 0x000E174C
	private void Lock(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (!player.CanInteract())
		{
			return;
		}
		if (base.IsLocked())
		{
			return;
		}
		if (Interface.CallHook("CanLock", player, this) != null)
		{
			return;
		}
		if (!this.HasLockPermission(player))
		{
			return;
		}
		this.LockLock(player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600248B RID: 9355 RVA: 0x000E35A0 File Offset: 0x000E17A0
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	[global::BaseEntity.RPC_Server]
	private void RPC_CreateKey(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (base.IsLocked() && !this.HasLockPermission(rpc.player))
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(this.keyItemType.itemid);
		if (itemDefinition == null)
		{
			string str = "RPC_CreateKey: Itemdef is missing! ";
			global::ItemDefinition itemDefinition2 = this.keyItemType;
			Debug.LogWarning(str + ((itemDefinition2 != null) ? itemDefinition2.ToString() : null));
			return;
		}
		global::ItemBlueprint bp = global::ItemManager.FindBlueprint(itemDefinition);
		if (rpc.player.inventory.crafting.CanCraft(bp, 1, false))
		{
			ProtoBuf.Item.InstanceData instanceData = Facepunch.Pool.Get<ProtoBuf.Item.InstanceData>();
			instanceData.dataInt = this.keyCode;
			rpc.player.inventory.crafting.CraftItem(bp, rpc.player, instanceData, 1, 0, null, false);
			if (!this.firstKeyCreated)
			{
				this.LockLock(rpc.player);
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				this.firstKeyCreated = true;
			}
			return;
		}
	}

	// Token: 0x0600248C RID: 9356 RVA: 0x000E3688 File Offset: 0x000E1888
	public void LockLock(global::BasePlayer player)
	{
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		if (player.IsValid())
		{
			player.GiveAchievement("LOCK_LOCK", false);
		}
	}

	// Token: 0x04001306 RID: 4870
	[global::ItemSelector]
	public global::ItemDefinition keyItemType;

	// Token: 0x04001307 RID: 4871
	public int keyCode;

	// Token: 0x04001308 RID: 4872
	public bool firstKeyCreated;
}
