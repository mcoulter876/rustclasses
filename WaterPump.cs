using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000822 RID: 2082
public class WaterPump : global::LiquidContainer
{
	// Token: 0x06004892 RID: 18578 RVA: 0x001AAFB0 File Offset: 0x001A91B0
	public override int ConsumptionAmount()
	{
		return this.PowerConsumption;
	}

	// Token: 0x06004893 RID: 18579 RVA: 0x001AAFB8 File Offset: 0x001A91B8
	public void CreateWater()
	{
		if (this.IsFull())
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::WaterResource.SV_GetAtPoint(this.WaterResourceLocation.position);
		if (itemDefinition != null)
		{
			if (Interface.CallHook("OnWaterCollect", this, itemDefinition) != null)
			{
				return;
			}
			base.inventory.AddItem(itemDefinition, this.AmountPerPump, 0UL, global::ItemContainer.LimitStack.Existing);
			base.UpdateOnFlag();
		}
	}

	// Token: 0x06004894 RID: 18580 RVA: 0x001AB014 File Offset: 0x001A9214
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool flag = next.HasFlag(global::BaseEntity.Flags.Reserved8);
		if (base.isServer && old.HasFlag(global::BaseEntity.Flags.Reserved8) != flag)
		{
			if (this.createWaterAction == null)
			{
				this.createWaterAction = new Action(this.CreateWater);
			}
			if (flag)
			{
				if (!base.IsInvoking(this.createWaterAction))
				{
					base.InvokeRandomized(this.createWaterAction, this.PumpInterval, this.PumpInterval, this.PumpInterval * 0.1f);
				}
			}
			else if (base.IsInvoking(this.createWaterAction))
			{
				base.CancelInvoke(this.createWaterAction);
			}
			if (flag)
			{
				base.MarkDirtyForceUpdateOutputs();
			}
		}
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x001AB0D8 File Offset: 0x001A92D8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return Mathf.Clamp(base.GetLiquidCount(), 0, this.maxOutputFlow);
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x001AB0EC File Offset: 0x001A92EC
	public bool IsFull()
	{
		return base.inventory.itemList.Count != 0 && base.inventory.itemList[0].amount >= base.inventory.maxStackSize;
	}

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x06004897 RID: 18583 RVA: 0x001AB128 File Offset: 0x001A9328
	public override bool IsGravitySource
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004898 RID: 18584 RVA: 0x001AB12C File Offset: 0x001A932C
	public override void UpdateOutputs()
	{
		this.ensureOutputsUpdated = true;
		base.UpdateOutputs();
	}

	// Token: 0x040034F1 RID: 13553
	public Transform WaterResourceLocation;

	// Token: 0x040034F2 RID: 13554
	public float PumpInterval = 20f;

	// Token: 0x040034F3 RID: 13555
	public int AmountPerPump = 30;

	// Token: 0x040034F4 RID: 13556
	public int PowerConsumption = 5;

	// Token: 0x040034F5 RID: 13557
	private Action createWaterAction;
}
