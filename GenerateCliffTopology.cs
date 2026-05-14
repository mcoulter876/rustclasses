using System;
using System.Threading.Tasks;
using Unity.Collections;

// Token: 0x02000E0A RID: 3594
public class GenerateCliffTopology : global::ProceduralComponent
{
	// Token: 0x0600633D RID: 25405 RVA: 0x002324C8 File Offset: 0x002306C8
	public static void Process(int x, int z)
	{
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		float normZ = topologyMap.Coordinate(z);
		float normX = topologyMap.Coordinate(x);
		if ((topologyMap.GetTopology(x, z) & 8389632) == 0)
		{
			float slope = global::TerrainMeta.HeightMap.GetSlope(normX, normZ);
			float splat = global::TerrainMeta.SplatMap.GetSplat(normX, normZ, 8);
			if (slope > 30f || splat > 0.4f)
			{
				topologyMap.AddTopology(x, z, 2);
				return;
			}
			topologyMap.RemoveTopology(x, z, 2);
		}
	}

	// Token: 0x0600633E RID: 25406 RVA: 0x00232538 File Offset: 0x00230738
	private static void Process(int x, int z, bool keepExisting)
	{
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		float normZ = topologyMap.Coordinate(z);
		float normX = topologyMap.Coordinate(x);
		int topology = topologyMap.GetTopology(x, z);
		if (!global::World.Procedural || (topology & 8389632) == 0)
		{
			float slope = global::TerrainMeta.HeightMap.GetSlope(normX, normZ);
			float splat = global::TerrainMeta.SplatMap.GetSplat(normX, normZ, 8);
			if (slope > 30f || splat > 0.4f)
			{
				topologyMap.AddTopology(x, z, 2);
				return;
			}
			if (!keepExisting)
			{
				topologyMap.RemoveTopology(x, z, 2);
			}
		}
	}

	// Token: 0x0600633F RID: 25407 RVA: 0x002325B8 File Offset: 0x002307B8
	public override void Process(uint seed)
	{
		NativeArray<int> map = global::TerrainMeta.TopologyMap.dst;
		int res = global::TerrainMeta.TopologyMap.res;
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				global::GenerateCliffTopology.Process(i, z, this.KeepExisting);
			}
		});
		global::ImageProcessing.Dilate2D(map, res, res, 4194306, 1, delegate(int x, int y)
		{
			if ((map[x * res + y] & 2) == 0)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 4194304;
			}
		});
	}

	// Token: 0x04005198 RID: 20888
	public bool KeepExisting = true;

	// Token: 0x04005199 RID: 20889
	private const float slopeCutoff = 30f;

	// Token: 0x0400519A RID: 20890
	private const float splatCutoff = 0.4f;

	// Token: 0x0400519B RID: 20891
	private const int filter = 8389632;
}
