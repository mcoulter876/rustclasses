using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000E62 RID: 3682
public struct GenerateSpawnPoints : IJob
{
	// Token: 0x0600642A RID: 25642 RVA: 0x0023E584 File Offset: 0x0023C784
	public void Execute()
	{
		int num = 0;
		while (this.spawnPoints.Length < this.targetCount && num < 10000)
		{
			num++;
			bool flag;
			float3 position;
			quaternion rotation;
			global::GenerateSpawnPoints.GetSpawnPoint(ref this.seed, this.terrainSpawnBounds, this.spawnPoints, this.minDistanceFromOtherEntities, out flag, out position, out rotation);
			if (flag)
			{
				global::PlaceEntitiesOffshore.SpawnPoint spawnPoint = default(global::PlaceEntitiesOffshore.SpawnPoint);
				spawnPoint.position = position;
				spawnPoint.rotation = rotation;
				this.spawnPoints.Add(spawnPoint);
			}
		}
	}

	// Token: 0x0600642B RID: 25643 RVA: 0x0023E600 File Offset: 0x0023C800
	private static void GetSpawnPoint(ref uint seed, in global::PlaceEntitiesOffshore.TerrainSpawnBounds terrainSpawnBounds, in NativeList<global::PlaceEntitiesOffshore.SpawnPoint> existingSpawnPoints, in float minDistanceFromOtherEntities, out bool valid, out float3 position, out quaternion rotation)
	{
		float x = 0f;
		float z = 0f;
		switch (seed % 4U)
		{
		case 0U:
			x = SeedRandom.Range(ref seed, terrainSpawnBounds.leftOuterX, terrainSpawnBounds.leftInnerX);
			z = SeedRandom.Range(ref seed, terrainSpawnBounds.bottomOuterZ, terrainSpawnBounds.topOuterZ);
			break;
		case 1U:
			x = SeedRandom.Range(ref seed, terrainSpawnBounds.rightInnerX, terrainSpawnBounds.rightOuterX);
			z = SeedRandom.Range(ref seed, terrainSpawnBounds.bottomOuterZ, terrainSpawnBounds.topOuterZ);
			break;
		case 2U:
			x = SeedRandom.Range(ref seed, terrainSpawnBounds.leftOuterX, terrainSpawnBounds.rightOuterX);
			z = SeedRandom.Range(ref seed, terrainSpawnBounds.bottomOuterZ, terrainSpawnBounds.bottomInnerZ);
			break;
		case 3U:
			x = SeedRandom.Range(ref seed, terrainSpawnBounds.leftOuterX, terrainSpawnBounds.rightOuterX);
			z = SeedRandom.Range(ref seed, terrainSpawnBounds.topInnerZ, terrainSpawnBounds.topOuterZ);
			break;
		}
		float x2 = SeedRandom.Range(ref seed, 0f, 360f);
		position = new float3(x, 0f, z);
		rotation = quaternion.Euler(0f, math.radians(x2), 0f, math.RotationOrder.ZXY);
		valid = true;
		NativeList<global::PlaceEntitiesOffshore.SpawnPoint> nativeList = existingSpawnPoints;
		using (NativeArray<global::PlaceEntitiesOffshore.SpawnPoint>.Enumerator enumerator = nativeList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (math.distance(enumerator.Current.position, position) < minDistanceFromOtherEntities)
				{
					valid = false;
					break;
				}
			}
		}
	}

	// Token: 0x040052B6 RID: 21174
	public NativeList<global::PlaceEntitiesOffshore.SpawnPoint> spawnPoints;

	// Token: 0x040052B7 RID: 21175
	public int targetCount;

	// Token: 0x040052B8 RID: 21176
	public uint seed;

	// Token: 0x040052B9 RID: 21177
	public global::PlaceEntitiesOffshore.TerrainSpawnBounds terrainSpawnBounds;

	// Token: 0x040052BA RID: 21178
	public float minDistanceFromOtherEntities;
}
