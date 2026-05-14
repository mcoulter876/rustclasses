using System;

// Token: 0x02000E67 RID: 3687
public class GenerateWireMeshes : global::ProceduralComponent
{
	// Token: 0x06006438 RID: 25656 RVA: 0x0023E9FC File Offset: 0x0023CBFC
	public override void Process(uint seed)
	{
		global::TerrainMeta.Path.CreateWires();
	}

	// Token: 0x170007BE RID: 1982
	// (get) Token: 0x06006439 RID: 25657 RVA: 0x0023EA08 File Offset: 0x0023CC08
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}
}
