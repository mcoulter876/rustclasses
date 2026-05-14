using System;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000237 RID: 567
public class MapMarkerGenericRadius : global::MapMarker
{
	// Token: 0x06002565 RID: 9573 RVA: 0x000E8FA4 File Offset: 0x000E71A4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MapMarkerGenericRadius.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x000E8FE4 File Offset: 0x000E71E4
	public void SendUpdate(bool fullUpdate = true)
	{
		float a = this.color1.a;
		Vector3 arg = new Vector3(this.color1.r, this.color1.g, this.color1.b);
		Vector3 arg2 = new Vector3(this.color2.r, this.color2.g, this.color2.b);
		base.ClientRPC(global::RpcTarget.NetworkGroup("MarkerUpdate"), arg, a, arg2, this.alpha, this.radius);
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x000E906C File Offset: 0x000E726C
	public override AppMarker GetAppMarkerData()
	{
		AppMarker appMarkerData = base.GetAppMarkerData();
		appMarkerData.radius = this.radius;
		appMarkerData.color1 = this.color1;
		appMarkerData.color2 = this.color2;
		appMarkerData.alpha = this.alpha;
		return appMarkerData;
	}

	// Token: 0x040013B3 RID: 5043
	public float radius;

	// Token: 0x040013B4 RID: 5044
	public Color color1;

	// Token: 0x040013B5 RID: 5045
	public Color color2;

	// Token: 0x040013B6 RID: 5046
	public float alpha;
}
