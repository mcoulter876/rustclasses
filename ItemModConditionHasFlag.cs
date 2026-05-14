using System;

// Token: 0x02000C2A RID: 3114
public class ItemModConditionHasFlag : global::ItemMod
{
	// Token: 0x06005B5F RID: 23391 RVA: 0x00205E80 File Offset: 0x00204080
	public override bool Passes(global::Item item)
	{
		return item.HasFlag(this.flag) == this.requiredState;
	}

	// Token: 0x0400497E RID: 18814
	public global::Item.Flag flag;

	// Token: 0x0400497F RID: 18815
	public bool requiredState;
}
