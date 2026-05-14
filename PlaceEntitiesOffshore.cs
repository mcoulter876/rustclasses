using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000E70 RID: 3696
public class PlaceEntitiesOffshore : global::ProceduralComponent
{
	// Token: 0x06006452 RID: 25682 RVA: 0x00240130 File Offset: 0x0023E330
	public override void Process(uint seed)
	{
		if (global::World.Size < this.minWorldSize)
		{
			return;
		}
		float3 @float = global::TerrainMeta.Position;
		float3 float2 = global::TerrainMeta.Size;
		global::PlaceEntitiesOffshore.TerrainSpawnBounds terrainSpawnBounds;
		global::PlaceEntitiesOffshore.GetTerrainSpawnBounds(@float, float2, this.minDistanceFromTerrain, this.maxDistanceFromTerrain, out terrainSpawnBounds);
		using (NativeList<global::PlaceEntitiesOffshore.SpawnPoint> spawnPoints = new NativeList<global::PlaceEntitiesOffshore.SpawnPoint>(this.targetCount, Allocator.TempJob))
		{
			global::GenerateSpawnPoints jobData = new global::GenerateSpawnPoints
			{
				spawnPoints = spawnPoints,
				targetCount = this.targetCount,
				seed = seed,
				terrainSpawnBounds = terrainSpawnBounds,
				minDistanceFromOtherEntities = this.minDistanceFromOtherEntities
			};
			jobData.Schedule(default(JobHandle)).Complete();
			this.PlacePrefabs(jobData.spawnPoints);
		}
	}

	// Token: 0x06006453 RID: 25683 RVA: 0x00240214 File Offset: 0x0023E414
	public static void GetTerrainSpawnBounds(in float3 terrainPosition, in float3 terrainSize, in float maxDistance, in float minDistance, out global::PlaceEntitiesOffshore.TerrainSpawnBounds bounds)
	{
		bounds.leftOuterX = terrainPosition.x - maxDistance;
		bounds.leftInnerX = terrainPosition.x - minDistance;
		bounds.rightInnerX = terrainPosition.x + terrainSize.x + minDistance;
		bounds.rightOuterX = terrainPosition.x + terrainSize.x + maxDistance;
		bounds.bottomOuterZ = terrainPosition.z - maxDistance;
		bounds.bottomInnerZ = terrainPosition.z - minDistance;
		bounds.topInnerZ = terrainPosition.z + terrainSize.z + minDistance;
		bounds.topOuterZ = terrainPosition.z + terrainSize.z + maxDistance;
	}

	// Token: 0x06006454 RID: 25684 RVA: 0x002402C0 File Offset: 0x0023E4C0
	private unsafe void PlacePrefabs(in NativeList<global::PlaceEntitiesOffshore.SpawnPoint> spawnPoints)
	{
		int length = spawnPoints.Length;
		Span<Vector3> span;
		Span<Quaternion> span2;
		checked
		{
			span = new Span<Vector3>(stackalloc byte[unchecked((UIntPtr)length) * (UIntPtr)sizeof(Vector3)], length);
			length = spawnPoints.Length;
			span2 = new Span<Quaternion>(stackalloc byte[unchecked((UIntPtr)length) * (UIntPtr)sizeof(Quaternion)], length);
		}
		for (int i = 0; i < spawnPoints.Length; i++)
		{
			ref Vector3 ptr = ref span[i];
			NativeList<global::PlaceEntitiesOffshore.SpawnPoint> nativeList = spawnPoints;
			ptr = nativeList[i].position;
			ref Quaternion ptr2 = ref span2[i];
			nativeList = spawnPoints;
			ptr2 = nativeList[i].rotation;
		}
		UnityEngine.Object.InstantiateAsync<GameObject>(new GameObject("TestEntityOffshore"), spawnPoints.Length, span, span2);
	}

	// Token: 0x04005305 RID: 21253
	[SerializeField]
	private global::GameObjectRef prefab;

	// Token: 0x04005306 RID: 21254
	[SerializeField]
	private float minWorldSize;

	// Token: 0x04005307 RID: 21255
	[SerializeField]
	private int targetCount;

	// Token: 0x04005308 RID: 21256
	[SerializeField]
	private float minDistanceFromTerrain = 100f;

	// Token: 0x04005309 RID: 21257
	[SerializeField]
	private float maxDistanceFromTerrain = 500f;

	// Token: 0x0400530A RID: 21258
	[SerializeField]
	private float minDistanceFromOtherEntities = 100f;

	// Token: 0x0400530B RID: 21259
	public const int Attempts = 10000;

	// Token: 0x02000E71 RID: 3697
	public struct SpawnPoint
	{
		// Token: 0x0400530C RID: 21260
		public float3 position;

		// Token: 0x0400530D RID: 21261
		public quaternion rotation;
	}

	// Token: 0x02000E72 RID: 3698
	public struct TerrainSpawnBounds
	{
		// Token: 0x0400530E RID: 21262
		public float leftOuterX;

		// Token: 0x0400530F RID: 21263
		public float leftInnerX;

		// Token: 0x04005310 RID: 21264
		public float rightInnerX;

		// Token: 0x04005311 RID: 21265
		public float rightOuterX;

		// Token: 0x04005312 RID: 21266
		public float bottomOuterZ;

		// Token: 0x04005313 RID: 21267
		public float bottomInnerZ;

		// Token: 0x04005314 RID: 21268
		public float topInnerZ;

		// Token: 0x04005315 RID: 21269
		public float topOuterZ;
	}
}
