using System;
using System.Threading.Tasks;
using Unity.Collections;

// Token: 0x02000E2C RID: 3628
public class GenerateOceanTopology : global::ProceduralComponent
{
	// Token: 0x060063A2 RID: 25506 RVA: 0x00238028 File Offset: 0x00236228
	public override void Process(uint seed)
	{
		global::TerrainTopologyMap topologymap = global::TerrainMeta.TopologyMap;
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		NativeArray<int> dst = global::TerrainMeta.TopologyMap.dst;
		int res = global::TerrainMeta.TopologyMap.res;
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float normX = topologymap.Coordinate(i);
				float normZ = topologymap.Coordinate(z);
				int num = dst[z * res + i];
				if (heightmap.GetHeight01(normX, normZ) <= 0.5f)
				{
					if ((num & 8454144) == 0)
					{
						dst[z * res + i] = (num | 128);
					}
				}
				else
				{
					dst[z * res + i] = (num & -129);
				}
			}
		});
	}
}
