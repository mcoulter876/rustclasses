using System;

// Token: 0x02000C1F RID: 3103
public class ItemModBaitContainer : global::ItemModContainer
{
	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x06005B49 RID: 23369 RVA: 0x00205A50 File Offset: 0x00203C50
	protected override bool ForceAcceptItemCheck
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005B4A RID: 23370 RVA: 0x00205A54 File Offset: 0x00203C54
	protected override bool CanAcceptItem(global::Item item, int count)
	{
		global::ItemModCompostable component = item.info.GetComponent<global::ItemModCompostable>();
		return component != null && component.BaitValue > 0f;
	}

	// Token: 0x06005B4B RID: 23371 RVA: 0x00205A88 File Offset: 0x00203C88
	protected override void SetAllowedItems(global::ItemContainer container)
	{
		global::FishLookup.LoadFish();
		container.SetOnlyAllowedItems(global::FishLookup.BaitItems);
	}
}
