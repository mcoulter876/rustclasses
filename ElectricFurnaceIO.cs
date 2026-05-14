using System;

// Token: 0x02000A15 RID: 2581
public class ElectricFurnaceIO : global::IOEntity, global::IIndustrialStorage
{
	// Token: 0x0600524E RID: 21070 RVA: 0x001D887C File Offset: 0x001D6A7C
	public override int ConsumptionAmount()
	{
		return this.PowerConsumption;
	}

	// Token: 0x0600524F RID: 21071 RVA: 0x001D8884 File Offset: 0x001D6A84
	public override int DesiredPower(int inputIndex = 0)
	{
		if (base.GetParentEntity() == null)
		{
			return 0;
		}
		if (!base.GetParentEntity().IsOn())
		{
			return 0;
		}
		return this.PowerConsumption;
	}

	// Token: 0x06005250 RID: 21072 RVA: 0x001D88AC File Offset: 0x001D6AAC
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		global::ElectricOven parentOven = this.GetParentOven();
		if (parentOven == null)
		{
			return;
		}
		if (inputAmount > 0)
		{
			parentOven.StartCooking();
			return;
		}
		parentOven.StopCooking();
	}

	// Token: 0x06005251 RID: 21073 RVA: 0x001D88E4 File Offset: 0x001D6AE4
	private global::ElectricOven GetParentOven()
	{
		return base.GetParentEntity() as global::ElectricOven;
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06005252 RID: 21074 RVA: 0x001D88F4 File Offset: 0x001D6AF4
	public global::ItemContainer Container
	{
		get
		{
			return this.GetParentOven().inventory;
		}
	}

	// Token: 0x06005253 RID: 21075 RVA: 0x001D8904 File Offset: 0x001D6B04
	public Vector2i InputSlotRange(int slotIndex)
	{
		return new Vector2i(1, 2);
	}

	// Token: 0x06005254 RID: 21076 RVA: 0x001D8910 File Offset: 0x001D6B10
	public Vector2i OutputSlotRange(int slotIndex)
	{
		return new Vector2i(3, 5);
	}

	// Token: 0x06005255 RID: 21077 RVA: 0x001D891C File Offset: 0x001D6B1C
	public void OnStorageItemTransferBegin()
	{
	}

	// Token: 0x06005256 RID: 21078 RVA: 0x001D8920 File Offset: 0x001D6B20
	public void OnStorageItemTransferEnd()
	{
	}

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06005257 RID: 21079 RVA: 0x001D8924 File Offset: 0x001D6B24
	public global::BaseEntity IndustrialEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x04004070 RID: 16496
	public int PowerConsumption = 3;
}
