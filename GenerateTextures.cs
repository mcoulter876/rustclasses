using System;

// Token: 0x02000E65 RID: 3685
public class GenerateTextures : global::ProceduralComponent
{
	// Token: 0x06006432 RID: 25650 RVA: 0x0023E86C File Offset: 0x0023CA6C
	public override void Process(uint seed)
	{
		if (!global::World.Cached)
		{
			global::World.AddMap("height", global::TerrainMeta.HeightMap.ToByteArray());
			global::World.AddMap("splat", global::TerrainMeta.SplatMap.ToByteArray());
			global::World.AddMap("biome", global::TerrainMeta.BiomeMap.ToByteArray());
			global::World.AddMap("topology", global::TerrainMeta.TopologyMap.ToByteArray());
			global::World.AddMap("alpha", global::TerrainMeta.AlphaMap.ToByteArray());
			global::World.AddMap("water", global::TerrainMeta.WaterMap.ToByteArray());
			return;
		}
		global::TerrainMeta.HeightMap.FromByteArray(global::World.GetMap("height"));
	}

	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x06006433 RID: 25651 RVA: 0x0023E910 File Offset: 0x0023CB10
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}
}
