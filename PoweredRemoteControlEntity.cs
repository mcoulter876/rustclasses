using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000278 RID: 632
public class PoweredRemoteControlEntity : global::IOEntity, global::IRemoteControllable, global::IAdminUpdatableIdentifier
{
	// Token: 0x0600295F RID: 10591 RVA: 0x00106344 File Offset: 0x00104544
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PoweredRemoteControlEntity.OnRpcMessage", 0))
		{
			if (rpc == 2025588587U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AdminUpdateIdentifier ");
				}
				using (TimeWarning.New("Server_AdminUpdateIdentifier", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2025588587U, "Server_AdminUpdateIdentifier", this, player, 3f, false))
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
							this.Server_AdminUpdateIdentifier(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_AdminUpdateIdentifier", true);
					}
				}
				return true;
			}
			if (rpc == 1677685895U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestOpenRCPanel ");
				}
				using (TimeWarning.New("SERVER_RequestOpenRCPanel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3f, false))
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
							this.SERVER_RequestOpenRCPanel(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_RequestOpenRCPanel", true);
					}
				}
				return true;
			}
			if (rpc == 1053317251U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetID ");
				}
				using (TimeWarning.New("Server_SetID", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1053317251U, "Server_SetID", this, player, 3f, false))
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
							this.Server_SetID(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in Server_SetID", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x00106804 File Offset: 0x00104A04
	public bool IsStatic()
	{
		return this.isStatic;
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06002961 RID: 10593 RVA: 0x0010680C File Offset: 0x00104A0C
	public virtual bool RequiresMouse
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06002962 RID: 10594 RVA: 0x00106810 File Offset: 0x00104A10
	public virtual float MaxRange
	{
		get
		{
			return 10000f;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06002963 RID: 10595 RVA: 0x00106818 File Offset: 0x00104A18
	public global::RemoteControllableControls RequiredControls
	{
		get
		{
			return this.rcControls;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06002964 RID: 10596 RVA: 0x00106820 File Offset: 0x00104A20
	public bool CanPing
	{
		get
		{
			return this.EntityCanPing;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06002965 RID: 10597 RVA: 0x00106828 File Offset: 0x00104A28
	protected virtual bool EntityCanPing
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06002966 RID: 10598 RVA: 0x0010682C File Offset: 0x00104A2C
	public virtual bool CanAcceptInput
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06002967 RID: 10599 RVA: 0x00106830 File Offset: 0x00104A30
	// (set) Token: 0x06002968 RID: 10600 RVA: 0x00106838 File Offset: 0x00104A38
	public int ViewerCount { get; set; }

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06002969 RID: 10601 RVA: 0x00106844 File Offset: 0x00104A44
	// (set) Token: 0x0600296A RID: 10602 RVA: 0x0010684C File Offset: 0x00104A4C
	public global::CameraViewerId? ControllingViewerId { get; set; }

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x0600296B RID: 10603 RVA: 0x00106858 File Offset: 0x00104A58
	public bool IsBeingControlled
	{
		get
		{
			return this.ViewerCount > 0 && this.ControllingViewerId != null;
		}
	}

	// Token: 0x0600296C RID: 10604 RVA: 0x00106880 File Offset: 0x00104A80
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		this.UpdateRCAccess(this.IsPowered());
	}

	// Token: 0x0600296D RID: 10605 RVA: 0x00106898 File Offset: 0x00104A98
	public void UpdateRCAccess(bool isOnline)
	{
		if (isOnline)
		{
			global::RemoteControlEntity.InstallControllable(this);
			return;
		}
		global::RemoteControlEntity.RemoveControllable(this);
	}

	// Token: 0x0600296E RID: 10606 RVA: 0x001068AC File Offset: 0x00104AAC
	public override void Spawn()
	{
		base.Spawn();
		string text = "#ID";
		if (this.IsStatic() && this.rcIdentifier.Contains(text))
		{
			int length = this.rcIdentifier.IndexOf(text);
			int length2 = text.Length;
			string text2 = this.rcIdentifier.Substring(0, length);
			text2 += this.net.ID.ToString();
			this.UpdateIdentifier(text2, false);
		}
	}

	// Token: 0x0600296F RID: 10607 RVA: 0x00106924 File Offset: 0x00104B24
	public virtual bool InitializeControl(global::CameraViewerId viewerID)
	{
		int viewerCount = this.ViewerCount;
		this.ViewerCount = viewerCount + 1;
		if (this.CanAcceptInput && this.ControllingViewerId == null)
		{
			this.ControllingViewerId = new global::CameraViewerId?(viewerID);
			return true;
		}
		return !this.CanAcceptInput;
	}

	// Token: 0x06002970 RID: 10608 RVA: 0x00106970 File Offset: 0x00104B70
	public virtual void StopControl(global::CameraViewerId viewerID)
	{
		int viewerCount = this.ViewerCount;
		this.ViewerCount = viewerCount - 1;
		global::CameraViewerId? controllingViewerId = this.ControllingViewerId;
		if (controllingViewerId != null && (controllingViewerId == null || controllingViewerId.GetValueOrDefault() == viewerID))
		{
			this.ControllingViewerId = null;
		}
	}

	// Token: 0x06002971 RID: 10609 RVA: 0x001069CC File Offset: 0x00104BCC
	public virtual void UserInput(global::InputState inputState, global::CameraViewerId viewerID)
	{
	}

	// Token: 0x06002972 RID: 10610 RVA: 0x001069D0 File Offset: 0x00104BD0
	public Transform GetEyes()
	{
		return this.viewEyes;
	}

	// Token: 0x06002973 RID: 10611 RVA: 0x001069D8 File Offset: 0x00104BD8
	public virtual float GetFovScale()
	{
		return 1f;
	}

	// Token: 0x06002974 RID: 10612 RVA: 0x001069E0 File Offset: 0x00104BE0
	public virtual bool CanControl(ulong playerID)
	{
		object obj = Interface.CallHook("OnEntityControl", this, playerID);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.IsPowered() || this.IsStatic();
	}

	// Token: 0x06002975 RID: 10613 RVA: 0x00106A20 File Offset: 0x00104C20
	public global::BaseEntity GetEnt()
	{
		return this;
	}

	// Token: 0x06002976 RID: 10614 RVA: 0x00106A24 File Offset: 0x00104C24
	public virtual void RCSetup()
	{
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x00106A28 File Offset: 0x00104C28
	public virtual void RCShutdown()
	{
		if (base.isServer)
		{
			global::RemoteControlEntity.RemoveControllable(this);
		}
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x00106A3C File Offset: 0x00104C3C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void Server_SetID(global::BaseEntity.RPCMessage msg)
	{
		string oldID = msg.read.String(256, false);
		string newID = msg.read.String(256, false);
		this.SetID(msg.player, oldID, newID, false);
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x00106A7C File Offset: 0x00104C7C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void Server_AdminUpdateIdentifier(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || (!msg.player.IsAdmin && !msg.player.IsDeveloper))
		{
			return;
		}
		string oldID = msg.read.String(256, false);
		string newID = msg.read.String(256, false);
		this.SetID(msg.player, oldID, newID, true);
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x00106AE8 File Offset: 0x00104CE8
	public void SetID(global::BasePlayer player, string oldID, string newID, bool bypassChecks = false)
	{
		if (this.IsStatic() && !bypassChecks)
		{
			return;
		}
		if (!this.CanChangeID(player) && !bypassChecks)
		{
			return;
		}
		if (!string.IsNullOrEmpty(oldID) && !global::ComputerStation.IsValidIdentifier(oldID))
		{
			return;
		}
		if (!global::ComputerStation.IsValidIdentifier(newID))
		{
			return;
		}
		if (oldID == this.GetIdentifier())
		{
			this.UpdateIdentifier(newID, false);
		}
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x00106B40 File Offset: 0x00104D40
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void SERVER_RequestOpenRCPanel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.CanChangeID(player))
		{
			base.ClientRPC(global::RpcTarget.Player("CLIENT_OpenRCPanel", player), this.GetIdentifier());
		}
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x00106B80 File Offset: 0x00104D80
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk || this.IsStatic())
		{
			info.msg.rcEntity = Facepunch.Pool.Get<RCEntity>();
			info.msg.rcEntity.identifier = this.GetIdentifier();
		}
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x00106BC0 File Offset: 0x00104DC0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.rcEntity != null && global::ComputerStation.IsValidIdentifier(info.msg.rcEntity.identifier))
		{
			this.UpdateIdentifier(info.msg.rcEntity.identifier, false);
		}
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x00106C10 File Offset: 0x00104E10
	public void UpdateIdentifier(string newID, bool clientSend = false)
	{
		if (Interface.CallHook("OnRemoteIdentifierUpdate", this, newID) != null)
		{
			return;
		}
		string text = this.rcIdentifier;
		if (base.isServer)
		{
			if (!global::RemoteControlEntity.IDInUse(newID))
			{
				this.rcIdentifier = newID;
			}
			if (!Rust.Application.isLoadingSave)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x00106C50 File Offset: 0x00104E50
	public string GetIdentifier()
	{
		return this.rcIdentifier;
	}

	// Token: 0x06002980 RID: 10624 RVA: 0x00106C58 File Offset: 0x00104E58
	public override void InitShared()
	{
		base.InitShared();
		this.RCSetup();
	}

	// Token: 0x06002981 RID: 10625 RVA: 0x00106C68 File Offset: 0x00104E68
	public override void DestroyShared()
	{
		this.RCShutdown();
		base.DestroyShared();
	}

	// Token: 0x06002982 RID: 10626 RVA: 0x00106C78 File Offset: 0x00104E78
	public bool CanChangeID(global::BasePlayer player)
	{
		return player != null && player.CanBuild() && player.IsBuildingAuthed();
	}

	// Token: 0x04001694 RID: 5780
	public string rcIdentifier = "";

	// Token: 0x04001695 RID: 5781
	public Transform viewEyes;

	// Token: 0x04001696 RID: 5782
	public global::GameObjectRef IDPanelPrefab;

	// Token: 0x04001697 RID: 5783
	public global::RemoteControllableControls rcControls;

	// Token: 0x04001698 RID: 5784
	public bool isStatic;

	// Token: 0x04001699 RID: 5785
	public bool appendEntityIDToIdentifier;
}
