using System;

// Token: 0x0200092C RID: 2348
public class CatapultAmmoContainer : global::StorageContainer
{
	// Token: 0x06004D8D RID: 19853 RVA: 0x001C1FCC File Offset: 0x001C01CC
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		this.catapult.UpdateLoadedAmmo(item, added);
	}

	// Token: 0x06004D8E RID: 19854 RVA: 0x001C1FE4 File Offset: 0x001C01E4
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.catapult != null && this.catapult.CanBeLooted(player);
	}

	// Token: 0x04003ACE RID: 15054
	[NonSerialized]
	public global::Catapult catapult;
}
