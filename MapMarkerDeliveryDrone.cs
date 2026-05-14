using System;

// Token: 0x020003EB RID: 1003
public class MapMarkerDeliveryDrone : global::MapMarker
{
	// Token: 0x06003698 RID: 13976 RVA: 0x00159360 File Offset: 0x00157560
	public override void ServerInit()
	{
		base.ServerInit();
		base.limitNetworking = true;
	}

	// Token: 0x06003699 RID: 13977 RVA: 0x00159370 File Offset: 0x00157570
	public override bool ShouldNetworkTo(global::BasePlayer player)
	{
		return player.userID == base.OwnerID;
	}
}
