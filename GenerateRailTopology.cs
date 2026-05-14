using System;
using System.Linq;
using Unity.Collections;

// Token: 0x02000E48 RID: 3656
public class GenerateRailTopology : global::ProceduralComponent
{
	// Token: 0x060063E9 RID: 25577 RVA: 0x0023B748 File Offset: 0x00239948
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTopology(false);
		}
		this.MarkRailside();
		global::TerrainMeta.PlacementMap.Reset();
	}

	// Token: 0x060063EA RID: 25578 RVA: 0x0023B7B4 File Offset: 0x002399B4
	private void MarkRailside()
	{
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topomap = global::TerrainMeta.TopologyMap;
		NativeArray<int> map = topomap.dst;
		int res = topomap.res;
		global::ImageProcessing.Dilate2D(map, res, res, 1572864, 6, delegate(int x, int y)
		{
			if ((map[x * res + y] & 49) != 0)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 1048576;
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
