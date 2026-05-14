using System;

// Token: 0x02000E64 RID: 3684
public class GenerateTerrainMesh : global::ProceduralComponent
{
	// Token: 0x0600642F RID: 25647 RVA: 0x0023E838 File Offset: 0x0023CA38
	public override void Process(uint seed)
	{
		if (!global::World.Cached)
		{
			global::World.AddMap("terrain", global::TerrainMeta.HeightMap.ToByteArray());
		}
		global::TerrainMeta.HeightMap.ApplyToTerrain();
	}

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x06006430 RID: 25648 RVA: 0x0023E860 File Offset: 0x0023CA60
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}
}
