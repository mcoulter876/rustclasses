using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000E08 RID: 3592
public class GenerateCliffSplat : global::ProceduralComponent
{
	// Token: 0x06006338 RID: 25400 RVA: 0x002323E8 File Offset: 0x002305E8
	public static void Process(int x, int z)
	{
		global::TerrainSplatMap splatMap = global::TerrainMeta.SplatMap;
		float normZ = splatMap.Coordinate(z);
		float normX = splatMap.Coordinate(x);
		if ((global::TerrainMeta.TopologyMap.GetTopology(normX, normZ) & 8389632) == 0)
		{
			float slope = global::TerrainMeta.HeightMap.GetSlope(normX, normZ);
			if (slope > 30f)
			{
				splatMap.SetSplat(x, z, 8, Mathf.InverseLerp(30f, 50f, slope));
			}
		}
	}

	// Token: 0x06006339 RID: 25401 RVA: 0x00232450 File Offset: 0x00230650
	public override void Process(uint seed)
	{
		global::TerrainSplatMap splatMap = global::TerrainMeta.SplatMap;
		int splatres = splatMap.res;
		Parallel.For(0, splatres, delegate(int z)
		{
			for (int i = 0; i < splatres; i++)
			{
				global::GenerateCliffSplat.Process(i, z);
			}
		});
	}

	// Token: 0x04005196 RID: 20886
	private const int filter = 8389632;
}
