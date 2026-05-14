using System;
using System.Linq;

// Token: 0x02000E4E RID: 3662
public class GenerateRiverTexture : global::ProceduralComponent
{
	// Token: 0x060063F9 RID: 25593 RVA: 0x0023C614 File Offset: 0x0023A814
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rivers.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTexture(true);
		}
	}
}
