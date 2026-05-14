using System;

// Token: 0x02000961 RID: 2401
public class KayakSeat : global::BaseVehicleSeat
{
	// Token: 0x06004EA0 RID: 20128 RVA: 0x001C865C File Offset: 0x001C685C
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		if (this.VehicleParent() != null)
		{
			this.VehicleParent().OnPlayerMounted();
		}
	}

	// Token: 0x06004EA1 RID: 20129 RVA: 0x001C8680 File Offset: 0x001C6880
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		if (this.VehicleParent() != null)
		{
			this.VehicleParent().OnPlayerDismounted(player);
		}
	}

	// Token: 0x04003C0D RID: 15373
	public global::ItemDefinition PaddleItem;
}
