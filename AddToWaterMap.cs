using System;
using UnityEngine;

// Token: 0x02000E96 RID: 3734
public class AddToWaterMap : global::ProceduralObject
{
	// Token: 0x0600648F RID: 25743 RVA: 0x002438FC File Offset: 0x00241AFC
	public override void Process()
	{
		global::WaterBody component = base.GetComponent<global::WaterBody>();
		Collider component2 = base.GetComponent<Collider>();
		Bounds bounds = component2.bounds;
		int mask = (component != null) ? component.GetTopologyMask() : 0;
		float num = global::TerrainMeta.NormalizeY(bounds.max.y);
		int num2 = global::TerrainMeta.WaterMap.Index(global::TerrainMeta.NormalizeX(bounds.min.x));
		int num3 = global::TerrainMeta.WaterMap.Index(global::TerrainMeta.NormalizeZ(bounds.max.x));
		int num4 = global::TerrainMeta.WaterMap.Index(global::TerrainMeta.NormalizeX(bounds.min.z));
		int num5 = global::TerrainMeta.WaterMap.Index(global::TerrainMeta.NormalizeZ(bounds.max.z));
		bool flag = component2 is BoxCollider && base.transform.rotation == Quaternion.identity;
		for (int i = num4; i <= num5; i++)
		{
			float normZ = global::TerrainMeta.WaterMap.Coordinate(i);
			int j = num2;
			while (j <= num3)
			{
				float normX = global::TerrainMeta.WaterMap.Coordinate(j);
				Vector3 origin = new Vector3(global::TerrainMeta.DenormalizeX(normX), bounds.max.y + 1f, global::TerrainMeta.DenormalizeZ(normZ));
				if (flag)
				{
					goto IL_16E;
				}
				Ray ray = new Ray(origin, Vector3.down);
				RaycastHit raycastHit;
				if (component2.Raycast(ray, out raycastHit, bounds.size.y + 1f + 1f))
				{
					num = global::TerrainMeta.NormalizeY(raycastHit.point.y);
					goto IL_16E;
				}
				IL_1EF:
				j++;
				continue;
				IL_16E:
				float height = global::TerrainMeta.HeightMap.GetHeight01(normX, normZ);
				if (num < height - global::TerrainMeta.OneOverSize.z)
				{
					goto IL_1EF;
				}
				if (component != null)
				{
					if (this.automaticallyAddTerrainTopology)
					{
						global::TerrainMeta.TopologyMap.AddTopology(normX, normZ, mask);
					}
					if (component.Type == global::WaterBodyType.Lake && !global::TerrainMeta.TopologyMap.GetTopology(normX, normZ, 196608))
					{
						goto IL_1EF;
					}
				}
				if (global::TerrainMeta.WaterMap.GetHeight01(j, i) < num)
				{
					global::TerrainMeta.WaterMap.SetHeight(j, i, num);
					goto IL_1EF;
				}
				goto IL_1EF;
			}
		}
		global::GameManager.Destroy(this, 0f);
	}

	// Token: 0x040053A2 RID: 21410
	public bool automaticallyAddTerrainTopology;
}
