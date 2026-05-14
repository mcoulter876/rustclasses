using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E5D RID: 3677
public class GenerateRoadTerrain : global::ProceduralComponent
{
	// Token: 0x0600641E RID: 25630 RVA: 0x0023E060 File Offset: 0x0023C260
	private float SmoothenFilter(global::PathList path, int index)
	{
		int topology = global::TerrainMeta.TopologyMap.GetTopology(path.Path.Points[index]);
		if ((topology & 525312) != 0)
		{
			return 0f;
		}
		if ((topology & 1048576) != 0)
		{
			return 0.5f;
		}
		if ((topology & 16384) != 0)
		{
			return 0.1f;
		}
		if ((topology & 32768) != 0)
		{
			return 0.3f;
		}
		return 1f;
	}

	// Token: 0x0600641F RID: 25631 RVA: 0x0023E0CC File Offset: 0x0023C2CC
	public override void Process(uint seed)
	{
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		for (int l = 0; l < 2; l++)
		{
			using (IEnumerator<global::PathList> enumerator = global::TerrainMeta.Path.Roads.AsEnumerable<global::PathList>().Reverse<global::PathList>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList road = enumerator.Current;
					global::PathInterpolator path = road.Path;
					Vector3[] points = path.Points;
					for (int j = 0; j < points.Length; j++)
					{
						Vector3 vector = points[j];
						float num = heightMap.GetHeight(vector);
						if ((topologyMap.GetTopology(vector) & 49152) != 0)
						{
							num = Mathf.Max(num, global::WaterLevel.RaycastWaterColliders(vector) + 2f);
						}
						vector.y = num;
						points[j] = vector;
					}
					path.Smoothen(8, Vector3.up, (int i) => this.SmoothenFilter(road, i));
					path.RecalculateTangents();
				}
			}
			foreach (global::PathList pathList in global::TerrainMeta.Path.Roads.AsEnumerable<global::PathList>().Reverse<global::PathList>())
			{
				heightMap.Push();
				float intensity = 1f;
				float fade = Mathf.InverseLerp(2f, 0f, (float)l);
				pathList.AdjustTerrainHeight(intensity, fade, false);
				heightMap.Pop();
			}
			foreach (global::PathList pathList2 in global::TerrainMeta.Path.Rails.AsEnumerable<global::PathList>().Reverse<global::PathList>())
			{
				heightMap.Push();
				float intensity2 = 1f;
				float num2 = Mathf.InverseLerp(2f, 0f, (float)l);
				pathList2.AdjustTerrainHeight(intensity2, num2 / 4f, false);
				heightMap.Pop();
			}
		}
		foreach (global::PathList pathList3 in global::TerrainMeta.Path.Roads)
		{
			global::PathInterpolator path2 = pathList3.Path;
			Vector3[] points2 = path2.Points;
			for (int k = 0; k < points2.Length; k++)
			{
				Vector3 vector2 = points2[k];
				vector2.y = heightMap.GetHeight(vector2);
				points2[k] = vector2;
			}
			path2.RecalculateTangents();
		}
	}

	// Token: 0x040052AC RID: 21164
	public const int SmoothenLoops = 2;

	// Token: 0x040052AD RID: 21165
	public const int SmoothenIterations = 8;

	// Token: 0x040052AE RID: 21166
	public const int SmoothenY = 16;

	// Token: 0x040052AF RID: 21167
	public const int SmoothenXZ = 4;
}
