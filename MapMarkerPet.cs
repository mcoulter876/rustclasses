using System;

// Token: 0x020004DF RID: 1247
public class MapMarkerPet : global::MapMarker
{
	// Token: 0x06003B57 RID: 15191 RVA: 0x0016CC74 File Offset: 0x0016AE74
	public override void ServerInit()
	{
		base.ServerInit();
		base.limitNetworking = true;
	}

	// Token: 0x06003B58 RID: 15192 RVA: 0x0016CC84 File Offset: 0x0016AE84
	public override bool ShouldNetworkTo(global::BasePlayer player)
	{
		return player.userID == base.OwnerID;
	}
}
