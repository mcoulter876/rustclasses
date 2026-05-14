using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000A85 RID: 2693
public class DeployVolumeEntityBoundsReverse : global::DeployVolume
{
	// Token: 0x0600546A RID: 21610 RVA: 0x001E28D8 File Offset: 0x001E0AD8
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		position += rotation * this.bounds.center;
		OBB test = new OBB(position, this.bounds.size, rotation);
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, test.extents.magnitude, list, this.layers & mask, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			global::DeployVolume[] array = global::PrefabAttribute.server.FindAll<global::DeployVolume>(baseEntity.prefabID);
			List<global::DeployVolume> list2 = Pool.Get<List<global::DeployVolume>>();
			foreach (global::DeployVolume deployVolume in array)
			{
				if (global::DeployVolume.ShouldApplyVolumeForEntity(deployVolume, baseEntity))
				{
					list2.Add(deployVolume);
				}
			}
			if (global::DeployVolume.Check(baseEntity.transform.position, baseEntity.transform.rotation, list2, test, 1 << this.layer))
			{
				Pool.FreeUnmanaged<global::DeployVolume>(ref list2);
				Pool.FreeUnmanaged<global::BaseEntity>(ref list);
				return true;
			}
			Pool.FreeUnmanaged<global::DeployVolume>(ref list2);
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return false;
	}

	// Token: 0x0600546B RID: 21611 RVA: 0x001E2A10 File Offset: 0x001E0C10
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		return this.Check(position, rotation, mask);
	}

	// Token: 0x0600546C RID: 21612 RVA: 0x001E2A1C File Offset: 0x001E0C1C
	protected override bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1)
	{
		return false;
	}

	// Token: 0x0600546D RID: 21613 RVA: 0x001E2A20 File Offset: 0x001E0C20
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.bounds = rootObj.GetComponent<global::BaseEntity>().bounds;
		this.layer = rootObj.layer;
	}

	// Token: 0x0400423C RID: 16956
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);

	// Token: 0x0400423D RID: 16957
	public int layer;
}
