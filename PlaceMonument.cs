using System;
using UnityEngine;

// Token: 0x02000E74 RID: 3700
public class PlaceMonument : global::ProceduralComponent
{
	// Token: 0x06006458 RID: 25688 RVA: 0x002403D0 File Offset: 0x0023E5D0
	public override void Process(uint seed)
	{
		if (!this.Monument.isValid)
		{
			return;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float x = position.x;
		float z = position.z;
		float max = position.x + size.x;
		float max2 = position.z + size.z;
		global::PlaceMonument.SpawnInfo spawnInfo = default(global::PlaceMonument.SpawnInfo);
		int num = int.MinValue;
		global::Prefab<global::MonumentInfo> prefab = global::Prefab.Load<global::MonumentInfo>(this.Monument.resourceID, null, null);
		for (int i = 0; i < 10000; i++)
		{
			float x2 = SeedRandom.Range(ref seed, x, max);
			float z2 = SeedRandom.Range(ref seed, z, max2);
			float normX = global::TerrainMeta.NormalizeX(x2);
			float normZ = global::TerrainMeta.NormalizeZ(z2);
			float num2 = SeedRandom.Value(ref seed);
			float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
			if (factor * factor >= num2)
			{
				float height = heightMap.GetHeight(normX, normZ);
				Vector3 vector = new Vector3(x2, height, z2);
				Quaternion localRotation = prefab.Object.transform.localRotation;
				Vector3 localScale = prefab.Object.transform.localScale;
				prefab.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
				if ((!prefab.Component || prefab.Component.CheckPlacement(vector, localRotation, localScale)) && prefab.ApplyTerrainFilters(vector, localRotation, localScale, null) && prefab.ApplyTerrainAnchors(ref vector, localRotation, localScale, this.Filter) && prefab.ApplyTerrainChecks(vector, localRotation, localScale, this.Filter) && prefab.ApplyWaterChecks(vector, localRotation, localScale) && !prefab.CheckEnvironmentVolumes(vector, localRotation, localScale, global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels))
				{
					global::PlaceMonument.SpawnInfo spawnInfo2 = default(global::PlaceMonument.SpawnInfo);
					spawnInfo2.prefab = prefab;
					spawnInfo2.position = vector;
					spawnInfo2.rotation = localRotation;
					spawnInfo2.scale = localScale;
					int num3 = -Mathf.RoundToInt(vector.Magnitude2D());
					if (num3 > num)
					{
						num = num3;
						spawnInfo = spawnInfo2;
					}
				}
			}
		}
		if (num != -2147483648)
		{
			global::World.AddPrefab("Monument", spawnInfo.prefab, spawnInfo.position, spawnInfo.rotation, spawnInfo.scale);
		}
	}

	// Token: 0x04005316 RID: 21270
	public global::SpawnFilter Filter;

	// Token: 0x04005317 RID: 21271
	public global::GameObjectRef Monument;

	// Token: 0x04005318 RID: 21272
	private const int Attempts = 10000;

	// Token: 0x02000E75 RID: 3701
	public struct SpawnInfo
	{
		// Token: 0x04005319 RID: 21273
		public global::Prefab prefab;

		// Token: 0x0400531A RID: 21274
		public Vector3 position;

		// Token: 0x0400531B RID: 21275
		public Quaternion rotation;

		// Token: 0x0400531C RID: 21276
		public Vector3 scale;
	}
}
