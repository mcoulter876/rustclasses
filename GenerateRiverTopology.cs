using System;
using System.Linq;
using Unity.Collections;

// Token: 0x02000E4F RID: 3663
public class GenerateRiverTopology : global::ProceduralComponent
{
	// Token: 0x060063FB RID: 25595 RVA: 0x0023C678 File Offset: 0x0023A878
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rivers.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTopology(true);
		}
		this.MarkRiverside();
	}

	// Token: 0x060063FC RID: 25596 RVA: 0x0023C6D8 File Offset: 0x0023A8D8
	public void MarkRiverside()
	{
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topomap = global::TerrainMeta.TopologyMap;
		NativeArray<int> map = topomap.dst;
		int res = topomap.res;
		global::ImageProcessing.Dilate2D(map, res, res, 49152, 6, delegate(int x, int y)
		{
			if ((map[x * res + y] & 49) != 0)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 32768;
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
