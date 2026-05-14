using System;

// Token: 0x02000E91 RID: 3729
public class ResetPlacementMap : global::ProceduralComponent
{
	// Token: 0x06006482 RID: 25730 RVA: 0x00243620 File Offset: 0x00241820
	public override void Process(uint seed)
	{
		global::TerrainMeta.PlacementMap.Reset();
	}
}
