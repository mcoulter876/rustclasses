using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000060 RID: 96
public class WaterBaseNavGenTest : MonoBehaviour
{
	// Token: 0x060001D3 RID: 467 RVA: 0x0000B300 File Offset: 0x00009500
	[ContextMenu("Nav Gen")]
	public void NavGen()
	{
		global::DungeonNavmesh dungeonNavmesh = base.gameObject.AddComponent<global::DungeonNavmesh>();
		dungeonNavmesh.NavmeshResolutionModifier = 0.3f;
		dungeonNavmesh.NavMeshCollectGeometry = NavMeshCollectGeometry.PhysicsColliders;
		dungeonNavmesh.LayerMask = 65537;
		this.co = dungeonNavmesh.UpdateNavMeshAndWait(new GameObject[]
		{
			base.gameObject
		});
		base.StartCoroutine(this.co);
	}

	// Token: 0x040001E6 RID: 486
	private IEnumerator co;
}
