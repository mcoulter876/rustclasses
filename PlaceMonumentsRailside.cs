using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000E7F RID: 3711
public class PlaceMonumentsRailside : global::ProceduralComponent
{
	// Token: 0x06006466 RID: 25702 RVA: 0x002415E8 File Offset: 0x0023F7E8
	public override void Process(uint seed)
	{
		string[] array = (from folder in this.ResourceFolder.Split(',', StringSplitOptions.None)
		select "assets/bundled/prefabs/autospawn/" + folder + "/").ToArray<string>();
		if (global::World.Networked)
		{
			global::World.Spawn("Monument", array);
			return;
		}
		if ((ulong)global::World.Size < (ulong)((long)this.MinWorldSize))
		{
			return;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		List<global::Prefab<global::MonumentInfo>> list = new List<global::Prefab<global::MonumentInfo>>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			global::Prefab<global::MonumentInfo>[] array3 = global::Prefab.Load<global::MonumentInfo>(array2[i], null, null, true, true);
			array3.Shuffle(ref seed);
			list.AddRange(array3);
		}
		global::Prefab<global::MonumentInfo>[] array4 = list.ToArray();
		if (array4 == null || array4.Length == 0)
		{
			return;
		}
		array4.BubbleSort<global::Prefab<global::MonumentInfo>>();
		global::PlaceMonumentsRailside.SpawnInfoGroup[] array5 = new global::PlaceMonumentsRailside.SpawnInfoGroup[array4.Length];
		for (int j = 0; j < array4.Length; j++)
		{
			global::Prefab<global::MonumentInfo> prefab = array4[j];
			global::PlaceMonumentsRailside.SpawnInfoGroup spawnInfoGroup = null;
			for (int k = 0; k < j; k++)
			{
				global::PlaceMonumentsRailside.SpawnInfoGroup spawnInfoGroup2 = array5[k];
				global::Prefab<global::MonumentInfo> prefab2 = spawnInfoGroup2.prefab;
				if (prefab == prefab2)
				{
					spawnInfoGroup = spawnInfoGroup2;
					break;
				}
			}
			if (spawnInfoGroup == null)
			{
				spawnInfoGroup = new global::PlaceMonumentsRailside.SpawnInfoGroup();
				spawnInfoGroup.prefab = array4[j];
				spawnInfoGroup.candidates = new List<global::PlaceMonumentsRailside.SpawnInfo>();
			}
			array5[j] = spawnInfoGroup;
		}
		foreach (global::PlaceMonumentsRailside.SpawnInfoGroup spawnInfoGroup3 in array5)
		{
			if (!spawnInfoGroup3.processed)
			{
				global::Prefab<global::MonumentInfo> prefab3 = spawnInfoGroup3.prefab;
				global::MonumentInfo component = prefab3.Component;
				if (!(component == null) && (ulong)global::World.Size >= (ulong)((long)component.MinWorldSize))
				{
					int num = 0;
					Vector3 a = Vector3.zero;
					Vector3 b = Vector3.zero;
					Vector3 a2 = Vector3.zero;
					foreach (global::TerrainPathConnect terrainPathConnect in prefab3.Object.GetComponentsInChildren<global::TerrainPathConnect>(true))
					{
						if (terrainPathConnect.Type == global::InfrastructureType.Rail)
						{
							if (num == 0)
							{
								b = terrainPathConnect.transform.position;
							}
							else if (num == 1)
							{
								a2 = terrainPathConnect.transform.position;
							}
							a += terrainPathConnect.transform.position;
							num++;
						}
					}
					Vector3 normalized = (a2 - b).normalized;
					Vector3 normalized2 = (global::PlaceMonumentsRailside.rot90 * normalized).normalized;
					if (num > 1)
					{
						a /= (float)num;
					}
					foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
					{
						global::PathInterpolator path = pathList.Path;
						float num2 = (float)(this.TangentInterval / 2);
						float num3 = 5f;
						float num4 = 5f;
						float num5 = path.StartOffset + num4;
						float num6 = path.Length - path.EndOffset - num4;
						for (float num7 = num5; num7 <= num6; num7 += num3)
						{
							Vector3 vector = pathList.Spline ? path.GetPointCubicHermite(num7) : path.GetPoint(num7);
							Vector3 normalized3 = (path.GetPoint(num7 + num2) - path.GetPoint(num7 - num2)).normalized;
							for (int m = Mathf.RoundToInt((float)this.PositionOffset); m <= Mathf.CeilToInt((float)this.PositionOffset * 1.5f); m += 25)
							{
								for (int n = -1; n <= 1; n += 2)
								{
									Quaternion quaternion = Quaternion.LookRotation((float)n * normalized3.XZ3D());
									Vector3 vector2 = vector;
									Quaternion quaternion2 = quaternion;
									Vector3 localScale = prefab3.Object.transform.localScale;
									quaternion2 *= Quaternion.LookRotation(normalized);
									vector2 -= quaternion2 * (a + (float)m * normalized2);
									if (this.GetDistanceToAboveGroundRail(vector2) >= (float)this.PositionOffset * 0.5f)
									{
										global::PlaceMonumentsRailside.SpawnInfo item = default(global::PlaceMonumentsRailside.SpawnInfo);
										item.prefab = prefab3;
										item.position = vector2;
										item.rotation = quaternion2;
										item.scale = localScale;
										spawnInfoGroup3.candidates.Add(item);
									}
								}
							}
						}
					}
					spawnInfoGroup3.processed = true;
				}
			}
		}
		List<global::PlaceMonumentsRailside.SpawnInfo> list2 = new List<global::PlaceMonumentsRailside.SpawnInfo>();
		int num8 = 0;
		List<global::PlaceMonumentsRailside.SpawnInfo> list3 = new List<global::PlaceMonumentsRailside.SpawnInfo>();
		for (int num9 = 0; num9 < 8; num9++)
		{
			int num10 = 0;
			list2.Clear();
			array5.Shuffle(ref seed);
			foreach (global::PlaceMonumentsRailside.SpawnInfoGroup spawnInfoGroup4 in array5)
			{
				global::Prefab<global::MonumentInfo> prefab4 = spawnInfoGroup4.prefab;
				global::MonumentInfo component2 = prefab4.Component;
				if (!(component2 == null) && (ulong)global::World.Size >= (ulong)((long)component2.MinWorldSize))
				{
					global::DungeonGridInfo dungeonEntrance = component2.DungeonEntrance;
					int num11 = (int)(prefab4.Parameters ? (prefab4.Parameters.Priority + 1) : global::PrefabPriority.Low);
					int num12 = 100000 * num11 * num11 * num11 * num11;
					int num13 = 0;
					int num14 = 0;
					global::PlaceMonumentsRailside.SpawnInfo item2 = default(global::PlaceMonumentsRailside.SpawnInfo);
					spawnInfoGroup4.candidates.Shuffle(ref seed);
					for (int num15 = 0; num15 < spawnInfoGroup4.candidates.Count; num15++)
					{
						global::PlaceMonumentsRailside.SpawnInfo spawnInfo = spawnInfoGroup4.candidates[num15];
						global::PlaceMonumentsRailside.DistanceInfo distanceInfo = this.GetDistanceInfo(list2, prefab4, spawnInfo.position, spawnInfo.rotation, spawnInfo.scale);
						if (distanceInfo.minDistanceSameType >= (float)this.MinDistanceSameType && distanceInfo.minDistanceDifferentType >= (float)this.MinDistanceDifferentType)
						{
							int num16 = num12;
							if (distanceInfo.minDistanceSameType != 3.4028235E+38f)
							{
								if (this.DistanceSameType == global::PlaceMonumentsRailside.DistanceMode.Min)
								{
									num16 -= Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
								}
								else if (this.DistanceSameType == global::PlaceMonumentsRailside.DistanceMode.Max)
								{
									num16 += Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
								}
							}
							if (distanceInfo.minDistanceDifferentType != 3.4028235E+38f)
							{
								if (this.DistanceDifferentType == global::PlaceMonumentsRailside.DistanceMode.Min)
								{
									num16 -= Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
								}
								else if (this.DistanceDifferentType == global::PlaceMonumentsRailside.DistanceMode.Max)
								{
									num16 += Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
								}
							}
							if (!component2.CheckPlacement(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale))
							{
								num16 /= 2;
							}
							if (num16 > num14 && prefab4.ApplyTerrainFilters(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, null) && prefab4.ApplyTerrainAnchors(ref spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, this.Filter))
							{
								if (dungeonEntrance)
								{
									Vector3 vector3 = spawnInfo.position + spawnInfo.rotation * Vector3.Scale(spawnInfo.scale, dungeonEntrance.transform.position);
									Vector3 vector4 = dungeonEntrance.SnapPosition(vector3);
									spawnInfo.position += vector4 - vector3;
									if (!dungeonEntrance.IsValidSpawnPosition(vector4))
									{
										goto IL_795;
									}
								}
								if (prefab4.ApplyTerrainChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, this.Filter) && prefab4.ApplyWaterChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale) && prefab4.ApplyEnvironmentVolumeChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale) && !prefab4.CheckEnvironmentVolumes(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels))
								{
									num14 = num16;
									item2 = spawnInfo;
									num13++;
									if (num13 >= 8 || this.DistanceDifferentType == global::PlaceMonumentsRailside.DistanceMode.Any)
									{
										break;
									}
								}
							}
						}
						IL_795:;
					}
					if (num14 > 0)
					{
						list2.Add(item2);
						num10 += num14;
					}
					if (this.TargetCount > 0 && list2.Count >= this.TargetCount)
					{
						break;
					}
				}
			}
			if (num10 > num8)
			{
				num8 = num10;
				GenericsUtil.Swap<List<global::PlaceMonumentsRailside.SpawnInfo>>(ref list2, ref list3);
			}
		}
		foreach (global::PlaceMonumentsRailside.SpawnInfo spawnInfo2 in list3)
		{
			global::World.AddPrefab("Monument", spawnInfo2.prefab, spawnInfo2.position, spawnInfo2.rotation, spawnInfo2.scale);
		}
	}

	// Token: 0x06006467 RID: 25703 RVA: 0x00241E8C File Offset: 0x0024008C
	private global::PlaceMonumentsRailside.DistanceInfo GetDistanceInfo(List<global::PlaceMonumentsRailside.SpawnInfo> spawns, global::Prefab<global::MonumentInfo> prefab, Vector3 monumentPos, Quaternion monumentRot, Vector3 monumentScale)
	{
		global::PlaceMonumentsRailside.DistanceInfo distanceInfo = default(global::PlaceMonumentsRailside.DistanceInfo);
		distanceInfo.minDistanceDifferentType = float.MaxValue;
		distanceInfo.maxDistanceDifferentType = float.MinValue;
		distanceInfo.minDistanceSameType = float.MaxValue;
		distanceInfo.maxDistanceSameType = float.MinValue;
		OBB obb = new OBB(monumentPos, monumentScale, monumentRot, prefab.Component.Bounds);
		if (global::TerrainMeta.Path != null)
		{
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				if (!prefab.Component.HasDungeonLink || (!monumentInfo.HasDungeonLink && monumentInfo.WantsDungeonLink))
				{
					float num = monumentInfo.SqrDistance(obb);
					if (num < distanceInfo.minDistanceDifferentType)
					{
						distanceInfo.minDistanceDifferentType = num;
					}
					if (num > distanceInfo.maxDistanceDifferentType)
					{
						distanceInfo.maxDistanceDifferentType = num;
					}
				}
			}
			if (distanceInfo.minDistanceDifferentType != 3.4028235E+38f)
			{
				distanceInfo.minDistanceDifferentType = Mathf.Sqrt(distanceInfo.minDistanceDifferentType);
			}
			if (distanceInfo.maxDistanceDifferentType != -3.4028235E+38f)
			{
				distanceInfo.maxDistanceDifferentType = Mathf.Sqrt(distanceInfo.maxDistanceDifferentType);
			}
		}
		if (spawns != null)
		{
			foreach (global::PlaceMonumentsRailside.SpawnInfo spawnInfo in spawns)
			{
				float num2 = new OBB(spawnInfo.position, spawnInfo.scale, spawnInfo.rotation, spawnInfo.prefab.Component.Bounds).SqrDistance(obb);
				if (num2 < distanceInfo.minDistanceSameType)
				{
					distanceInfo.minDistanceSameType = num2;
				}
				if (num2 > distanceInfo.maxDistanceSameType)
				{
					distanceInfo.maxDistanceSameType = num2;
				}
			}
			if (prefab.Component.HasDungeonLink)
			{
				foreach (global::MonumentInfo monumentInfo2 in global::TerrainMeta.Path.Monuments)
				{
					if (monumentInfo2.HasDungeonLink || !monumentInfo2.WantsDungeonLink)
					{
						float num3 = monumentInfo2.SqrDistance(obb);
						if (num3 < distanceInfo.minDistanceSameType)
						{
							distanceInfo.minDistanceSameType = num3;
						}
						if (num3 > distanceInfo.maxDistanceSameType)
						{
							distanceInfo.maxDistanceSameType = num3;
						}
					}
				}
				foreach (global::DungeonGridInfo dungeonGridInfo in global::TerrainMeta.Path.DungeonGridEntrances)
				{
					float num4 = dungeonGridInfo.SqrDistance(monumentPos);
					if (num4 < distanceInfo.minDistanceSameType)
					{
						distanceInfo.minDistanceSameType = num4;
					}
					if (num4 > distanceInfo.maxDistanceSameType)
					{
						distanceInfo.maxDistanceSameType = num4;
					}
				}
			}
			if (distanceInfo.minDistanceSameType != 3.4028235E+38f)
			{
				distanceInfo.minDistanceSameType = Mathf.Sqrt(distanceInfo.minDistanceSameType);
			}
			if (distanceInfo.maxDistanceSameType != -3.4028235E+38f)
			{
				distanceInfo.maxDistanceSameType = Mathf.Sqrt(distanceInfo.maxDistanceSameType);
			}
		}
		return distanceInfo;
	}

	// Token: 0x06006468 RID: 25704 RVA: 0x002421A0 File Offset: 0x002403A0
	private float GetDistanceToAboveGroundRail(Vector3 pos)
	{
		float num = float.MaxValue;
		if (global::TerrainMeta.Path)
		{
			foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
			{
				foreach (Vector3 a in pathList.Path.Points)
				{
					num = Mathf.Min(num, Vector3Ex.Distance2D(a, pos));
				}
			}
		}
		return num;
	}

	// Token: 0x0400534E RID: 21326
	public global::SpawnFilter Filter;

	// Token: 0x0400534F RID: 21327
	public string ResourceFolder = string.Empty;

	// Token: 0x04005350 RID: 21328
	public int TargetCount;

	// Token: 0x04005351 RID: 21329
	public int PositionOffset = 100;

	// Token: 0x04005352 RID: 21330
	public int TangentInterval = 100;

	// Token: 0x04005353 RID: 21331
	[FormerlySerializedAs("MinDistance")]
	public int MinDistanceSameType = 500;

	// Token: 0x04005354 RID: 21332
	public int MinDistanceDifferentType;

	// Token: 0x04005355 RID: 21333
	[FormerlySerializedAs("MinSize")]
	public int MinWorldSize;

	// Token: 0x04005356 RID: 21334
	[Tooltip("Distance to monuments of the same type")]
	public global::PlaceMonumentsRailside.DistanceMode DistanceSameType = global::PlaceMonumentsRailside.DistanceMode.Max;

	// Token: 0x04005357 RID: 21335
	[Tooltip("Distance to monuments of a different type")]
	public global::PlaceMonumentsRailside.DistanceMode DistanceDifferentType;

	// Token: 0x04005358 RID: 21336
	private const int GroupCandidates = 8;

	// Token: 0x04005359 RID: 21337
	private const int IndividualCandidates = 8;

	// Token: 0x0400535A RID: 21338
	private static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);

	// Token: 0x02000E80 RID: 3712
	private struct SpawnInfo
	{
		// Token: 0x0400535B RID: 21339
		public global::Prefab<global::MonumentInfo> prefab;

		// Token: 0x0400535C RID: 21340
		public Vector3 position;

		// Token: 0x0400535D RID: 21341
		public Quaternion rotation;

		// Token: 0x0400535E RID: 21342
		public Vector3 scale;
	}

	// Token: 0x02000E81 RID: 3713
	private class SpawnInfoGroup
	{
		// Token: 0x0400535F RID: 21343
		public bool processed;

		// Token: 0x04005360 RID: 21344
		public global::Prefab<global::MonumentInfo> prefab;

		// Token: 0x04005361 RID: 21345
		public List<global::PlaceMonumentsRailside.SpawnInfo> candidates;
	}

	// Token: 0x02000E82 RID: 3714
	private struct DistanceInfo
	{
		// Token: 0x04005362 RID: 21346
		public float minDistanceSameType;

		// Token: 0x04005363 RID: 21347
		public float maxDistanceSameType;

		// Token: 0x04005364 RID: 21348
		public float minDistanceDifferentType;

		// Token: 0x04005365 RID: 21349
		public float maxDistanceDifferentType;
	}

	// Token: 0x02000E83 RID: 3715
	public enum DistanceMode
	{
		// Token: 0x04005367 RID: 21351
		Any,
		// Token: 0x04005368 RID: 21352
		Min,
		// Token: 0x04005369 RID: 21353
		Max
	}
}
