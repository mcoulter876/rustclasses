using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001AA RID: 426
public class CompoundBowWeapon : global::BowWeapon
{
	// Token: 0x06001DFE RID: 7678 RVA: 0x000BA63C File Offset: 0x000B883C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CompoundBowWeapon.OnRpcMessage", 0))
		{
			if (rpc == 618693016U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StringHoldStatus ");
				}
				using (TimeWarning.New("RPC_StringHoldStatus", 0))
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
							this.RPC_StringHoldStatus(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_StringHoldStatus", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000BA770 File Offset: 0x000B8970
	public void UpdateMovementPenalty(float delta)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		bool flag = false;
		if (base.isServer)
		{
			if (ownerPlayer == null)
			{
				return;
			}
			flag = (ownerPlayer.estimatedSpeed > 0.1f);
		}
		if (flag)
		{
			this.movementPenalty += delta * (1f / this.movementPenaltyRampUpTime);
		}
		else
		{
			this.movementPenalty -= delta * (1f / this.stringHoldDurationMax);
		}
		this.movementPenalty = Mathf.Clamp01(this.movementPenalty);
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000BA7F4 File Offset: 0x000B89F4
	public void UpdateConditionLoss()
	{
		if (this.stringHoldTimeStart != 0f && UnityEngine.Time.time - this.stringHoldTimeStart > this.conditionLossHeldDelay && this.GetStringBonusScale() > 0f)
		{
			global::Item ownerItem = base.GetOwnerItem();
			if (ownerItem == null)
			{
				return;
			}
			ownerItem.LoseCondition(this.conditionLossCheckTickRate * this.conditionLossPerSecondHeld);
		}
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000BA854 File Offset: 0x000B8A54
	public void ServerMovementCheck()
	{
		this.UpdateMovementPenalty(this.serverMovementCheckTickRate);
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000BA864 File Offset: 0x000B8A64
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (base.IsDisabled())
		{
			base.CancelInvoke(new Action(this.ServerMovementCheck));
			base.CancelInvoke(new Action(this.UpdateConditionLoss));
			return;
		}
		base.InvokeRepeating(new Action(this.ServerMovementCheck), 0f, this.serverMovementCheckTickRate);
		base.InvokeRepeating(new Action(this.UpdateConditionLoss), 0f, this.conditionLossCheckTickRate);
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000BA8E0 File Offset: 0x000B8AE0
	[global::BaseEntity.RPC_Server]
	public void RPC_StringHoldStatus(global::BaseEntity.RPCMessage msg)
	{
		if (msg.read.Bit())
		{
			this.stringHoldTimeStart = UnityEngine.Time.time;
			return;
		}
		this.stringHoldTimeStart = 0f;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000BA908 File Offset: 0x000B8B08
	public override void DidAttackServerside()
	{
		base.DidAttackServerside();
		this.stringHoldTimeStart = 0f;
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000BA91C File Offset: 0x000B8B1C
	public float GetLastPlayerMovementTime()
	{
		bool isServer = base.isServer;
		return 0f;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000BA92C File Offset: 0x000B8B2C
	public float GetStringBonusScale()
	{
		if (this.stringHoldTimeStart == 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.Clamp01((UnityEngine.Time.time - this.stringHoldTimeStart) / this.stringHoldDurationMax) - this.movementPenalty);
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000BA968 File Offset: 0x000B8B68
	public override float GetDamageScale(bool getMax = false)
	{
		float num = getMax ? 1f : this.GetStringBonusScale();
		return this.damageScale + this.stringBonusDamage * num;
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x000BA998 File Offset: 0x000B8B98
	public override float GetDistanceScale(bool getMax = false)
	{
		float num = getMax ? 1f : this.GetStringBonusScale();
		return this.distanceScale + this.stringBonusDistance * num;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000BA9C8 File Offset: 0x000B8BC8
	public override float GetProjectileVelocityScale(bool getMax = false)
	{
		float num = getMax ? 1f : this.GetStringBonusScale();
		return this.projectileVelocityScale + this.stringBonusVelocity * num;
	}

	// Token: 0x04000E98 RID: 3736
	public float stringHoldDurationMax = 3f;

	// Token: 0x04000E99 RID: 3737
	public float stringBonusDamage = 1f;

	// Token: 0x04000E9A RID: 3738
	public float stringBonusDistance = 0.5f;

	// Token: 0x04000E9B RID: 3739
	public float stringBonusVelocity = 1f;

	// Token: 0x04000E9C RID: 3740
	public float movementPenaltyRampUpTime = 0.5f;

	// Token: 0x04000E9D RID: 3741
	public float conditionLossPerSecondHeld = 1f;

	// Token: 0x04000E9E RID: 3742
	public float conditionLossHeldDelay = 3f;

	// Token: 0x04000E9F RID: 3743
	public global::SoundDefinition chargeUpSoundDef;

	// Token: 0x04000EA0 RID: 3744
	public global::SoundDefinition stringHeldSoundDef;

	// Token: 0x04000EA1 RID: 3745
	public global::SoundDefinition drawFinishSoundDef;

	// Token: 0x04000EA2 RID: 3746
	private global::Sound chargeUpSound;

	// Token: 0x04000EA3 RID: 3747
	private global::Sound stringHeldSound;

	// Token: 0x04000EA4 RID: 3748
	protected float movementPenalty;

	// Token: 0x04000EA5 RID: 3749
	internal float stringHoldTimeStart;

	// Token: 0x04000EA6 RID: 3750
	protected float conditionLossCheckTickRate = 0.5f;

	// Token: 0x04000EA7 RID: 3751
	protected float serverMovementCheckTickRate = 0.1f;
}
