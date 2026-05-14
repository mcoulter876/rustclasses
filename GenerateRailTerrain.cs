using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E44 RID: 3652
public class GenerateRailTerrain : global::ProceduralComponent
{
	// Token: 0x060063DE RID: 25566 RVA: 0x0023B2DC File Offset: 0x002394DC
	private float AdjustTerrainFade(float xn, float zn)
	{
		int topology = global::TerrainMeta.TopologyMap.GetTopology(xn, zn);
		if ((topology & 16384) != 0)
		{
			return 0f;
		}
		if ((topology & 32768) != 0)
		{
			return 0.5f;
		}
		return 1f;
	}

	// Token: 0x060063DF RID: 25567 RVA: 0x0023B31C File Offset: 0x0023951C
	private float SmoothenFilter(global::PathList path, int index)
	{
		float num = path.Start ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 8f, (float)index)) : 1f;
		int topology = global::TerrainMeta.TopologyMap.GetTopology(path.Path.Points[index]);
		if ((topology & 16384) != 0)
		{
			return 0.1f * num;
		}
		if ((topology & 32768) != 0)
		{
			return 0.3f * num;
		}
		return num;
	}

	// Token: 0x060063E0 RID: 25568 RVA: 0x0023B398 File Offset: 0x00239598
	public override void Process(uint seed)
	{
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		for (int l = 0; l < 8; l++)
		{
			using (IEnumerator<global::PathList> enumerator = global::TerrainMeta.Path.Rails.AsEnumerable<global::PathList>().Reverse<global::PathList>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList rail = enumerator.Current;
					global::PathInterpolator path = rail.Path;
					Vector3[] points = path.Points;
					for (int j = 0; j < points.Length; j++)
					{
						Vector3 vector = points[j];
						float num = heightMap.GetHeight(vector);
						if ((topologyMap.GetTopology(vector) & 49152) != 0)
						{
							num = Mathf.Max(num, global::WaterLevel.RaycastWaterColliders(vector) + 2f);
						}
						if (rail.Start)
						{
							vector.y = Mathf.SmoothStep(vector.y, num, this.SmoothenFilter(rail, j));
						}
						else
						{
							vector.y = num;
						}
						points[j] = vector;
					}
					path.Smoothen(8, Vector3.up, (int i) => this.SmoothenFilter(rail, i));
					path.RecalculateTangents();
				}
			}
			foreach (global::PathList pathList in global::TerrainMeta.Path.Rails.AsEnumerable<global::PathList>().Reverse<global::PathList>())
			{
				heightMap.Push();
				float intensity = 1f;
				float fademin = 0.125f;
				float fademax = Mathf.InverseLerp(8f, 0f, (float)l);
				pathList.AdjustTerrainHeight((float xn, float zn) => intensity, (float xn, float zn) => Mathf.Lerp(fademin, fademax, this.AdjustTerrainFade(xn, zn)), false);
				heightMap.Pop();
			}
		}
		foreach (global::PathList pathList2 in global::TerrainMeta.Path.Rails)
		{
			global::PathInterpolator path2 = pathList2.Path;
			Vector3[] points2 = path2.Points;
			for (int k = 0; k < points2.Length; k++)
			{
				Vector3 vector2 = points2[k];
				float height = heightMap.GetHeight(vector2);
				if (pathList2.Start)
				{
					vector2.y = Mathf.SmoothStep(vector2.y, height, this.SmoothenFilter(pathList2, k));
				}
				else
				{
					vector2.y = height;
				}
				points2[k] = vector2;
			}
			path2.RecalculateTangents();
		}
	}

	// Token: 0x0400524F RID: 21071
	public const int SmoothenLoops = 8;

	// Token: 0x04005250 RID: 21072
	public const int SmoothenIterations = 8;

	// Token: 0x04005251 RID: 21073
	public const int SmoothenY = 64;

	// Token: 0x04005252 RID: 21074
	public const int SmoothenXZ = 32;

	// Token: 0x04005253 RID: 21075
	public const int TransitionSteps = 8;
}
