using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000E4D RID: 3661
public class GenerateRiverTerrain : global::ProceduralComponent
{
	// Token: 0x060063F7 RID: 25591 RVA: 0x0023C50C File Offset: 0x0023A70C
	public override void Process(uint seed)
	{
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		for (int i = 0; i < 1; i++)
		{
			foreach (global::PathList pathList in global::TerrainMeta.Path.Rivers.AsEnumerable<global::PathList>().Reverse<global::PathList>())
			{
				if (!global::World.Networked)
				{
					global::PathInterpolator path = pathList.Path;
					path.Smoothen(8, Vector3.up, null);
					path.RecalculateTangents();
				}
			}
			foreach (global::PathList pathList2 in global::TerrainMeta.Path.Rivers.AsEnumerable<global::PathList>().Reverse<global::PathList>())
			{
				heightMap.Push();
				float intensity = 1f;
				float fade = Mathf.InverseLerp(1f, 0f, (float)i);
				pathList2.AdjustTerrainHeight(intensity, fade, true);
				heightMap.Pop();
			}
		}
	}

	// Token: 0x04005272 RID: 21106
	public const int SmoothenLoops = 1;

	// Token: 0x04005273 RID: 21107
	public const int SmoothenIterations = 8;

	// Token: 0x04005274 RID: 21108
	public const int SmoothenY = 8;

	// Token: 0x04005275 RID: 21109
	public const int SmoothenXZ = 4;
}
