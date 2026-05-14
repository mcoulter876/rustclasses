using System;

// Token: 0x0200079E RID: 1950
public class ItemModAssociatedEntityMobile : global::ItemModAssociatedEntity<global::MobileInventoryEntity>
{
	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06004577 RID: 17783 RVA: 0x0019CAAC File Offset: 0x0019ACAC
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004578 RID: 17784 RVA: 0x0019CAB0 File Offset: 0x0019ACB0
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		base.ServerCommand(item, command, player);
		global::MobileInventoryEntity associatedEntity = global::ItemModAssociatedEntity<global::MobileInventoryEntity>.GetAssociatedEntity(item, true);
		if (command == "silenton")
		{
			associatedEntity.SetSilentMode(true);
			return;
		}
		if (command == "silentoff")
		{
			associatedEntity.SetSilentMode(false);
		}
	}
}
