using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000B12 RID: 2834
public class PickupVolume : global::PrefabAttribute
{
	// Token: 0x060055FF RID: 22015 RVA: 0x001E8C60 File Offset: 0x001E6E60
	protected override Type GetIndexedType()
	{
		return typeof(global::PickupVolume);
	}

	// Token: 0x06005600 RID: 22016 RVA: 0x001E8C6C File Offset: 0x001E6E6C
	public static bool Check(Vector3 position, Quaternion rotation, global::PickupVolume[] volumes, global::BaseEntity ignoreEntity = null)
	{
		for (int i = 0; i < volumes.Length; i++)
		{
			if (volumes[i].CheckInternal(position, rotation, 256, ignoreEntity))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005601 RID: 22017 RVA: 0x001E8C9C File Offset: 0x001E6E9C
	protected bool CheckInternal(Vector3 position, Quaternion rotation, int mask = -1, global::BaseEntity ignoreEntity = null)
	{
		position += rotation * (this.worldRotation * this.bounds.center + this.worldPosition);
		return global::PickupVolume.CheckOBB(new OBB(position, this.bounds.size, rotation * this.worldRotation), mask, this, ignoreEntity);
	}

	// Token: 0x06005602 RID: 22018 RVA: 0x001E8D04 File Offset: 0x001E6F04
	private static bool CheckOBB(OBB obb, int layerMask, global::PickupVolume volume)
	{
		return global::PickupVolume.CheckOBB(obb, layerMask, volume, null);
	}

	// Token: 0x06005603 RID: 22019 RVA: 0x001E8D10 File Offset: 0x001E6F10
	private static bool CheckOBB(OBB obb, int layerMask, global::PickupVolume volume, global::BaseEntity ignoredEntity = null)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(obb, list, layerMask, QueryTriggerInteraction.Collide);
		bool result = global::PickupVolume.CheckFlags(list, volume, ignoredEntity);
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06005604 RID: 22020 RVA: 0x001E8D3C File Offset: 0x001E6F3C
	public static bool CheckFlags(List<Collider> colliders, global::PickupVolume volume, global::BaseEntity ignoredEntity = null)
	{
		foreach (Collider collider in colliders)
		{
			global::BaseEntity baseEntity = collider.ToBaseEntity(false);
			if ((!(baseEntity != null) || !(ignoredEntity != null) || !(baseEntity.net.ID == ignoredEntity.net.ID)) && baseEntity != null && baseEntity != ignoredEntity)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400444C RID: 17484
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
