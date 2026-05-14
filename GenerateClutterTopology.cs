using System;
using Unity.Collections;

// Token: 0x02000E0C RID: 3596
public class GenerateClutterTopology : global::ProceduralComponent
{
	// Token: 0x06006344 RID: 25412 RVA: 0x002326C8 File Offset: 0x002308C8
	public override void Process(uint seed)
	{
		NativeArray<int> map = global::TerrainMeta.TopologyMap.dst;
		int res = global::TerrainMeta.TopologyMap.res;
		global::ImageProcessing.Dilate2D(map, res, res, 16777728, 3, delegate(int x, int y)
		{
			if ((map[x * res + y] & 512) == 0)
			{
				ref NativeArray<int> ptr = ref map;
				int index = x * res + y;
				ptr[index] |= 16777216;
			}
		});
	}
}
