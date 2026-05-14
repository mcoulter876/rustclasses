using System;
using System.Runtime.CompilerServices;
using CompanionServer;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000079 RID: 121
public abstract class AppIOEntity : global::IOEntity
{
	// Token: 0x06000E71 RID: 3697 RVA: 0x0004BC74 File Offset: 0x00049E74
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AppIOEntity.OnRpcMessage", 0))
		{
			if (rpc == 3018927126U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PairWithApp ");
				}
				using (TimeWarning.New("PairWithApp", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3018927126U, "PairWithApp", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3018927126U, "PairWithApp", this, player, 3f))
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
							this.PairWithApp(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in PairWithApp", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x06000E72 RID: 3698
	public abstract AppEntityType Type { get; }

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0004BE44 File Offset: 0x0004A044
	// (set) Token: 0x06000E74 RID: 3700 RVA: 0x0004BE48 File Offset: 0x0004A048
	public virtual bool Value
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x0004BE4C File Offset: 0x0004A04C
	protected void BroadcastValueChange()
	{
		if (!this.IsValid())
		{
			return;
		}
		CompanionServer.EntityTarget target = this.GetTarget();
		AppBroadcast appBroadcast = Facepunch.Pool.Get<AppBroadcast>();
		appBroadcast.entityChanged = Facepunch.Pool.Get<AppEntityChanged>();
		appBroadcast.entityChanged.entityId = this.net.ID;
		appBroadcast.entityChanged.payload = Facepunch.Pool.Get<AppEntityPayload>();
		this.FillEntityPayload(appBroadcast.entityChanged.payload);
		CompanionServer.Server.Broadcast(target, appBroadcast);
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x0004BEB8 File Offset: 0x0004A0B8
	internal virtual void FillEntityPayload(AppEntityPayload payload)
	{
		payload.value = this.Value;
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0004BEC8 File Offset: 0x0004A0C8
	public override global::BuildingPrivlidge GetBuildingPrivilege()
	{
		if (UnityEngine.Time.realtimeSinceStartup - this._cacheTime > 5f)
		{
			this._cache = base.GetBuildingPrivilege();
			this._cacheTime = UnityEngine.Time.realtimeSinceStartup;
		}
		return this._cache;
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x0004BEFC File Offset: 0x0004A0FC
	public CompanionServer.EntityTarget GetTarget()
	{
		return new CompanionServer.EntityTarget(this.net.ID);
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x0004BF10 File Offset: 0x0004A110
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void PairWithApp(global::BaseEntity.RPCMessage msg)
	{
		global::AppIOEntity.<PairWithApp>d__12 <PairWithApp>d__;
		<PairWithApp>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<PairWithApp>d__.<>4__this = this;
		<PairWithApp>d__.msg = msg;
		<PairWithApp>d__.<>1__state = -1;
		<PairWithApp>d__.<>t__builder.Start<global::AppIOEntity.<PairWithApp>d__12>(ref <PairWithApp>d__);
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0004BF50 File Offset: 0x0004A150
	protected virtual void OnPairedWithPlayer(global::BasePlayer player)
	{
	}

	// Token: 0x040002A4 RID: 676
	private float _cacheTime;

	// Token: 0x040002A5 RID: 677
	private global::BuildingPrivlidge _cache;
}
