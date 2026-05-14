using System;
using System.Linq;
using Unity.Collections;

// Token: 0x02000E60 RID: 3680
public class GenerateRoadTopology : global::ProceduralComponent
{
	// Token: 0x06006425 RID: 25637 RVA: 0x0023E3F4 File Offset: 0x0023C5F4
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Roads.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTopology(false);
		}
		this.MarkRoadside();
		global::TerrainMeta.PlacementMap.Reset();
	}

	// Token: 0x06006426 RID: 25638 RVA: 0x0023E460 File Offset: 0x0023C660
	private void MarkRoadside()
	{
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topomap = global::TerrainMeta.TopologyMap;
		NativeArray<int> map = topomap.dst;
		int res = topomap.res;
		global::ImageProcessing.Dilate2D(map, res, res, 6144, 6, delegate(int x, int y)
		{
			if ((map[x * res + y] & 49) != 0)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 4096;
			}
			float normX = topomap.Coordinate(x);
			float normZ = topomap.Coordinate(y);
			if (heightmap.GetSlope(normX, normZ) > 40f)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 2;
			}
		});
	}
}
