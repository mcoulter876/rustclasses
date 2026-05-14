using System;

// Token: 0x02000C22 RID: 3106
public class ItemModCassetteContainer : global::ItemModContainer
{
	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x06005B52 RID: 23378 RVA: 0x00205CA0 File Offset: 0x00203EA0
	protected override bool ForceAcceptItemCheck
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005B53 RID: 23379 RVA: 0x00205CA4 File Offset: 0x00203EA4
	protected override void SetAllowedItems(global::ItemContainer container)
	{
		container.SetOnlyAllowedItems(this.CassetteItems);
	}

	// Token: 0x0400496D RID: 18797
	public global::ItemDefinition[] CassetteItems;
}
