using System;
using UnityEngine;

// Token: 0x020005DF RID: 1503
public class SocketHandle : global::PrefabAttribute
{
	// Token: 0x06003F88 RID: 16264 RVA: 0x001809A4 File Offset: 0x0017EBA4
	protected override Type GetIndexedType()
	{
		return typeof(global::SocketHandle);
	}

	// Token: 0x06003F89 RID: 16265 RVA: 0x001809B0 File Offset: 0x0017EBB0
	internal void AdjustTarget(ref global::Construction.Target target, float maxplaceDistance)
	{
		Vector3 worldPosition = this.worldPosition;
		Vector3 a = target.ray.origin + target.ray.direction * maxplaceDistance - worldPosition;
		target.ray.direction = (a - target.ray.origin).normalized;
	}
}
