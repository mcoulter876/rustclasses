using System;
using System.Linq;

// Token: 0x02000E47 RID: 3655
public class GenerateRailTexture : global::ProceduralComponent
{
	// Token: 0x060063E7 RID: 25575 RVA: 0x0023B6E4 File Offset: 0x002398E4
	public override void Process(uint seed)
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails.AsEnumerable<global::PathList>().Reverse<global::PathList>())
		{
			pathList.AdjustTerrainTexture(false);
		}
	}
}
