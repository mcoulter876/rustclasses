using System;
using UnityEngine;

// Token: 0x02000E95 RID: 3733
public class AddToHeightMap : global::ProceduralObject
{
	// Token: 0x0600648C RID: 25740 RVA: 0x00243774 File Offset: 0x00241974
	public void Apply()
	{
		Collider component = base.GetComponent<Collider>();
		Bounds bounds = component.bounds;
		int num = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeX(bounds.min.x));
		int num2 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeZ(bounds.max.x));
		int num3 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeX(bounds.min.z));
		int num4 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeZ(bounds.max.z));
		for (int i = num3; i <= num4; i++)
		{
			float normZ = global::TerrainMeta.HeightMap.Coordinate(i);
			for (int j = num; j <= num2; j++)
			{
				float normX = global::TerrainMeta.HeightMap.Coordinate(j);
				Vector3 origin = new Vector3(global::TerrainMeta.DenormalizeX(normX), bounds.max.y, global::TerrainMeta.DenormalizeZ(normZ));
				Ray ray = new Ray(origin, Vector3.down);
				RaycastHit raycastHit;
				if (component.Raycast(ray, out raycastHit, bounds.size.y))
				{
					float num5 = global::TerrainMeta.NormalizeY(raycastHit.point.y);
					float height = global::TerrainMeta.HeightMap.GetHeight01(j, i);
					if (num5 > height)
					{
						global::TerrainMeta.HeightMap.SetHeight(j, i, num5);
					}
				}
			}
		}
	}

	// Token: 0x0600648D RID: 25741 RVA: 0x002438C8 File Offset: 0x00241AC8
	public override void Process()
	{
		this.Apply();
		if (this.DestroyGameObject)
		{
			global::GameManager.Destroy(base.gameObject, 0f);
			return;
		}
		global::GameManager.Destroy(this, 0f);
	}

	// Token: 0x040053A1 RID: 21409
	public bool DestroyGameObject;
}
