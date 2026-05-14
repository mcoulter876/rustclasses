using System;
using UnityEngine;

// Token: 0x02000E6F RID: 3695
public class PlaceDecorWhiteNoise : global::ProceduralComponent
{
	// Token: 0x06006450 RID: 25680 RVA: 0x0023FF00 File Offset: 0x0023E100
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
		int i = 0;
		while (i < num)
		{
			float x2 = SeedRandom.Range(ref seed, x, max);
			float z2 = SeedRandom.Range(ref seed, z, max2);
			float normX = global::TerrainMeta.NormalizeX(x2);
			float normZ = global::TerrainMeta.NormalizeZ(z2);
			float num2 = SeedRandom.Value(ref seed);
			global::Prefab random = array.GetRandom(ref seed);
			if ((this.FilterMode & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0)
			{
				goto IL_116;
			}
			float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
			if (factor * factor >= num2)
			{
				goto IL_116;
			}
			IL_1EC:
			i++;
			continue;
			IL_116:
			float height = heightMap.GetHeight(normX, normZ);
			Vector3 vector = new Vector3(x2, height, z2);
			Quaternion localRotation = random.Object.transform.localRotation;
			Vector3 localScale = random.Object.transform.localScale;
			random.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
			if (random.ApplyTerrainFilters(vector, localRotation, localScale, null) && random.ApplyTerrainAnchors(ref vector, localRotation, localScale, this.AnchorMode, ((this.FilterMode & global::SpawnFilterMode.TerrainAnchorPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && random.ApplyTerrainChecks(vector, localRotation, localScale, ((this.FilterMode & global::SpawnFilterMode.TerrainCheckPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && random.ApplyWaterChecks(vector, localRotation, localScale) && random.ApplyEnvironmentVolumeChecks(vector, localRotation, localScale))
			{
				global::World.AddPrefab("Decor", random, vector, localRotation, localScale);
				goto IL_1EC;
			}
			goto IL_1EC;
		}
	}

	// Token: 0x04005300 RID: 21248
	public global::SpawnFilter Filter;

	// Token: 0x04005301 RID: 21249
	public string ResourceFolder = string.Empty;

	// Token: 0x04005302 RID: 21250
	public float ObjectDensity = 100f;

	// Token: 0x04005303 RID: 21251
	public global::TerrainAnchorMode AnchorMode;

	// Token: 0x04005304 RID: 21252
	[InspectorFlags]
	public global::SpawnFilterMode FilterMode = (global::SpawnFilterMode)-1;
}
