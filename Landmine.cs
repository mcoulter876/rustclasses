using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000229 RID: 553
public class Landmine : global::BaseTrap
{
	// Token: 0x0600248E RID: 9358 RVA: 0x000E36B4 File Offset: 0x000E18B4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Landmine.OnRpcMessage", 0))
		{
			if (rpc == 1552281787U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Disarm ");
				}
				using (TimeWarning.New("RPC_Disarm", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1552281787U, "RPC_Disarm", this, player, 3f, false))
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
							this.RPC_Disarm(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Disarm", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600248F RID: 9359 RVA: 0x000E3868 File Offset: 0x000E1A68
	public bool Triggered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Open);
	}

	// Token: 0x06002490 RID: 9360 RVA: 0x000E3874 File Offset: 0x000E1A74
	public bool Armed()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06002491 RID: 9361 RVA: 0x000E3880 File Offset: 0x000E1A80
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.landmine = Facepunch.Pool.Get<ProtoBuf.Landmine>();
			info.msg.landmine.triggeredID = this.triggerPlayerID;
		}
	}

	// Token: 0x06002492 RID: 9362 RVA: 0x000E38B8 File Offset: 0x000E1AB8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (!info.fromDisk && info.msg.landmine != null)
		{
			this.triggerPlayerID = info.msg.landmine.triggeredID;
		}
	}

	// Token: 0x06002493 RID: 9363 RVA: 0x000E38EC File Offset: 0x000E1AEC
	public override void ServerInit()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.Invoke(new Action(this.Arm), 1.5f);
		base.ServerInit();
	}

	// Token: 0x06002494 RID: 9364 RVA: 0x000E3918 File Offset: 0x000E1B18
	public override void ObjectEntered(GameObject obj)
	{
		if (base.isClient)
		{
			return;
		}
		if (!this.Armed())
		{
			base.CancelInvoke(new Action(this.Arm));
			this.blocked = true;
			return;
		}
		if (Interface.CallHook("OnTrapTrigger", this, obj) != null)
		{
			return;
		}
		global::BasePlayer ply = obj.ToBaseEntity(false) as global::BasePlayer;
		this.Trigger(ply);
	}

	// Token: 0x06002495 RID: 9365 RVA: 0x000E3978 File Offset: 0x000E1B78
	public void Trigger(global::BasePlayer ply = null)
	{
		if (ply != null)
		{
			this.triggerPlayerID = ply.userID;
		}
		base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002496 RID: 9366 RVA: 0x000E39A8 File Offset: 0x000E1BA8
	public override void OnEmpty()
	{
		if (this.blocked)
		{
			this.Arm();
			this.blocked = false;
			return;
		}
		if (this.Triggered())
		{
			base.Invoke(new Action(this.TryExplode), 0.05f);
		}
	}

	// Token: 0x06002497 RID: 9367 RVA: 0x000E39E0 File Offset: 0x000E1BE0
	public virtual void Explode()
	{
		base.health = float.PositiveInfinity;
		global::Effect.server.Run(this.explosionEffect.resourcePath, base.PivotPoint(), base.transform.up, null, true, null, 0, global::Effect.Type.Generic);
		global::DamageUtil.RadiusDamage(this, base.LookupPrefab(), base.CenterPoint(), this.minExplosionRadius, this.explosionRadius, this.damageTypes, 2263296, true, false, false, false, null, false, true);
		global::SeismicSensor.Notify(base.CenterPoint(), this.vibrationLevel);
		if (base.IsDestroyed)
		{
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002498 RID: 9368 RVA: 0x000E3A70 File Offset: 0x000E1C70
	public override void OnDied(global::HitInfo info)
	{
		base.Invoke(new Action(this.Explode), UnityEngine.Random.Range(0.1f, 0.3f));
	}

	// Token: 0x06002499 RID: 9369 RVA: 0x000E3A94 File Offset: 0x000E1C94
	private void OnGroundMissing()
	{
		this.Explode();
	}

	// Token: 0x0600249A RID: 9370 RVA: 0x000E3A9C File Offset: 0x000E1C9C
	private void TryExplode()
	{
		if (this.Armed())
		{
			this.Explode();
		}
	}

	// Token: 0x0600249B RID: 9371 RVA: 0x000E3AAC File Offset: 0x000E1CAC
	public override void Arm()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600249C RID: 9372 RVA: 0x000E3AC0 File Offset: 0x000E1CC0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Disarm(global::BaseEntity.RPCMessage rpc)
	{
		if (rpc.player.userID == this.triggerPlayerID)
		{
			return;
		}
		if (this.Armed())
		{
			if (Interface.CallHook("OnTrapDisarm", this, rpc.player) != null)
			{
				return;
			}
			if (this.Triggered())
			{
				if (UnityEngine.Random.Range(0, 100) < 15)
				{
					base.Invoke(new Action(this.TryExplode), 0.05f);
					return;
				}
				base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
				rpc.player.GiveItem(global::ItemManager.CreateByName("trap.landmine", 1, 0UL), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
				base.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
		}
	}

	// Token: 0x04001309 RID: 4873
	public global::GameObjectRef explosionEffect;

	// Token: 0x0400130A RID: 4874
	public global::GameObjectRef triggeredEffect;

	// Token: 0x0400130B RID: 4875
	public float minExplosionRadius;

	// Token: 0x0400130C RID: 4876
	public float explosionRadius;

	// Token: 0x0400130D RID: 4877
	public int vibrationLevel = 1;

	// Token: 0x0400130E RID: 4878
	public bool blocked;

	// Token: 0x0400130F RID: 4879
	private ulong triggerPlayerID;

	// Token: 0x04001310 RID: 4880
	public List<Rust.DamageTypeEntry> damageTypes = new List<Rust.DamageTypeEntry>();
}
