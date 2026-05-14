using System;

// Token: 0x02000815 RID: 2069
public class ItemModSculpture : global::ItemModAssociatedEntity<global::AssociatedSculptureStorage>
{
	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x06004850 RID: 18512 RVA: 0x001AA2D4 File Offset: 0x001A84D4
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x06004851 RID: 18513 RVA: 0x001AA2D8 File Offset: 0x001A84D8
	protected override bool ShouldAutoCreateEntity
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004852 RID: 18514 RVA: 0x001AA2DC File Offset: 0x001A84DC
	public void OnSculpturePickUp(NetworkableId id, uint crc, global::Item item)
	{
		global::AssociatedSculptureStorage associatedSculptureStorage = base.CreateAssociatedEntity(item);
		if (associatedSculptureStorage != null)
		{
			associatedSculptureStorage.InitFromSculpture(crc, id);
		}
	}
}
