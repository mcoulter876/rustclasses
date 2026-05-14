using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000D3A RID: 3386
public class SpawnableBoundsBlocker : MonoBehaviour
{
	// Token: 0x06005F19 RID: 24345 RVA: 0x0021AB6C File Offset: 0x00218D6C
	[Button("Clear Trees")]
	public void ClearTrees()
	{
		List<global::TreeEntity> list = Pool.Get<List<global::TreeEntity>>();
		if (this.BoxCollider != null)
		{
			global::GamePhysics.OverlapOBB<global::TreeEntity>(new OBB(base.transform.TransformPoint(this.BoxCollider.center), this.BoxCollider.size + Vector3.one, base.transform.rotation), list, 1073741824, QueryTriggerInteraction.Collide);
		}
		foreach (global::TreeEntity treeEntity in list)
		{
			global::BoundsCheck boundsCheck = global::PrefabAttribute.server.Find<global::BoundsCheck>(treeEntity.prefabID);
			if (boundsCheck != null && boundsCheck.IsType == this.BlockType)
			{
				treeEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Pool.FreeUnmanaged<global::TreeEntity>(ref list);
	}

	// Token: 0x04004E11 RID: 19985
	public global::BoundsCheck.BlockType BlockType;

	// Token: 0x04004E12 RID: 19986
	public BoxCollider BoxCollider;
}
