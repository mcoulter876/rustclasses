using System;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000282 RID: 642
public class ReactiveTarget : global::Signage
{
	// Token: 0x060029D6 RID: 10710 RVA: 0x001086F0 File Offset: 0x001068F0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ReactiveTarget.OnRpcMessage", 0))
		{
			if (rpc == 1798082523U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Lower ");
				}
				using (TimeWarning.New("RPC_Lower", 0))
				{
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
							this.RPC_Lower(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Lower", true);
					}
				}
				return true;
			}
			if (rpc == 2169477377U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Reset ");
				}
				using (TimeWarning.New("RPC_Reset", 0))
				{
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
							this.RPC_Reset(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Reset", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060029D7 RID: 10711 RVA: 0x0010896C File Offset: 0x00106B6C
	public override bool CanUpdateSign(global::BasePlayer player)
	{
		return this.isPaintableTarget && base.CanUpdateSign(player);
	}

	// Token: 0x060029D8 RID: 10712 RVA: 0x00108980 File Offset: 0x00106B80
	public void SetCollidersUpright()
	{
		this.movableColliderRoot.localEulerAngles = Vector3.zero;
		if (this.movablePlayerForceTrigger != null)
		{
			this.movablePlayerForceTrigger.SetActive(false);
		}
	}

	// Token: 0x060029D9 RID: 10713 RVA: 0x001089AC File Offset: 0x00106BAC
	public void SetCollidersKnockedDown()
	{
		this.movableColliderRoot.localEulerAngles = this.movableColliderKnockedDownAngle;
		if (this.movablePlayerForceTrigger != null)
		{
			this.movablePlayerForceTrigger.SetActive(true);
		}
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x001089DC File Offset: 0x00106BDC
	public void OnHitShared(global::HitInfo info)
	{
		if (this.IsKnockedDown() || this.IsLowered())
		{
			return;
		}
		bool flag = info.HitBone == global::StringPool.Get(this.mainBoneCollider);
		bool flag2 = info.HitBone == global::StringPool.Get(this.bullseyeBoneCollider);
		if (!flag && !flag2)
		{
			return;
		}
		if (base.isServer)
		{
			float num = info.damageTypes.Total();
			if (flag2)
			{
				num *= 2f;
				global::Effect.server.Run(this.bullseyeEffect.resourcePath, this, global::StringPool.Get(this.bullseyeBoneCollider), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
			this.knockdownHealth -= num;
			if (this.knockdownHealth <= 0f)
			{
				global::Effect.server.Run(this.knockdownEffect.resourcePath, this, global::StringPool.Get(this.bullseyeBoneCollider), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
				base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
				this.QueueReset();
				this.SendPowerBurst();
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			else
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("HitEffect"), info.Initiator.net.ID);
			}
			base.Hurt(1f, Rust.DamageType.Suicide, info.Initiator, false);
		}
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x00108B20 File Offset: 0x00106D20
	public bool IsKnockedDown()
	{
		return this.IsLowered() && base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x00108B38 File Offset: 0x00106D38
	public bool IsLowered()
	{
		return !base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x00108B44 File Offset: 0x00106D44
	public override void OnAttacked(global::HitInfo info)
	{
		this.OnHitShared(info);
		base.OnAttacked(info);
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x00108B54 File Offset: 0x00106D54
	public bool CanToggle()
	{
		float num = (this.inputAmountReset > 0) ? 0.25f : 1f;
		return UnityEngine.Time.time > this.lastToggleTime + num;
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x00108B8C File Offset: 0x00106D8C
	public bool CanLower()
	{
		return this.inputAmountLower > this.inputAmountReset || this.inputAmountReset == 0;
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x00108BA8 File Offset: 0x00106DA8
	public bool CanReset()
	{
		return this.inputAmountReset > this.inputAmountLower || this.inputAmountLower == 0;
	}

	// Token: 0x060029E1 RID: 10721 RVA: 0x00108BC4 File Offset: 0x00106DC4
	public void QueueReset()
	{
		float time = (this.inputAmountReset > 0) ? 0.25f : 6f;
		base.Invoke(new Action(this.ResetTarget), time);
	}

	// Token: 0x060029E2 RID: 10722 RVA: 0x00108BFC File Offset: 0x00106DFC
	public void ResetTarget()
	{
		if (!this.IsLowered() || !this.CanToggle() || !this.CanReset())
		{
			return;
		}
		base.CancelInvoke(new Action(this.ResetTarget));
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		this.knockdownHealth = 100f;
		this.SendPowerBurst();
		Interface.CallHook("OnReactiveTargetReset", this);
	}

	// Token: 0x060029E3 RID: 10723 RVA: 0x00108C6C File Offset: 0x00106E6C
	private void LowerTarget()
	{
		if (this.IsKnockedDown() || !this.CanToggle() || !this.CanLower())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.SendPowerBurst();
	}

	// Token: 0x060029E4 RID: 10724 RVA: 0x00108C98 File Offset: 0x00106E98
	private void SendPowerBurst()
	{
		this.lastToggleTime = UnityEngine.Time.time;
		base.MarkDirtyForceUpdateOutputs();
		base.Invoke(new Action(base.MarkDirtyForceUpdateOutputs), this.activationPowerTime * 1.01f);
	}

	// Token: 0x060029E5 RID: 10725 RVA: 0x00108CCC File Offset: 0x00106ECC
	public override int ConsumptionAmount()
	{
		return 1;
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x00108CD0 File Offset: 0x00106ED0
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x00108CD4 File Offset: 0x00106ED4
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateFromInput(inputAmount, inputSlot);
			return;
		}
		if (inputSlot == 1)
		{
			this.inputAmountReset = inputAmount;
			if (inputAmount > 0)
			{
				this.ResetTarget();
				return;
			}
		}
		else if (inputSlot == 2)
		{
			this.inputAmountLower = inputAmount;
			if (inputAmount > 0)
			{
				this.LowerTarget();
			}
		}
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x00108D10 File Offset: 0x00106F10
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (this.IsLowered())
		{
			if (this.IsPowered())
			{
				return base.GetPassthroughAmount(0);
			}
			if (this.IsKnockedDown() && UnityEngine.Time.time < this.lastToggleTime + this.activationPowerTime)
			{
				return this.activationPowerAmount;
			}
		}
		return 0;
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x00108D50 File Offset: 0x00106F50
	[global::BaseEntity.RPC_Server]
	public void RPC_Reset(global::BaseEntity.RPCMessage msg)
	{
		this.ResetTarget();
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x00108D58 File Offset: 0x00106F58
	[global::BaseEntity.RPC_Server]
	public void RPC_Lower(global::BaseEntity.RPCMessage msg)
	{
		this.LowerTarget();
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x00108D60 File Offset: 0x00106F60
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (!next.HasFlag(global::BaseEntity.Flags.On))
		{
			this.SetCollidersKnockedDown();
			return;
		}
		this.SetCollidersUpright();
	}

	// Token: 0x040016EC RID: 5868
	[Header("Reactive Target")]
	public Animator myAnimator;

	// Token: 0x040016ED RID: 5869
	public global::GameObjectRef bullseyeEffect;

	// Token: 0x040016EE RID: 5870
	public global::GameObjectRef knockdownEffect;

	// Token: 0x040016EF RID: 5871
	public float activationPowerTime = 0.5f;

	// Token: 0x040016F0 RID: 5872
	public int activationPowerAmount = 1;

	// Token: 0x040016F1 RID: 5873
	public string mainBoneCollider = "target_collider";

	// Token: 0x040016F2 RID: 5874
	public string bullseyeBoneCollider = "target_collider_bullseye";

	// Token: 0x040016F3 RID: 5875
	public bool isPaintableTarget;

	// Token: 0x040016F4 RID: 5876
	public Transform movableColliderRoot;

	// Token: 0x040016F5 RID: 5877
	public Vector3 movableColliderKnockedDownAngle = new Vector3(-55f, 0f, 0f);

	// Token: 0x040016F6 RID: 5878
	public GameObject movablePlayerForceTrigger;

	// Token: 0x040016F7 RID: 5879
	private float lastToggleTime = float.NegativeInfinity;

	// Token: 0x040016F8 RID: 5880
	public const global::BaseEntity.Flags Flag_KnockedDown = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040016F9 RID: 5881
	public float knockdownHealth = 100f;

	// Token: 0x040016FA RID: 5882
	private int inputAmountReset;

	// Token: 0x040016FB RID: 5883
	private int inputAmountLower;
}
