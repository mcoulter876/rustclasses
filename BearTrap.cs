using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000158 RID: 344
public class BearTrap : global::BaseTrap
{
	// Token: 0x06001A58 RID: 6744 RVA: 0x0009E068 File Offset: 0x0009C268
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BearTrap.OnRpcMessage", 0))
		{
			if (rpc == 547827602U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Arm ");
				}
				using (TimeWarning.New("RPC_Arm", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(547827602U, "RPC_Arm", this, player, 3f, false))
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
							this.RPC_Arm(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Arm", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x0009E21C File Offset: 0x0009C41C
	public bool Armed()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x0009E228 File Offset: 0x0009C428
	public override void InitShared()
	{
		this.animator = base.GetComponent<Animator>();
		base.InitShared();
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x0009E23C File Offset: 0x0009C43C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && player.CanBuild();
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x0009E250 File Offset: 0x0009C450
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.Armed())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemIsArmed, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x0009E284 File Offset: 0x0009C484
	public override void ServerInit()
	{
		base.ServerInit();
		this.Arm();
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x0009E294 File Offset: 0x0009C494
	public override void Arm()
	{
		base.Arm();
		this.RadialResetCorpses(120f);
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x0009E2A8 File Offset: 0x0009C4A8
	public void Fire()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x0009E2BC File Offset: 0x0009C4BC
	public override void ObjectEntered(GameObject obj)
	{
		if (!this.Armed())
		{
			return;
		}
		if (Interface.CallHook("OnTrapTrigger", this, obj) != null)
		{
			return;
		}
		this.hurtTarget = obj;
		base.Invoke(new Action(this.DelayedFire), 0.05f);
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x0009E2F8 File Offset: 0x0009C4F8
	public void DelayedFire()
	{
		if (this.hurtTarget)
		{
			global::BaseEntity baseEntity = this.hurtTarget.ToBaseEntity(false);
			if (baseEntity != null)
			{
				global::HitInfo hitInfo = new global::HitInfo(this, baseEntity, Rust.DamageType.Bite, 50f, base.transform.position);
				hitInfo.damageTypes.Add(Rust.DamageType.Stab, 30f);
				baseEntity.OnAttacked(hitInfo);
			}
			this.hurtTarget = null;
		}
		this.RadialResetCorpses(1800f);
		this.Fire();
		base.Hurt(25f);
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x0009E380 File Offset: 0x0009C580
	public void RadialResetCorpses(float duration)
	{
		List<global::BaseCorpse> list = Facepunch.Pool.Get<List<global::BaseCorpse>>();
		global::Vis.Entities<global::BaseCorpse>(base.transform.position, 5f, list, 512, QueryTriggerInteraction.Collide);
		foreach (global::BaseCorpse baseCorpse in list)
		{
			baseCorpse.ResetRemovalTime(duration);
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseCorpse>(ref list);
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x0009E3F8 File Offset: 0x0009C5F8
	public override void OnAttacked(global::HitInfo info)
	{
		float num = info.damageTypes.Total();
		if ((info.damageTypes.IsMeleeType() && num > 20f) || num > 30f)
		{
			this.Fire();
		}
		base.OnAttacked(info);
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x0009E43C File Offset: 0x0009C63C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_Arm(global::BaseEntity.RPCMessage rpc)
	{
		if (this.Armed())
		{
			return;
		}
		if (Interface.CallHook("OnTrapArm", this, rpc.player) != null)
		{
			return;
		}
		this.Arm();
	}

	// Token: 0x06001A65 RID: 6757 RVA: 0x0009E464 File Offset: 0x0009C664
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (!base.isServer && this.animator.isInitialized)
		{
			this.animator.SetBool("armed", this.Armed());
		}
	}

	// Token: 0x04000B33 RID: 2867
	protected Animator animator;

	// Token: 0x04000B34 RID: 2868
	private GameObject hurtTarget;
}
