using System;

// Token: 0x02000C35 RID: 3125
public class ItemModContainerRestriction : global::ItemMod
{
	// Token: 0x06005B95 RID: 23445 RVA: 0x00206F1C File Offset: 0x0020511C
	public bool CanExistWith(global::ItemModContainerRestriction other)
	{
		return other == null || (this.slotFlags & other.slotFlags) == (global::ItemModContainerRestriction.SlotFlags)0;
	}

	// Token: 0x040049AB RID: 18859
	[InspectorFlags]
	public global::ItemModContainerRestriction.SlotFlags slotFlags;

	// Token: 0x02000C36 RID: 3126
	[Flags]
	public enum SlotFlags
	{
		// Token: 0x040049AD RID: 18861
		Map = 1
	}
}
