using System;

// Token: 0x02000C27 RID: 3111
public class ItemModConditionContainerFlag : global::ItemMod
{
	// Token: 0x06005B58 RID: 23384 RVA: 0x00205D04 File Offset: 0x00203F04
	public override bool Passes(global::Item item)
	{
		if (item.parent == null)
		{
			return !this.requiredState;
		}
		if (!item.parent.HasFlag(this.flag))
		{
			return !this.requiredState;
		}
		return this.requiredState;
	}

	// Token: 0x04004977 RID: 18807
	public global::ItemContainer.Flag flag;

	// Token: 0x04004978 RID: 18808
	public bool requiredState;
}
