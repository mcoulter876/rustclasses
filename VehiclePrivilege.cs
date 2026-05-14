using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000300 RID: 768
public class VehiclePrivilege : global::SimplePrivilege
{
	// Token: 0x06003168 RID: 12648 RVA: 0x0013B87C File Offset: 0x00139A7C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VehiclePrivilege.OnRpcMessage", 0))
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
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(82205621U, "AddAuthorize", this, player, 3f, false))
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
			if (rpc == 1092560690U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AddSelfAuthorize ");
				}
				using (TimeWarning.New("AddSelfAuthorize", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1092560690U, "AddSelfAuthorize", this, player, 3f, false))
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
							this.AddSelfAuthorize(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in AddSelfAuthorize", true);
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
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(253307592U, "ClearList", this, player, 3f, false))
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
							this.ClearList(rpc4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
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
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3617985969U, "RemoveSelfAuthorize", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RemoveSelfAuthorize(rpc5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RemoveSelfAuthorize", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06003169 RID: 12649 RVA: 0x0013BE6C File Offset: 0x0013A06C
	// (set) Token: 0x0600316A RID: 12650 RVA: 0x0013BE90 File Offset: 0x0013A090
	public global::BaseVehicle ParentVehicle
	{
		get
		{
			if (this.parentVehicle == null)
			{
				this.parentVehicle = global::VehiclePrivilege.FindParentVehicleRecursive(this, 5);
			}
			return this.parentVehicle;
		}
		set
		{
			this.parentVehicle = value;
		}
	}

	// Token: 0x0600316B RID: 12651 RVA: 0x0013BE9C File Offset: 0x0013A09C
	private static global::BaseVehicle FindParentVehicleRecursive(global::BaseEntity startEnt, int maxDepth)
	{
		if (startEnt == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = startEnt;
		int num = 0;
		while (baseEntity != null && num++ < maxDepth)
		{
			global::BaseEntity parentEntity = baseEntity.GetParentEntity();
			if (parentEntity == null)
			{
				return null;
			}
			global::BaseVehicle baseVehicle = parentEntity as global::BaseVehicle;
			if (baseVehicle != null)
			{
				return baseVehicle;
			}
			baseEntity = parentEntity;
		}
		return null;
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x0013BEF4 File Offset: 0x0013A0F4
	public bool IsDriver(global::BasePlayer player)
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity == null)
		{
			return false;
		}
		global::BaseVehicle baseVehicle = parentEntity as global::BaseVehicle;
		return !(baseVehicle == null) && baseVehicle.IsDriver(player);
	}

	// Token: 0x0600316D RID: 12653 RVA: 0x0013BF2C File Offset: 0x0013A12C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void AddSelfAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanModifyAuth(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnCupboardAuthorize", this, rpc.player) != null)
		{
			return;
		}
		this.AddPlayer(rpc.player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600316E RID: 12654 RVA: 0x0013BF80 File Offset: 0x0013A180
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void AddAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.SupportFriendListAdd)
		{
			return;
		}
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!base.IsAuthed(rpc.player))
		{
			return;
		}
		if (!this.CanModifyAuth(rpc.player))
		{
			return;
		}
		ulong targetPlayerId = rpc.read.UInt64();
		this.AddPlayer(rpc.player, targetPlayerId);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600316F RID: 12655 RVA: 0x0013BFE4 File Offset: 0x0013A1E4
	public void AddPlayer(global::BasePlayer granter, ulong targetPlayerId)
	{
		if (base.AtMaxAuthCapacity())
		{
			return;
		}
		this.authorizedPlayers.Add(targetPlayerId);
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, granter, this.authorizedPlayers, "added", targetPlayerId);
		base.UpdateMaxAuthCapacity();
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x0013C018 File Offset: 0x0013A218
	public void AddPlayer(global::BasePlayer player)
	{
		if (base.AtMaxAuthCapacity())
		{
			return;
		}
		this.authorizedPlayers.Add(player.userID);
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, player, this.authorizedPlayers, "added", player.userID);
		base.UpdateMaxAuthCapacity();
	}

	// Token: 0x06003171 RID: 12657 RVA: 0x0013C068 File Offset: 0x0013A268
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RemoveSelfAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanModifyAuth(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnCupboardDeauthorize", this, rpc.player) != null)
		{
			return;
		}
		this.authorizedPlayers.Remove(rpc.player.userID);
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, rpc.player, this.authorizedPlayers, "removed", rpc.player.userID);
		base.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003172 RID: 12658 RVA: 0x0013C0F8 File Offset: 0x0013A2F8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void ClearList(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanModifyAuth(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnCupboardClearList", this, rpc.player) != null)
		{
			return;
		}
		this.authorizedPlayers.Clear();
		base.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x0013C150 File Offset: 0x0013A350
	private bool CanModifyAuth(global::BasePlayer player)
	{
		return !this.OnlyDriverCanModifyAuth || this.IsDriver(player);
	}

	// Token: 0x04001CC0 RID: 7360
	public GameObject assignDialog;

	// Token: 0x04001CC1 RID: 7361
	public bool SupportFriendListAdd;

	// Token: 0x04001CC2 RID: 7362
	public bool OnlyDriverCanModifyAuth = true;

	// Token: 0x04001CC3 RID: 7363
	private global::BaseVehicle parentVehicle;
}
