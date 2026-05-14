using System;

// Token: 0x02000816 RID: 2070
public class ItemModSign : global::ItemModAssociatedEntity<global::SignContent>
{
	// Token: 0x17000562 RID: 1378
	// (get) Token: 0x06004854 RID: 18516 RVA: 0x001AA30C File Offset: 0x001A850C
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000563 RID: 1379
	// (get) Token: 0x06004855 RID: 18517 RVA: 0x001AA310 File Offset: 0x001A8510
	protected override bool ShouldAutoCreateEntity
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004856 RID: 18518 RVA: 0x001AA314 File Offset: 0x001A8514
	public void OnSignPickedUp(global::ISignage s, global::IUGCBrowserEntity ugc, global::Item toItem)
	{
		global::SignContent signContent = base.CreateAssociatedEntity(toItem);
		if (signContent != null)
		{
			signContent.CopyInfoFromSign(s, ugc);
		}
	}
}
