using System;
using UnityEngine;

// Token: 0x02000E93 RID: 3731
public class AddToAlphaMap : global::ProceduralObject
{
	// Token: 0x06006487 RID: 25735 RVA: 0x00243674 File Offset: 0x00241874
	public override void Process()
	{
		OBB obb = new OBB(base.transform, this.bounds);
		Vector3 point = obb.GetPoint(-1f, 0f, -1f);
		Vector3 point2 = obb.GetPoint(1f, 0f, -1f);
		Vector3 point3 = obb.GetPoint(-1f, 0f, 1f);
		Vector3 point4 = obb.GetPoint(1f, 0f, 1f);
		global::TerrainMeta.AlphaMap.ForEachParallel(point, point2, point3, point4, delegate(int x, int z)
		{
			global::TerrainMeta.AlphaMap.SetAlpha(x, z, 0f);
		});
		global::GameManager.Destroy(this, 0f);
	}

	// Token: 0x0400539E RID: 21406
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
