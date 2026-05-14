using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000374 RID: 884
public class Igniter : global::IOEntity
{
	// Token: 0x06003510 RID: 13584 RVA: 0x00151C7C File Offset: 0x0014FE7C
	public override int ConsumptionAmount()
	{
		return this.PowerConsumption;
	}

	// Token: 0x06003511 RID: 13585 RVA: 0x00151C84 File Offset: 0x0014FE84
	public bool CanIgnite()
	{
		return base.healthFraction >= 0.1f;
	}

	// Token: 0x06003512 RID: 13586 RVA: 0x00151C98 File Offset: 0x0014FE98
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		base.UpdateFromInput(inputAmount, inputSlot);
		if (inputAmount > 0 && this.CanIgnite())
		{
			base.InvokeRepeating(new Action(this.IgniteInRange), this.IgniteStartDelay, this.IgniteFrequency);
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			return;
		}
		if (base.IsInvoking(new Action(this.IgniteInRange)))
		{
			base.CancelInvoke(new Action(this.IgniteInRange));
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06003513 RID: 13587 RVA: 0x00151D14 File Offset: 0x0014FF14
	private void IgniteInRange()
	{
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.LineOfSightEyes.position, this.IgniteRange, list, 1237019409, QueryTriggerInteraction.Collide);
		int num = 0;
		foreach (global::BaseEntity baseEntity in list)
		{
			if (!baseEntity.HasFlag(global::BaseEntity.Flags.On) && baseEntity.IsVisible(this.LineOfSightEyes.position, float.PositiveInfinity))
			{
				if (baseEntity.isServer && baseEntity is global::BaseOven)
				{
					(baseEntity as global::BaseOven).StartCooking();
					if (baseEntity.HasFlag(global::BaseEntity.Flags.On))
					{
						num++;
					}
				}
				else if (baseEntity.isServer)
				{
					global::IIgniteable igniteable = baseEntity as global::IIgniteable;
					if (igniteable != null && igniteable.CanIgnite())
					{
						igniteable.Ignite(base.transform.position);
						num++;
					}
				}
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		base.Hurt(this.SelfDamagePerIgnite, Rust.DamageType.ElectricShock, this, false);
		if (!this.CanIgnite())
		{
			this.SendChangedToRoot(true);
		}
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x00151E2C File Offset: 0x0015002C
	public override int DesiredPower(int inputIndex = 0)
	{
		if (!this.CanIgnite())
		{
			return 0;
		}
		return base.DesiredPower(inputIndex);
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x00151E40 File Offset: 0x00150040
	public override void OnRepair()
	{
		base.OnRepair();
		if (this.CanIgnite())
		{
			this.SendChangedToRoot(true);
		}
	}

	// Token: 0x04001F95 RID: 8085
	public float IgniteRange = 5f;

	// Token: 0x04001F96 RID: 8086
	public float IgniteFrequency = 1f;

	// Token: 0x04001F97 RID: 8087
	public float IgniteStartDelay;

	// Token: 0x04001F98 RID: 8088
	public Transform LineOfSightEyes;

	// Token: 0x04001F99 RID: 8089
	public float SelfDamagePerIgnite = 0.5f;

	// Token: 0x04001F9A RID: 8090
	public int PowerConsumption = 2;
}
