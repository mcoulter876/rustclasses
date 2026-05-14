using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000466 RID: 1126
public class MapMarkerCH47 : global::MapMarker
{
	// Token: 0x060038DB RID: 14555 RVA: 0x0016357C File Offset: 0x0016177C
	private float GetRotation(global::BaseEntity forEntity)
	{
		if (forEntity == null)
		{
			return 0f;
		}
		Vector3 forward = forEntity.transform.forward;
		forward.y = 0f;
		forward.Normalize();
		return Mathf.Atan2(forward.x, -forward.z) * 57.29578f + 180f;
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x001635D8 File Offset: 0x001617D8
	public override AppMarker GetAppMarkerData()
	{
		AppMarker appMarkerData = base.GetAppMarkerData();
		appMarkerData.rotation = this.GetRotation(base.GetParentEntity());
		return appMarkerData;
	}

	// Token: 0x040024BE RID: 9406
	public bool IsCargoShip;

	// Token: 0x040024BF RID: 9407
	public bool AutomaticallySetRotationToParent = true;

	// Token: 0x040024C0 RID: 9408
	public bool UseEntityRotation;
}
