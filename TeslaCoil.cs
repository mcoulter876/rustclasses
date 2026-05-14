using System;
using System.Linq;
using Rust;
using UnityEngine;

// Token: 0x0200037B RID: 891
public class TeslaCoil : global::IOEntity
{
	// Token: 0x0600352F RID: 13615 RVA: 0x001527B0 File Offset: 0x001509B0
	public override int ConsumptionAmount()
	{
		return Mathf.CeilToInt(this.maxDamageOutput / this.powerToDamageRatio);
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x001527C4 File Offset: 0x001509C4
	public override int DesiredPower(int inputIndex = 0)
	{
		if (!this.CanDischarge())
		{
			return 0;
		}
		return Mathf.Clamp(this.currentEnergy, 0, this.ConsumptionAmount());
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x001527E4 File Offset: 0x001509E4
	public bool CanDischarge()
	{
		return base.healthFraction >= 0.1f;
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x001527F8 File Offset: 0x001509F8
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		base.UpdateFromInput(inputAmount, inputSlot);
		if (inputAmount > 0 && this.CanDischarge())
		{
			float num = Time.time - this.lastDischargeTime;
			if (num < 0f)
			{
				num = 0f;
			}
			float time = Mathf.Min(this.dischargeTickRate - num, this.dischargeTickRate);
			base.InvokeRepeating(new Action(this.Discharge), time, this.dischargeTickRate);
			base.SetFlag(global::BaseEntity.Flags.Reserved1, inputAmount < this.powerForHeavyShorting, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, inputAmount >= this.powerForHeavyShorting, false, false);
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			return;
		}
		base.CancelInvoke(new Action(this.Discharge));
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x001528DC File Offset: 0x00150ADC
	public void Discharge()
	{
		float damageAmount = Mathf.Clamp((float)this.currentEnergy * this.powerToDamageRatio, 0f, this.maxDamageOutput) * this.dischargeTickRate;
		this.lastDischargeTime = Time.time;
		if (this.targetTrigger.entityContents != null)
		{
			global::BaseEntity[] array = this.targetTrigger.entityContents.ToArray<global::BaseEntity>();
			if (array != null)
			{
				global::BaseEntity[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					global::BaseCombatEntity component = array2[i].GetComponent<global::BaseCombatEntity>();
					if (component && component.IsVisible(this.damageEyes.transform.position, component.CenterPoint(), float.PositiveInfinity))
					{
						component.OnAttacked(new global::HitInfo(this, component, Rust.DamageType.ElectricShock, damageAmount));
					}
				}
			}
		}
		float amount = this.dischargeTickRate / this.maxDischargeSelfDamageSeconds * this.MaxHealth();
		base.Hurt(amount, Rust.DamageType.ElectricShock, this, false);
		if (!this.CanDischarge())
		{
			this.SendChangedToRoot(true);
		}
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x001529CC File Offset: 0x00150BCC
	public override void OnRepair()
	{
		base.OnRepair();
		if (this.CanDischarge())
		{
			this.SendChangedToRoot(true);
		}
	}

	// Token: 0x04001FB4 RID: 8116
	public global::TargetTrigger targetTrigger;

	// Token: 0x04001FB5 RID: 8117
	public global::TriggerMovement movementTrigger;

	// Token: 0x04001FB6 RID: 8118
	public float powerToDamageRatio = 2f;

	// Token: 0x04001FB7 RID: 8119
	public float dischargeTickRate = 0.25f;

	// Token: 0x04001FB8 RID: 8120
	public float maxDischargeSelfDamageSeconds = 120f;

	// Token: 0x04001FB9 RID: 8121
	public float maxDamageOutput = 35f;

	// Token: 0x04001FBA RID: 8122
	public Transform damageEyes;

	// Token: 0x04001FBB RID: 8123
	public const global::BaseEntity.Flags Flag_WeakShorting = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001FBC RID: 8124
	public const global::BaseEntity.Flags Flag_StrongShorting = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001FBD RID: 8125
	public int powerForHeavyShorting = 10;

	// Token: 0x04001FBE RID: 8126
	private float lastDischargeTime;
}
