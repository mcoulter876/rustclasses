using System;
using UnityEngine;

// Token: 0x02000DB4 RID: 3508
public class TerrainColors : global::TerrainExtension
{
	// Token: 0x0600610B RID: 24843 RVA: 0x00226988 File Offset: 0x00224B88
	public override void Setup()
	{
		this.splatMap = this.terrain.GetComponent<global::TerrainSplatMap>();
		this.biomeMap = this.terrain.GetComponent<global::TerrainBiomeMap>();
	}

	// Token: 0x0600610C RID: 24844 RVA: 0x002269AC File Offset: 0x00224BAC
	public Color GetColor(Vector3 worldPos, int mask = -1)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetColor(normX, normZ, mask);
	}

	// Token: 0x0600610D RID: 24845 RVA: 0x002269DC File Offset: 0x00224BDC
	public Color GetColor(float normX, float normZ, int mask = -1)
	{
		float biome = this.biomeMap.GetBiome(normX, normZ, 1);
		float biome2 = this.biomeMap.GetBiome(normX, normZ, 2);
		float biome3 = this.biomeMap.GetBiome(normX, normZ, 4);
		float biome4 = this.biomeMap.GetBiome(normX, normZ, 8);
		int num = TerrainSplat.TypeToIndex(this.splatMap.GetSplatMaxType(normX, normZ, mask));
		global::TerrainConfig.SplatType splatType = this.config.Splats[num];
		return biome * splatType.AridColor + biome2 * splatType.TemperateColor + biome3 * splatType.TundraColor + biome4 * splatType.ArcticColor;
	}

	// Token: 0x0400504E RID: 20558
	private global::TerrainSplatMap splatMap;

	// Token: 0x0400504F RID: 20559
	private global::TerrainBiomeMap biomeMap;
}
