using System;
using CompanionServer;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002BA RID: 698
public class SmartAlarm : global::AppIOEntity, global::ISubscribable
{
	// Token: 0x06002D9A RID: 11674 RVA: 0x00121AD0 File Offset: 0x0011FCD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SmartAlarm.OnRpcMessage", 0))
		{
			if (rpc == 3292290572U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetNotificationTextImpl ");
				}
				using (TimeWarning.New("SetNotificationTextImpl", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3292290572U, "SetNotificationTextImpl", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3292290572U, "SetNotificationTextImpl", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage notificationTextImpl = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetNotificationTextImpl(notificationTextImpl);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetNotificationTextImpl", true);
					}
				}
				return true;
			}
			if (rpc == 4207149767U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartSetupNotification ");
				}
				using (TimeWarning.New("StartSetupNotification", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4207149767U, "StartSetupNotification", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4207149767U, "StartSetupNotification", this, player, 3f))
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
							this.StartSetupNotification(rpc2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in StartSetupNotification", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06002D9B RID: 11675 RVA: 0x00121E24 File Offset: 0x00120024
	public override AppEntityType Type
	{
		get
		{
			return AppEntityType.Alarm;
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06002D9C RID: 11676 RVA: 0x00121E28 File Offset: 0x00120028
	// (set) Token: 0x06002D9D RID: 11677 RVA: 0x00121E30 File Offset: 0x00120030
	public override bool Value { get; set; }

	// Token: 0x06002D9E RID: 11678 RVA: 0x00121E3C File Offset: 0x0012003C
	public bool AddSubscription(ulong steamId)
	{
		return this._subscriptions.AddSubscription(steamId);
	}

	// Token: 0x06002D9F RID: 11679 RVA: 0x00121E4C File Offset: 0x0012004C
	public bool RemoveSubscription(ulong steamId)
	{
		return this._subscriptions.RemoveSubscription(steamId);
	}

	// Token: 0x06002DA0 RID: 11680 RVA: 0x00121E5C File Offset: 0x0012005C
	public bool HasSubscription(ulong steamId)
	{
		return this._subscriptions.HasSubscription(steamId);
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x00121E6C File Offset: 0x0012006C
	public override void InitShared()
	{
		base.InitShared();
		this._notificationTitle = global::SmartAlarm.DefaultNotificationTitle.translated;
		this._notificationBody = global::SmartAlarm.DefaultNotificationBody.translated;
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x00121E94 File Offset: 0x00120094
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		this.Value = (inputAmount > 0);
		if (this.Value == base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, this.Value, false, true);
		base.BroadcastValueChange();
		float num = Mathf.Max(ConVar.App.alarmcooldown, 15f);
		if (this.Value && UnityEngine.Time.realtimeSinceStartup - this._lastSentTime >= num)
		{
			global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
			if (buildingPrivilege != null)
			{
				this._subscriptions.IntersectWith(buildingPrivilege.authorizedPlayers);
			}
			this._subscriptions.SendNotification(CompanionServer.NotificationChannel.SmartAlarm, this._notificationTitle, this._notificationBody, "alarm");
			this._lastSentTime = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x00121F44 File Offset: 0x00120144
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.smartAlarm = Facepunch.Pool.Get<ProtoBuf.SmartAlarm>();
			info.msg.smartAlarm.notificationTitle = this._notificationTitle;
			info.msg.smartAlarm.notificationBody = this._notificationBody;
			info.msg.smartAlarm.subscriptions = this._subscriptions.ToList();
		}
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x00121FB8 File Offset: 0x001201B8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.smartAlarm != null)
		{
			this._notificationTitle = info.msg.smartAlarm.notificationTitle;
			this._notificationBody = info.msg.smartAlarm.notificationBody;
			this._subscriptions.LoadFrom(info.msg.smartAlarm.subscriptions);
		}
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00122028 File Offset: 0x00120228
	protected override void OnPairedWithPlayer(global::BasePlayer player)
	{
		if (player == null || this.HasSubscription(player.userID))
		{
			return;
		}
		if (!this.AddSubscription(player.userID))
		{
			player.ClientRPC(global::RpcTarget.Player("HandleCompanionPairingResult", player), 7);
		}
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00122078 File Offset: 0x00120278
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void StartSetupNotification(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
		if (buildingPrivilege != null && !buildingPrivilege.CanAdministrate(rpc.player))
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("SetupNotification", rpc.player), this._notificationTitle, this._notificationBody);
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x001220D4 File Offset: 0x001202D4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void SetNotificationTextImpl(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
		if (buildingPrivilege != null && !buildingPrivilege.CanAdministrate(rpc.player))
		{
			return;
		}
		string text = rpc.read.String(128, false);
		string text2 = rpc.read.String(512, false);
		if (!string.IsNullOrWhiteSpace(text))
		{
			this._notificationTitle = text;
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			this._notificationBody = text2;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
	}

	// Token: 0x04001982 RID: 6530
	public const global::BaseEntity.Flags Flag_HasCustomMessage = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04001983 RID: 6531
	public static readonly Translate.Phrase DefaultNotificationTitle = new Translate.Phrase("app.alarm.title", "Alarm");

	// Token: 0x04001984 RID: 6532
	public static readonly Translate.Phrase DefaultNotificationBody = new Translate.Phrase("app.alarm.body", "Your base is under attack!");

	// Token: 0x04001985 RID: 6533
	[Header("Smart Alarm")]
	public global::GameObjectRef SetupNotificationDialog;

	// Token: 0x04001986 RID: 6534
	public Animator Animator;

	// Token: 0x04001988 RID: 6536
	public readonly CompanionServer.NotificationList _subscriptions = new CompanionServer.NotificationList();

	// Token: 0x04001989 RID: 6537
	public string _notificationTitle = "";

	// Token: 0x0400198A RID: 6538
	public string _notificationBody = "";

	// Token: 0x0400198B RID: 6539
	public float _lastSentTime;
}
