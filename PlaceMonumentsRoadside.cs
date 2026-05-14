using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000E85 RID: 3717
public class PlaceMonumentsRoadside : global::ProceduralComponent
{
	// Token: 0x0600646F RID: 25711 RVA: 0x002422B8 File Offset: 0x002404B8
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
		foreach (string text in array)
		{
			if (!text.Contains("tunnel-entrance") || global::World.Config.BelowGroundRails)
			{
				global::Prefab<global::MonumentInfo>[] array3 = global::Prefab.Load<global::MonumentInfo>(text, null, null, true, true);
				array3.Shuffle(ref seed);
				list.AddRange(array3);
			}
		}
		global::Prefab<global::MonumentInfo>[] array4 = list.ToArray();
		if (array4 == null || array4.Length == 0)
		{
			return;
		}
		array4.BubbleSort<global::Prefab<global::MonumentInfo>>();
		global::PlaceMonumentsRoadside.SpawnInfoGroup[] array5 = new global::PlaceMonumentsRoadside.SpawnInfoGroup[array4.Length];
		for (int j = 0; j < array4.Length; j++)
		{
			global::Prefab<global::MonumentInfo> prefab = array4[j];
			global::PlaceMonumentsRoadside.SpawnInfoGroup spawnInfoGroup = null;
			for (int k = 0; k < j; k++)
			{
				global::PlaceMonumentsRoadside.SpawnInfoGroup spawnInfoGroup2 = array5[k];
				global::Prefab<global::MonumentInfo> prefab2 = spawnInfoGroup2.prefab;
				if (prefab == prefab2)
				{
					spawnInfoGroup = spawnInfoGroup2;
					break;
				}
			}
			if (spawnInfoGroup == null)
			{
				spawnInfoGroup = new global::PlaceMonumentsRoadside.SpawnInfoGroup();
				spawnInfoGroup.prefab = array4[j];
				spawnInfoGroup.candidates = new List<global::PlaceMonumentsRoadside.SpawnInfo>();
			}
			array5[j] = spawnInfoGroup;
		}
		foreach (global::PlaceMonumentsRoadside.SpawnInfoGroup spawnInfoGroup3 in array5)
		{
			if (!spawnInfoGroup3.processed)
			{
				global::Prefab<global::MonumentInfo> prefab3 = spawnInfoGroup3.prefab;
				global::MonumentInfo component = prefab3.Component;
				if (!(component == null) && (ulong)global::World.Size >= (ulong)((long)component.MinWorldSize))
				{
					int num = 0;
					Vector3 vector = Vector3.zero;
					Vector3 vector2 = Vector3.zero;
					Vector3 zero = Vector3.zero;
					float num2 = 0f;
					foreach (global::TerrainPathConnect terrainPathConnect in prefab3.Object.GetComponentsInChildren<global::TerrainPathConnect>(true))
					{
						if (terrainPathConnect.Type == global::InfrastructureType.Road)
						{
							Vector3 b = terrainPathConnect.transform.position.XZ3D();
							vector += b;
							num2 += b.magnitude;
							if (num == 0)
							{
								vector2 += b;
							}
							if (num == 1)
							{
								vector2 -= b;
							}
							num++;
						}
					}
					vector2 = vector2.normalized;
					global::PlaceMonumentsRoadside.rot90 * vector2;
					if (num > 1)
					{
						vector /= (float)num;
						num2 /= (float)num;
					}
					foreach (global::PathList pathList in global::TerrainMeta.Path.Roads)
					{
						bool flag = false;
						switch (this.RoadType)
						{
						case global::PlaceMonumentsRoadside.RoadMode.SideRoadOrRingRoad:
							flag = (pathList.Hierarchy == 0 || pathList.Hierarchy == 1);
							break;
						case global::PlaceMonumentsRoadside.RoadMode.SideRoad:
							flag = (pathList.Hierarchy == 1);
							break;
						case global::PlaceMonumentsRoadside.RoadMode.RingRoad:
							flag = (pathList.Hierarchy == 0);
							break;
						case global::PlaceMonumentsRoadside.RoadMode.SideRoadOrDesireTrail:
							flag = (pathList.Hierarchy == 1 || pathList.Hierarchy == 2);
							break;
						case global::PlaceMonumentsRoadside.RoadMode.DesireTrail:
							flag = (pathList.Hierarchy == 2);
							break;
						}
						if (flag)
						{
							global::PathInterpolator path = pathList.Path;
							float num3 = 5f;
							float num4 = 5f;
							float num5 = path.StartOffset + num4 + num2;
							float num6 = path.Length - path.EndOffset - num4 - num2;
							for (float num7 = num5; num7 <= num6; num7 += num3)
							{
								float distance = num7 - num2;
								float distance2 = num7 + num2;
								int prevIndex = path.GetPrevIndex(distance);
								int nextIndex = path.GetNextIndex(distance2);
								Vector3 point = path.GetPoint(prevIndex);
								Vector3 point2 = path.GetPoint(nextIndex);
								Vector3 vector3 = (point + point2) * 0.5f;
								Vector3 normalized = (point2 - point).normalized;
								for (int m = -1; m <= 1; m += 2)
								{
									Quaternion quaternion = Quaternion.LookRotation((float)m * normalized.XZ3D());
									Vector3 vector4 = vector3;
									Quaternion quaternion2 = quaternion;
									Vector3 localScale = prefab3.Object.transform.localScale;
									quaternion2 *= Quaternion.LookRotation(vector2);
									vector4 -= quaternion2 * vector;
									global::PlaceMonumentsRoadside.SpawnInfo item = default(global::PlaceMonumentsRoadside.SpawnInfo);
									item.prefab = prefab3;
									item.position = vector4;
									item.rotation = quaternion2;
									item.scale = localScale;
									item.path = path;
									item.pathStartIndex = prevIndex;
									item.pathEndIndex = nextIndex;
									spawnInfoGroup3.candidates.Add(item);
								}
							}
						}
					}
					spawnInfoGroup3.processed = true;
				}
			}
		}
		List<global::PlaceMonumentsRoadside.SpawnInfo> list2 = new List<global::PlaceMonumentsRoadside.SpawnInfo>();
		int num8 = 0;
		List<global::PlaceMonumentsRoadside.SpawnInfo> list3 = new List<global::PlaceMonumentsRoadside.SpawnInfo>();
		for (int n = 0; n < 8; n++)
		{
			int num9 = 0;
			list2.Clear();
			array5.Shuffle(ref seed);
			foreach (global::PlaceMonumentsRoadside.SpawnInfoGroup spawnInfoGroup4 in array5)
			{
				global::Prefab<global::MonumentInfo> prefab4 = spawnInfoGroup4.prefab;
				global::MonumentInfo component2 = prefab4.Component;
				if (!(component2 == null) && (ulong)global::World.Size >= (ulong)((long)component2.MinWorldSize))
				{
					global::DungeonGridInfo dungeonEntrance = component2.DungeonEntrance;
					int num10 = (int)(prefab4.Parameters ? (prefab4.Parameters.Priority + 1) : global::PrefabPriority.Low);
					int num11 = 100000 * num10 * num10 * num10 * num10;
					int num12 = 0;
					int num13 = 0;
					global::PlaceMonumentsRoadside.SpawnInfo item2 = default(global::PlaceMonumentsRoadside.SpawnInfo);
					spawnInfoGroup4.candidates.Shuffle(ref seed);
					for (int num14 = 0; num14 < spawnInfoGroup4.candidates.Count; num14++)
					{
						global::PlaceMonumentsRoadside.SpawnInfo spawnInfo = spawnInfoGroup4.candidates[num14];
						global::PlaceMonumentsRoadside.DistanceInfo distanceInfo = this.GetDistanceInfo(list2, prefab4, spawnInfo.position, spawnInfo.rotation, spawnInfo.scale);
						if (distanceInfo.minDistanceSameType >= (float)this.MinDistanceSameType && distanceInfo.minDistanceDifferentType >= (float)this.MinDistanceDifferentType)
						{
							int num15 = num11;
							if (distanceInfo.minDistanceSameType != 3.4028235E+38f)
							{
								if (this.DistanceSameType == global::PlaceMonumentsRoadside.DistanceMode.Min)
								{
									num15 -= Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
								}
								else if (this.DistanceSameType == global::PlaceMonumentsRoadside.DistanceMode.Max)
								{
									num15 += Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
								}
							}
							if (distanceInfo.minDistanceDifferentType != 3.4028235E+38f)
							{
								if (this.DistanceDifferentType == global::PlaceMonumentsRoadside.DistanceMode.Min)
								{
									num15 -= Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
								}
								else if (this.DistanceDifferentType == global::PlaceMonumentsRoadside.DistanceMode.Max)
								{
									num15 += Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
								}
							}
							if (num15 > num13 && prefab4.ApplyTerrainFilters(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, null) && prefab4.ApplyTerrainAnchors(ref spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, this.Filter) && component2.CheckPlacement(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale))
							{
								if (dungeonEntrance)
								{
									Vector3 vector5 = spawnInfo.position + spawnInfo.rotation * Vector3.Scale(spawnInfo.scale, dungeonEntrance.transform.position);
									Vector3 vector6 = dungeonEntrance.SnapPosition(vector5);
									spawnInfo.position += vector6 - vector5;
									if (!dungeonEntrance.IsValidSpawnPosition(vector6))
									{
										goto IL_81A;
									}
								}
								if (prefab4.ApplyTerrainChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, this.Filter) && prefab4.ApplyWaterChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale) && prefab4.ApplyEnvironmentVolumeChecks(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale) && !prefab4.CheckEnvironmentVolumes(spawnInfo.position, spawnInfo.rotation, spawnInfo.scale, global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels))
								{
									num13 = num15;
									item2 = spawnInfo;
									num12++;
									if (num12 >= 8 || this.DistanceDifferentType == global::PlaceMonumentsRoadside.DistanceMode.Any)
									{
										break;
									}
								}
							}
						}
						IL_81A:;
					}
					if (num13 > 0)
					{
						list2.Add(item2);
						num9 += num13;
					}
					if (this.TargetCount > 0 && list2.Count >= this.TargetCount)
					{
						break;
					}
				}
			}
			if (num9 > num8)
			{
				num8 = num9;
				GenericsUtil.Swap<List<global::PlaceMonumentsRoadside.SpawnInfo>>(ref list2, ref list3);
			}
		}
		foreach (global::PlaceMonumentsRoadside.SpawnInfo spawnInfo2 in list3)
		{
			global::World.AddPrefab("Monument", spawnInfo2.prefab, spawnInfo2.position, spawnInfo2.rotation, spawnInfo2.scale);
		}
		HashSet<global::PathInterpolator> hashSet = new HashSet<global::PathInterpolator>();
		foreach (global::PlaceMonumentsRoadside.SpawnInfo spawnInfo3 in list3)
		{
			spawnInfo3.path.Straighten(spawnInfo3.pathStartIndex, spawnInfo3.pathEndIndex);
			hashSet.Add(spawnInfo3.path);
		}
		foreach (global::PathInterpolator pathInterpolator in hashSet)
		{
			pathInterpolator.RecalculateLength();
		}
	}

	// Token: 0x06006470 RID: 25712 RVA: 0x00242C9C File Offset: 0x00240E9C
	private global::PlaceMonumentsRoadside.DistanceInfo GetDistanceInfo(List<global::PlaceMonumentsRoadside.SpawnInfo> spawns, global::Prefab<global::MonumentInfo> prefab, Vector3 monumentPos, Quaternion monumentRot, Vector3 monumentScale)
	{
		global::PlaceMonumentsRoadside.DistanceInfo distanceInfo = default(global::PlaceMonumentsRoadside.DistanceInfo);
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
			foreach (global::PlaceMonumentsRoadside.SpawnInfo spawnInfo in spawns)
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

	// Token: 0x0400536C RID: 21356
	public global::SpawnFilter Filter;

	// Token: 0x0400536D RID: 21357
	public string ResourceFolder = string.Empty;

	// Token: 0x0400536E RID: 21358
	public int TargetCount;

	// Token: 0x0400536F RID: 21359
	[FormerlySerializedAs("MinDistance")]
	public int MinDistanceSameType = 500;

	// Token: 0x04005370 RID: 21360
	public int MinDistanceDifferentType;

	// Token: 0x04005371 RID: 21361
	[FormerlySerializedAs("MinSize")]
	public int MinWorldSize;

	// Token: 0x04005372 RID: 21362
	[Tooltip("Distance to monuments of the same type")]
	public global::PlaceMonumentsRoadside.DistanceMode DistanceSameType = global::PlaceMonumentsRoadside.DistanceMode.Max;

	// Token: 0x04005373 RID: 21363
	[Tooltip("Distance to monuments of a different type")]
	public global::PlaceMonumentsRoadside.DistanceMode DistanceDifferentType;

	// Token: 0x04005374 RID: 21364
	public global::PlaceMonumentsRoadside.RoadMode RoadType;

	// Token: 0x04005375 RID: 21365
	public const int GroupCandidates = 8;

	// Token: 0x04005376 RID: 21366
	public const int IndividualCandidates = 8;

	// Token: 0x04005377 RID: 21367
	public static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);

	// Token: 0x02000E86 RID: 3718
	public struct SpawnInfo
	{
		// Token: 0x04005378 RID: 21368
		public global::Prefab<global::MonumentInfo> prefab;

		// Token: 0x04005379 RID: 21369
		public Vector3 position;

		// Token: 0x0400537A RID: 21370
		public Quaternion rotation;

		// Token: 0x0400537B RID: 21371
		public Vector3 scale;

		// Token: 0x0400537C RID: 21372
		public global::PathInterpolator path;

		// Token: 0x0400537D RID: 21373
		public int pathStartIndex;

		// Token: 0x0400537E RID: 21374
		public int pathEndIndex;
	}

	// Token: 0x02000E87 RID: 3719
	public class SpawnInfoGroup
	{
		// Token: 0x0400537F RID: 21375
		public bool processed;

		// Token: 0x04005380 RID: 21376
		public global::Prefab<global::MonumentInfo> prefab;

		// Token: 0x04005381 RID: 21377
		public List<global::PlaceMonumentsRoadside.SpawnInfo> candidates;
	}

	// Token: 0x02000E88 RID: 3720
	private struct DistanceInfo
	{
		// Token: 0x04005382 RID: 21378
		public float minDistanceSameType;

		// Token: 0x04005383 RID: 21379
		public float maxDistanceSameType;

		// Token: 0x04005384 RID: 21380
		public float minDistanceDifferentType;

		// Token: 0x04005385 RID: 21381
		public float maxDistanceDifferentType;
	}

	// Token: 0x02000E89 RID: 3721
	public enum DistanceMode
	{
		// Token: 0x04005387 RID: 21383
		Any,
		// Token: 0x04005388 RID: 21384
		Min,
		// Token: 0x04005389 RID: 21385
		Max
	}

	// Token: 0x02000E8A RID: 3722
	public enum RoadMode
	{
		// Token: 0x0400538B RID: 21387
		SideRoadOrRingRoad,
		// Token: 0x0400538C RID: 21388
		SideRoad,
		// Token: 0x0400538D RID: 21389
		RingRoad,
		// Token: 0x0400538E RID: 21390
		SideRoadOrDesireTrail,
		// Token: 0x0400538F RID: 21391
		DesireTrail
	}
}
