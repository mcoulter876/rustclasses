using System;
using System.Collections.Generic;
using CompanionServer;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200089A RID: 2202
public class MapMarker : global::BaseEntity
{
	// Token: 0x06004A76 RID: 19062 RVA: 0x001B2DA4 File Offset: 0x001B0FA4
	public override void InitShared()
	{
		if (base.isServer && !global::MapMarker.serverMapMarkers.Contains(this))
		{
			global::MapMarker.serverMapMarkers.Add(this);
		}
		base.InitShared();
	}

	// Token: 0x06004A77 RID: 19063 RVA: 0x001B2DCC File Offset: 0x001B0FCC
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::MapMarker.serverMapMarkers.Remove(this);
		}
		base.DestroyShared();
	}

	// Token: 0x06004A78 RID: 19064 RVA: 0x001B2DE8 File Offset: 0x001B0FE8
	public virtual AppMarker GetAppMarkerData()
	{
		AppMarker appMarker = Pool.Get<AppMarker>();
		Vector2 vector = CompanionServer.Util.WorldToMap(base.transform.position);
		appMarker.id = this.net.ID;
		appMarker.type = this.appType;
		appMarker.x = vector.x;
		appMarker.y = vector.y;
		return appMarker;
	}

	// Token: 0x04003724 RID: 14116
	public AppMarkerType appType;

	// Token: 0x04003725 RID: 14117
	public global::GameObjectRef markerObj;

	// Token: 0x04003726 RID: 14118
	public static readonly List<global::MapMarker> serverMapMarkers = new List<global::MapMarker>();

	// Token: 0x0200089B RID: 2203
	public enum ClusterType
	{
		// Token: 0x04003728 RID: 14120
		None,
		// Token: 0x04003729 RID: 14121
		Vending
	}
}
