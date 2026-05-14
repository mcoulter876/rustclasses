using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200026B RID: 619
public class PlayerHelicopterWithFlares : global::PlayerHelicopter, global::ICanFireHelicopterFlares
{
	// Token: 0x060028B8 RID: 10424 RVA: 0x00100D8C File Offset: 0x000FEF8C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerHelicopterWithFlares.OnRpcMessage", 0))
		{
			if (rpc == 4185921214U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenStorage ");
				}
				using (TimeWarning.New("RPC_OpenStorage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4185921214U, "RPC_OpenStorage", this, player, 6f))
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
							this.RPC_OpenStorage(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenStorage", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x060028B9 RID: 10425 RVA: 0x00100F40 File Offset: 0x000FF140
	public global::BaseEntity flareEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x060028BA RID: 10426 RVA: 0x00100F44 File Offset: 0x000FF144
	public global::HelicopterFlares FlaresInstance
	{
		get
		{
			return this.flaresInstance.Get(base.isServer);
		}
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x00100F58 File Offset: 0x000FF158
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.flareStoragePrefab.GetEntity().prefabID)
		{
			global::HelicopterFlares helicopterFlares = (global::HelicopterFlares)child;
			this.flaresInstance.Set(helicopterFlares);
			helicopterFlares.owner = this;
		}
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x00100FA0 File Offset: 0x000FF1A0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.helicopterFlares != null)
		{
			this.flaresInstance.uid = info.msg.helicopterFlares.flareStorageID;
		}
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x00100FD4 File Offset: 0x000FF1D4
	public global::HelicopterFlares GetFlares()
	{
		global::HelicopterFlares helicopterFlares = this.flaresInstance.Get(base.isServer);
		if (helicopterFlares.IsValid())
		{
			return helicopterFlares;
		}
		return null;
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x00101000 File Offset: 0x000FF200
	public void FireFlares()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x00101008 File Offset: 0x000FF208
	public void FlareFireFailed(global::BasePlayer player)
	{
		if (this.timeSinceFailedFlareRPC <= 1f)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("ClientFlareFireFailed", player));
		this.timeSinceFailedFlareRPC = 0f;
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x00101040 File Offset: 0x000FF240
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.helicopterFlares = Facepunch.Pool.Get<ProtoBuf.HelicopterFlares>();
		info.msg.helicopterFlares.flareStorageID = this.flaresInstance.uid;
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x00101074 File Offset: 0x000FF274
	public override void PilotInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PilotInput(inputState, player);
		if (base.IsOn() && inputState.WasJustPressed(global::BUTTON.FIRE_SECONDARY) && !this.GetFlares().TryFireFlare())
		{
			this.FlareFireFailed(player);
		}
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x001010A8 File Offset: 0x000FF2A8
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot && this.flaresInstance.IsValid(base.isServer))
		{
			this.flaresInstance.Get(base.isServer).DropItems(null);
		}
		base.DoServerDestroy();
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x001010E4 File Offset: 0x000FF2E4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	public void RPC_OpenStorage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (base.IsOn())
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (player.isMounted)
		{
			return;
		}
		if (base.IsSafe() && player != this.creatorEntity)
		{
			return;
		}
		global::StorageContainer flares = this.GetFlares();
		if (flares == null)
		{
			return;
		}
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && driver != player)
		{
			return;
		}
		flares.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x00101164 File Offset: 0x000FF364
	public override bool AdminFixUp(int tier)
	{
		if (!base.AdminFixUp(tier))
		{
			return false;
		}
		global::HelicopterFlares flares = this.GetFlares();
		if (flares != null)
		{
			flares.RefillFlares();
		}
		return true;
	}

	// Token: 0x0400164F RID: 5711
	[Header("Helicopter Flares")]
	[SerializeField]
	private global::GameObjectRef flareStoragePrefab;

	// Token: 0x04001650 RID: 5712
	[SerializeField]
	private Renderer flareLightOff;

	// Token: 0x04001651 RID: 5713
	[SerializeField]
	private Renderer flareLightRed;

	// Token: 0x04001652 RID: 5714
	[SerializeField]
	private Renderer flareLightGreen;

	// Token: 0x04001653 RID: 5715
	public global::EntityRef<global::HelicopterFlares> flaresInstance;

	// Token: 0x04001654 RID: 5716
	private TimeSince timeSinceFailedFlareRPC;
}
