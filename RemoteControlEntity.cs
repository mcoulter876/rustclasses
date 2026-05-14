using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200028C RID: 652
public class RemoteControlEntity : global::BaseCombatEntity, global::IRemoteControllable, global::IAdminUpdatableIdentifier
{
	// Token: 0x06002A80 RID: 10880 RVA: 0x0010D208 File Offset: 0x0010B408
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RemoteControlEntity.OnRpcMessage", 0))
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

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06002A81 RID: 10881 RVA: 0x0010D6C8 File Offset: 0x0010B8C8
	public bool CanPing
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002A82 RID: 10882 RVA: 0x0010D6CC File Offset: 0x0010B8CC
	public Transform GetEyes()
	{
		return this.viewEyes;
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x0010D6D4 File Offset: 0x0010B8D4
	public float GetFovScale()
	{
		return 1f;
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x0010D6DC File Offset: 0x0010B8DC
	public global::BaseEntity GetEnt()
	{
		return this;
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x0010D6E0 File Offset: 0x0010B8E0
	public string GetIdentifier()
	{
		return this.rcIdentifier;
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06002A86 RID: 10886 RVA: 0x0010D6E8 File Offset: 0x0010B8E8
	public virtual bool CanAcceptInput
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06002A87 RID: 10887 RVA: 0x0010D6EC File Offset: 0x0010B8EC
	// (set) Token: 0x06002A88 RID: 10888 RVA: 0x0010D6F4 File Offset: 0x0010B8F4
	public int ViewerCount { get; set; }

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06002A89 RID: 10889 RVA: 0x0010D700 File Offset: 0x0010B900
	// (set) Token: 0x06002A8A RID: 10890 RVA: 0x0010D708 File Offset: 0x0010B908
	public global::CameraViewerId? ControllingViewerId { get; set; }

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06002A8B RID: 10891 RVA: 0x0010D714 File Offset: 0x0010B914
	public bool IsBeingControlled
	{
		get
		{
			return this.ViewerCount > 0 && this.ControllingViewerId != null;
		}
	}

	// Token: 0x06002A8C RID: 10892 RVA: 0x0010D73C File Offset: 0x0010B93C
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

	// Token: 0x06002A8D RID: 10893 RVA: 0x0010D788 File Offset: 0x0010B988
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

	// Token: 0x06002A8E RID: 10894 RVA: 0x0010D7E4 File Offset: 0x0010B9E4
	public virtual void UserInput(global::InputState inputState, global::CameraViewerId viewerID)
	{
	}

	// Token: 0x06002A8F RID: 10895 RVA: 0x0010D7E8 File Offset: 0x0010B9E8
	public void UpdateIdentifier(string newID, bool clientSend = false)
	{
		string text = this.rcIdentifier;
		if (base.isServer)
		{
			if (!global::RemoteControlEntity.IDInUse(newID))
			{
				this.rcIdentifier = newID;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002A90 RID: 10896 RVA: 0x0010D810 File Offset: 0x0010BA10
	public virtual void RCSetup()
	{
		if (base.isServer)
		{
			global::RemoteControlEntity.InstallControllable(this);
		}
	}

	// Token: 0x06002A91 RID: 10897 RVA: 0x0010D824 File Offset: 0x0010BA24
	public virtual void RCShutdown()
	{
		if (base.isServer)
		{
			global::RemoteControlEntity.RemoveControllable(this);
		}
	}

	// Token: 0x06002A92 RID: 10898 RVA: 0x0010D838 File Offset: 0x0010BA38
	public override void InitShared()
	{
		base.InitShared();
		this.RCSetup();
	}

	// Token: 0x06002A93 RID: 10899 RVA: 0x0010D848 File Offset: 0x0010BA48
	public override void DestroyShared()
	{
		this.RCShutdown();
		base.DestroyShared();
	}

	// Token: 0x06002A94 RID: 10900 RVA: 0x0010D858 File Offset: 0x0010BA58
	public virtual bool CanControl(ulong playerID)
	{
		object obj = Interface.CallHook("OnEntityControl", this, playerID);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06002A95 RID: 10901 RVA: 0x0010D888 File Offset: 0x0010BA88
	public virtual bool RequiresMouse
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06002A96 RID: 10902 RVA: 0x0010D88C File Offset: 0x0010BA8C
	public virtual float MaxRange
	{
		get
		{
			return 10000f;
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06002A97 RID: 10903 RVA: 0x0010D894 File Offset: 0x0010BA94
	public global::RemoteControllableControls RequiredControls
	{
		get
		{
			return this.rcControls;
		}
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x0010D89C File Offset: 0x0010BA9C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void Server_SetID(global::BaseEntity.RPCMessage msg)
	{
		string oldID = msg.read.String(256, false);
		string newID = msg.read.String(256, false);
		this.SetID(msg.player, oldID, newID, false);
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x0010D8DC File Offset: 0x0010BADC
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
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

	// Token: 0x06002A9A RID: 10906 RVA: 0x0010D948 File Offset: 0x0010BB48
	public void SetID(global::BasePlayer player, string oldID, string newID, bool bypassChecks = false)
	{
		if (!this.CanChangeID(player) || !this.CanControl(player.userID))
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
			Debug.Log("SetID success!");
			this.UpdateIdentifier(newID, false);
		}
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x0010D9AC File Offset: 0x0010BBAC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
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

	// Token: 0x06002A9C RID: 10908 RVA: 0x0010D9EC File Offset: 0x0010BBEC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.rcEntity = Facepunch.Pool.Get<RCEntity>();
			info.msg.rcEntity.identifier = this.GetIdentifier();
		}
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x0010DA24 File Offset: 0x0010BC24
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.rcEntity != null && global::ComputerStation.IsValidIdentifier(info.msg.rcEntity.identifier))
		{
			this.UpdateIdentifier(info.msg.rcEntity.identifier, false);
		}
	}

	// Token: 0x06002A9E RID: 10910 RVA: 0x0010DA74 File Offset: 0x0010BC74
	public virtual bool CanChangeID(global::BasePlayer player)
	{
		return player != null && ((player.CanBuild() && player.IsBuildingAuthed() && player.IsHoldingEntity<global::Hammer>()) || player.IsAdmin || player.IsDeveloper);
	}

	// Token: 0x06002A9F RID: 10911 RVA: 0x0010DAAC File Offset: 0x0010BCAC
	public static bool IDInUse(string id)
	{
		return global::RemoteControlEntity.FindByID(id) != null;
	}

	// Token: 0x06002AA0 RID: 10912 RVA: 0x0010DAB8 File Offset: 0x0010BCB8
	public static global::IRemoteControllable FindByID(string id)
	{
		foreach (global::IRemoteControllable remoteControllable in global::RemoteControlEntity.allControllables)
		{
			if (remoteControllable != null && remoteControllable.GetIdentifier() == id)
			{
				return remoteControllable;
			}
		}
		return null;
	}

	// Token: 0x06002AA1 RID: 10913 RVA: 0x0010DB1C File Offset: 0x0010BD1C
	public static bool InstallControllable(global::IRemoteControllable newControllable)
	{
		if (global::RemoteControlEntity.allControllables.Contains(newControllable))
		{
			return false;
		}
		global::RemoteControlEntity.allControllables.Add(newControllable);
		return true;
	}

	// Token: 0x06002AA2 RID: 10914 RVA: 0x0010DB3C File Offset: 0x0010BD3C
	public static bool RemoveControllable(global::IRemoteControllable newControllable)
	{
		if (!global::RemoteControlEntity.allControllables.Contains(newControllable))
		{
			return false;
		}
		global::RemoteControlEntity.allControllables.Remove(newControllable);
		return true;
	}

	// Token: 0x04001741 RID: 5953
	public static List<global::IRemoteControllable> allControllables = new List<global::IRemoteControllable>();

	// Token: 0x04001742 RID: 5954
	[Header("RC Entity")]
	public string rcIdentifier = "";

	// Token: 0x04001743 RID: 5955
	public Transform viewEyes;

	// Token: 0x04001744 RID: 5956
	public global::GameObjectRef IDPanelPrefab;

	// Token: 0x04001745 RID: 5957
	public global::RemoteControllableControls rcControls;
}
