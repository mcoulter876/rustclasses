using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001AC RID: 428
public class ConfettiCannon : global::DecayEntity, global::IIgniteable
{
	// Token: 0x06001E2B RID: 7723 RVA: 0x000BBE8C File Offset: 0x000BA08C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ConfettiCannon.OnRpcMessage", 0))
		{
			if (rpc == 2995985310U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Blast ");
				}
				using (TimeWarning.New("Blast", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2995985310U, "Blast", this, player, 3f))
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
							this.Blast(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Blast", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x000BC040 File Offset: 0x000BA240
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void Blast(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsBusy())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		if (this.blastAction == null)
		{
			this.blastAction = new Action(this.TriggerBlast);
		}
		if (this.clearBusy == null)
		{
			this.clearBusy = new Action(this.ClearBusy);
		}
		base.Invoke(this.blastAction, this.InitialBlastDelay);
		base.Invoke(this.clearBusy, this.InitialBlastDelay + this.BlastCooldown);
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x000BC0D0 File Offset: 0x000BA2D0
	private void TriggerBlast()
	{
		if (this.ConfettiPrefab.isValid && this.ConfettiPrefabSpawnPoint != null)
		{
			global::Effect.server.Run(this.ConfettiPrefab.resourcePath, this.ConfettiPrefabSpawnPoint.position, this.ConfettiPrefabSpawnPoint.forward, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		base.Hurt(this.DamagePerBlast, Rust.DamageType.Generic, null, false);
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x000BC13C File Offset: 0x000BA33C
	private void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06001E2F RID: 7727 RVA: 0x000BC14C File Offset: 0x000BA34C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.ClearBusy();
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x000BC15C File Offset: 0x000BA35C
	public void Ignite(Vector3 fromPos)
	{
		this.Blast(default(global::BaseEntity.RPCMessage));
	}

	// Token: 0x06001E31 RID: 7729 RVA: 0x000BC178 File Offset: 0x000BA378
	public bool CanIgnite()
	{
		return !base.IsBusy();
	}

	// Token: 0x06001E32 RID: 7730 RVA: 0x000BC184 File Offset: 0x000BA384
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (!base.isServer)
		{
			return;
		}
		if (info.damageTypes.Has(Rust.DamageType.Heat))
		{
			this.Blast(default(global::BaseEntity.RPCMessage));
		}
	}

	// Token: 0x04000EB7 RID: 3767
	public float InitialBlastDelay = 1f;

	// Token: 0x04000EB8 RID: 3768
	public float BlastCooldown = 3f;

	// Token: 0x04000EB9 RID: 3769
	public global::GameObjectRef ConfettiPrefab;

	// Token: 0x04000EBA RID: 3770
	public Transform ConfettiPrefabSpawnPoint;

	// Token: 0x04000EBB RID: 3771
	public const global::BaseEntity.Flags Ignited = global::BaseEntity.Flags.OnFire;

	// Token: 0x04000EBC RID: 3772
	public float DamagePerBlast = 3f;

	// Token: 0x04000EBD RID: 3773
	private Action blastAction;

	// Token: 0x04000EBE RID: 3774
	private Action clearBusy;
}
