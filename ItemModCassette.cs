using System;

// Token: 0x0200079F RID: 1951
public class ItemModCassette : global::ItemModAssociatedEntity<global::Cassette>
{
	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x0600457A RID: 17786 RVA: 0x0019CB00 File Offset: 0x0019AD00
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x0600457B RID: 17787 RVA: 0x0019CB04 File Offset: 0x0019AD04
	protected override bool AllowHeldEntityParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600457C RID: 17788 RVA: 0x0019CB08 File Offset: 0x0019AD08
	protected override void OnAssociatedItemCreated(global::Cassette ent)
	{
		base.OnAssociatedItemCreated(ent);
		ent.AssignPreloadContent();
	}

	// Token: 0x0400329E RID: 12958
	public int noteSpriteIndex;

	// Token: 0x0400329F RID: 12959
	public global::PreloadedCassetteContent PreloadedContent;
}
