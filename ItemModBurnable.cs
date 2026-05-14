using System;

// Token: 0x02000C21 RID: 3105
public class ItemModBurnable : global::ItemMod
{
	// Token: 0x06005B50 RID: 23376 RVA: 0x00205C68 File Offset: 0x00203E68
	public override void OnItemCreated(global::Item item)
	{
		item.fuel = this.fuelAmount;
	}

	// Token: 0x04004969 RID: 18793
	public float fuelAmount = 10f;

	// Token: 0x0400496A RID: 18794
	[global::ItemSelector]
	public global::ItemDefinition byproductItem;

	// Token: 0x0400496B RID: 18795
	public int byproductAmount = 1;

	// Token: 0x0400496C RID: 18796
	public float byproductChance = 0.5f;
}
