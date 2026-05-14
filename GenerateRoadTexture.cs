using System;
using System.Linq;

// Token: 0x02000E5F RID: 3679
public class GenerateRoadTexture : global::ProceduralComponent
{
	// Token: 0x06006423 RID: 25635 RVA: 0x0023E390 File Offset: 0x0023C590
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Roads.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTexture(false);
		}
	}
}
