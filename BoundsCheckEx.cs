using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000D39 RID: 3385
public static class BoundsCheckEx
{
	// Token: 0x06005F18 RID: 24344 RVA: 0x0021AA54 File Offset: 0x00218C54
	public static bool ApplyBoundsChecks(this global::BaseEntity entity, global::BoundsCheck[] bounds, Vector3 pos, Quaternion rot, Vector3 scale, LayerMask rejectOnLayer)
	{
		if (bounds.Length == 0 && rejectOnLayer == 0)
		{
			return true;
		}
		OBB obb = new OBB(pos + rot * Vector3.Scale(entity.bounds.center, scale), Vector3.Scale(entity.bounds.extents, scale), rot);
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(obb, list, 262144 | rejectOnLayer, QueryTriggerInteraction.Collide);
		foreach (Collider collider in list)
		{
			if (!collider.isTrigger && (collider.gameObject.layer & rejectOnLayer) != 0)
			{
				Pool.FreeUnmanaged<Collider>(ref list);
				return false;
			}
			global::SpawnableBoundsBlocker spawnableBoundsBlocker;
			if (collider.TryGetComponent<global::SpawnableBoundsBlocker>(out spawnableBoundsBlocker))
			{
				foreach (global::BoundsCheck boundsCheck in bounds)
				{
					if (spawnableBoundsBlocker.BlockType == boundsCheck.IsType)
					{
						Pool.FreeUnmanaged<Collider>(ref list);
						return false;
					}
				}
			}
		}
		Pool.FreeUnmanaged<Collider>(ref list);
		return true;
	}
}
