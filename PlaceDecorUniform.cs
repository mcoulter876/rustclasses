using System;
using UnityEngine;

// Token: 0x02000E6D RID: 3693
public class PlaceDecorUniform : global::ProceduralComponent
{
	// Token: 0x0600644C RID: 25676 RVA: 0x0023F9D0 File Offset: 0x0023DBD0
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
		float x = position.x;
		float z = position.z;
		float num = position.x + size.x;
		float num2 = position.z + size.z;
		for (float num3 = z; num3 < num2; num3 += this.ObjectDistance)
		{
			float num4 = x;
			while (num4 < num)
			{
				float x2 = num4 + SeedRandom.Range(ref seed, -this.ObjectDithering, this.ObjectDithering);
				float z2 = num3 + SeedRandom.Range(ref seed, -this.ObjectDithering, this.ObjectDithering);
				float normX = global::TerrainMeta.NormalizeX(x2);
				float normZ = global::TerrainMeta.NormalizeZ(z2);
				float num5 = SeedRandom.Value(ref seed);
				global::Prefab random = array.GetRandom(ref seed);
				if ((this.FilterMode & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0)
				{
					goto IL_116;
				}
				float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
				if (factor * factor >= num5)
				{
					goto IL_116;
				}
				IL_1EC:
				num4 += this.ObjectDistance;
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
	}

	// Token: 0x040052F4 RID: 21236
	public global::SpawnFilter Filter;

	// Token: 0x040052F5 RID: 21237
	public string ResourceFolder = string.Empty;

	// Token: 0x040052F6 RID: 21238
	public float ObjectDistance = 10f;

	// Token: 0x040052F7 RID: 21239
	public float ObjectDithering = 5f;

	// Token: 0x040052F8 RID: 21240
	public global::TerrainAnchorMode AnchorMode;

	// Token: 0x040052F9 RID: 21241
	[InspectorFlags]
	public global::SpawnFilterMode FilterMode = (global::SpawnFilterMode)-1;
}
