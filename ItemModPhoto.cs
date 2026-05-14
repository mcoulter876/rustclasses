using System;

// Token: 0x02000407 RID: 1031
public class ItemModPhoto : global::ItemModAssociatedEntity<global::PhotoEntity>
{
	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x060036FB RID: 14075 RVA: 0x0015AFF8 File Offset: 0x001591F8
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}
}
