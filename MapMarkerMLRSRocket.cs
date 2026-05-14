using System;
using UnityEngine;

// Token: 0x020009A3 RID: 2467
public class MapMarkerMLRSRocket : global::MapMarker
{
	// Token: 0x06005014 RID: 20500 RVA: 0x001CF300 File Offset: 0x001CD500
	public override void ServerInit()
	{
		base.ServerInit();
		base.limitNetworking = true;
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x001CF310 File Offset: 0x001CD510
	public override bool ShouldNetworkTo(global::BasePlayer player)
	{
		return player.userID == base.OwnerID;
	}

	// Token: 0x04003E05 RID: 15877
	public RectTransform uiMarkerTransform;
}
