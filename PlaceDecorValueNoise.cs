using System;
using UnityEngine;

// Token: 0x02000E6E RID: 3694
public class PlaceDecorValueNoise : global::ProceduralComponent
{
	// Token: 0x0600644E RID: 25678 RVA: 0x0023FC24 File Offset: 0x0023DE24
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::World.Spawn("Decor", "assets/bundled/prefabs/autospawn/" + this.ResourceFolder + "/");
			return;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + this.ResourceFolder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			return;
		}
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		int num = Mathf.RoundToInt(this.ObjectDensity * size.x * size.z * 1E-06f);
		float x = position.x;
		float z = position.z;
		float max = position.x + size.x;
		float max2 = position.z + size.z;
		float num2 = SeedRandom.Range(ref seed, -1000000f, 1000000f);
		float num3 = SeedRandom.Range(ref seed, -1000000f, 1000000f);
		int octaves = this.Cluster.Octaves;
		float offset = this.Cluster.Offset;
		float frequency = this.Cluster.Frequency * 0.01f;
		float amplitude = this.Cluster.Amplitude;
		for (int i = 0; i < num; i++)
		{
			float num4 = SeedRandom.Range(ref seed, x, max);
			float num5 = SeedRandom.Range(ref seed, z, max2);
			float normX = global::TerrainMeta.NormalizeX(num4);
			float normZ = global::TerrainMeta.NormalizeZ(num5);
			float num6 = SeedRandom.Value(ref seed);
			float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
			global::Prefab random = array.GetRandom(ref seed);
			if (((this.FilterMode & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0 || factor > 0f) && (offset + global::Noise.Turbulence(num2 + num4, num3 + num5, octaves, frequency, amplitude, 2f, 0.5f)) * factor * factor >= num6)
			{
				float height = heightMap.GetHeight(normX, normZ);
				Vector3 vector = new Vector3(num4, height, num5);
				Quaternion localRotation = random.Object.transform.localRotation;
				Vector3 localScale = random.Object.transform.localScale;
				random.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
				if (random.ApplyTerrainFilters(vector, localRotation, localScale, null) && random.ApplyTerrainAnchors(ref vector, localRotation, localScale, this.AnchorMode, ((this.FilterMode & global::SpawnFilterMode.TerrainAnchorPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && random.ApplyTerrainChecks(vector, localRotation, localScale, ((this.FilterMode & global::SpawnFilterMode.TerrainCheckPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && random.ApplyWaterChecks(vector, localRotation, localScale) && random.ApplyEnvironmentVolumeChecks(vector, localRotation, localScale))
				{
					global::World.AddPrefab("Decor", random, vector, localRotation, localScale);
				}
			}
		}
	}

	// Token: 0x040052FA RID: 21242
	public global::SpawnFilter Filter;

	// Token: 0x040052FB RID: 21243
	public string ResourceFolder = string.Empty;

	// Token: 0x040052FC RID: 21244
	public global::NoiseParameters Cluster = new global::NoiseParameters(2, 0.5f, 1f, 0f);

	// Token: 0x040052FD RID: 21245
	public float ObjectDensity = 100f;

	// Token: 0x040052FE RID: 21246
	public global::TerrainAnchorMode AnchorMode;

	// Token: 0x040052FF RID: 21247
	[InspectorFlags]
	public global::SpawnFilterMode FilterMode = (global::SpawnFilterMode)-1;
}
