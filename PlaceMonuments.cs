using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000E76 RID: 3702
public class PlaceMonuments : global::ProceduralComponent
{
	// Token: 0x0600645A RID: 25690 RVA: 0x00240604 File Offset: 0x0023E804
	public override void Process(uint seed)
	{
		if (this.NexusOnly && !global::World.Nexus)
		{
			return;
		}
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
		global::PathFinder pathFinder = null;
		List<global::PathFinder.Point> endList = null;
		List<global::Prefab<global::MonumentInfo>> list = new List<global::Prefab<global::MonumentInfo>>();
		foreach (string text in array)
		{
			if (!text.Contains("underwater_lab") || global::World.Config.UnderwaterLabs)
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
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float x = position.x;
		float z = position.z;
		float max = position.x + size.x;
		float max2 = position.z + size.z;
		List<global::PlaceMonuments.SpawnInfo> list2 = new List<global::PlaceMonuments.SpawnInfo>();
		int num = 0;
		List<global::PlaceMonuments.SpawnInfo> list3 = new List<global::PlaceMonuments.SpawnInfo>();
		int num2 = Mathf.RoundToInt((float)this.TargetCount * this.TargetCountWorldSizeMultiplier.Evaluate(global::World.Size));
		for (int j = 0; j < 8; j++)
		{
			int num3 = 0;
			list2.Clear();
			foreach (global::Prefab<global::MonumentInfo> prefab in array4)
			{
				global::MonumentInfo component = prefab.Component;
				if (!(component == null) && (ulong)global::World.Size >= (ulong)((long)component.MinWorldSize))
				{
					global::DungeonGridInfo dungeonEntrance = component.DungeonEntrance;
					int num4 = (int)(prefab.Parameters ? (prefab.Parameters.Priority + 1) : global::PrefabPriority.Low);
					int num5 = 100000 * num4 * num4 * num4 * num4;
					int num6 = 0;
					int num7 = 0;
					global::PlaceMonuments.SpawnInfo item = default(global::PlaceMonuments.SpawnInfo);
					for (int k = 0; k < 10000; k++)
					{
						float x2 = SeedRandom.Range(ref seed, x, max);
						float z2 = SeedRandom.Range(ref seed, z, max2);
						float normX = global::TerrainMeta.NormalizeX(x2);
						float normZ = global::TerrainMeta.NormalizeZ(z2);
						float num8 = SeedRandom.Value(ref seed);
						float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
						if (factor * factor >= num8)
						{
							float height = heightMap.GetHeight(normX, normZ);
							Vector3 vector = new Vector3(x2, height, z2);
							Quaternion localRotation = prefab.Object.transform.localRotation;
							Vector3 localScale = prefab.Object.transform.localScale;
							Vector3 vector2 = vector;
							prefab.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
							global::PlaceMonuments.DistanceInfo distanceInfo = this.GetDistanceInfo(list2, prefab, vector, localRotation, localScale, vector2);
							if (distanceInfo.minDistanceSameType >= (float)this.MinDistanceSameType && distanceInfo.minDistanceDifferentType >= (float)this.MinDistanceDifferentType && (!dungeonEntrance || distanceInfo.minDistanceDungeonEntrance >= dungeonEntrance.MinDistance))
							{
								int num9 = num5;
								if (distanceInfo.minDistanceSameType != 3.4028235E+38f)
								{
									if (this.DistanceSameType == global::PlaceMonuments.DistanceMode.Min)
									{
										num9 -= Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
									}
									else if (this.DistanceSameType == global::PlaceMonuments.DistanceMode.Max)
									{
										num9 += Mathf.RoundToInt(distanceInfo.minDistanceSameType * distanceInfo.minDistanceSameType * 2f);
									}
								}
								if (distanceInfo.minDistanceDifferentType != 3.4028235E+38f)
								{
									if (this.DistanceDifferentType == global::PlaceMonuments.DistanceMode.Min)
									{
										num9 -= Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
									}
									else if (this.DistanceDifferentType == global::PlaceMonuments.DistanceMode.Max)
									{
										num9 += Mathf.RoundToInt(distanceInfo.minDistanceDifferentType * distanceInfo.minDistanceDifferentType);
									}
								}
								if (num9 > num7 && prefab.ApplyTerrainFilters(vector, localRotation, localScale, null) && prefab.ApplyTerrainAnchors(ref vector, localRotation, localScale, this.Filter) && component.CheckPlacement(vector, localRotation, localScale))
								{
									if (dungeonEntrance)
									{
										Vector3 vector3 = vector + localRotation * Vector3.Scale(localScale, dungeonEntrance.transform.position);
										Vector3 vector4 = dungeonEntrance.SnapPosition(vector3);
										vector += vector4 - vector3;
										if (!dungeonEntrance.IsValidSpawnPosition(vector4))
										{
											goto IL_63F;
										}
										vector2 = vector4;
									}
									if (prefab.ApplyTerrainChecks(vector, localRotation, localScale, this.Filter) && prefab.ApplyWaterChecks(vector, localRotation, localScale) && prefab.ApplyEnvironmentVolumeChecks(vector, localRotation, localScale) && !prefab.CheckEnvironmentVolumes(vector, localRotation, localScale, global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels))
									{
										bool flag = false;
										foreach (global::TerrainPathConnect terrainPathConnect in prefab.Object.GetComponentsInChildren<global::TerrainPathConnect>(true))
										{
											if (terrainPathConnect.Type == global::InfrastructureType.Boat)
											{
												if (pathFinder == null)
												{
													int[,] array6 = global::TerrainPath.CreateBoatCostmap(4f);
													int length = array6.GetLength(0);
													pathFinder = new global::PathFinder(array6, true, true);
													endList = new List<global::PathFinder.Point>
													{
														new global::PathFinder.Point(0, 0),
														new global::PathFinder.Point(0, length / 2),
														new global::PathFinder.Point(0, length - 1),
														new global::PathFinder.Point(length / 2, 0),
														new global::PathFinder.Point(length / 2, length - 1),
														new global::PathFinder.Point(length - 1, 0),
														new global::PathFinder.Point(length - 1, length / 2),
														new global::PathFinder.Point(length - 1, length - 1)
													};
												}
												global::PathFinder.Point point = global::PathFinder.GetPoint(vector + localRotation * Vector3.Scale(localScale, terrainPathConnect.transform.localPosition), pathFinder.GetResolution(0));
												if (pathFinder.FindPathUndirected(new List<global::PathFinder.Point>
												{
													point
												}, endList, 100000) == null)
												{
													flag = true;
													break;
												}
											}
										}
										if (!flag)
										{
											global::PlaceMonuments.SpawnInfo spawnInfo = default(global::PlaceMonuments.SpawnInfo);
											spawnInfo.prefab = prefab;
											spawnInfo.position = vector;
											spawnInfo.rotation = localRotation;
											spawnInfo.scale = localScale;
											if (dungeonEntrance)
											{
												spawnInfo.dungeonEntrance = true;
												spawnInfo.dungeonEntrancePos = vector2;
											}
											num7 = num9;
											item = spawnInfo;
											num6++;
											if (num6 >= 8 || this.DistanceDifferentType == global::PlaceMonuments.DistanceMode.Any)
											{
												break;
											}
										}
									}
								}
							}
						}
						IL_63F:;
					}
					if (num7 > 0)
					{
						list2.Add(item);
						num3 += num7;
					}
					if (num2 > 0 && list2.Count >= num2)
					{
						break;
					}
				}
			}
			if (num3 > num)
			{
				num = num3;
				GenericsUtil.Swap<List<global::PlaceMonuments.SpawnInfo>>(ref list2, ref list3);
			}
		}
		foreach (global::PlaceMonuments.SpawnInfo spawnInfo2 in list3)
		{
			global::World.AddPrefab("Monument", spawnInfo2.prefab, spawnInfo2.position, spawnInfo2.rotation, spawnInfo2.scale);
		}
	}

	// Token: 0x0600645B RID: 25691 RVA: 0x00240D1C File Offset: 0x0023EF1C
	public global::PlaceMonuments.DistanceInfo GetDistanceInfo(List<global::PlaceMonuments.SpawnInfo> spawns, global::Prefab<global::MonumentInfo> prefab, Vector3 monumentPos, Quaternion monumentRot, Vector3 monumentScale, Vector3 dungeonPos)
	{
		global::PlaceMonuments.DistanceInfo distanceInfo = default(global::PlaceMonuments.DistanceInfo);
		distanceInfo.minDistanceSameType = float.MaxValue;
		distanceInfo.maxDistanceSameType = float.MinValue;
		distanceInfo.minDistanceDifferentType = float.MaxValue;
		distanceInfo.maxDistanceDifferentType = float.MinValue;
		distanceInfo.minDistanceDungeonEntrance = float.MaxValue;
		distanceInfo.maxDistanceDungeonEntrance = float.MinValue;
		OBB obb = new OBB(monumentPos, monumentScale, monumentRot, prefab.Component.Bounds);
		if (spawns != null)
		{
			foreach (global::PlaceMonuments.SpawnInfo spawnInfo in spawns)
			{
				float num = new OBB(spawnInfo.position, spawnInfo.scale, spawnInfo.rotation, spawnInfo.prefab.Component.Bounds).SqrDistance(obb);
				if (spawnInfo.prefab.Folder == prefab.Folder)
				{
					if (num < distanceInfo.minDistanceSameType)
					{
						distanceInfo.minDistanceSameType = num;
					}
					if (num > distanceInfo.maxDistanceSameType)
					{
						distanceInfo.maxDistanceSameType = num;
					}
				}
				else
				{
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
			foreach (global::PlaceMonuments.SpawnInfo spawnInfo2 in spawns)
			{
				if (spawnInfo2.dungeonEntrance)
				{
					float sqrMagnitude = (spawnInfo2.dungeonEntrancePos - dungeonPos).sqrMagnitude;
					if (sqrMagnitude < distanceInfo.minDistanceDungeonEntrance)
					{
						distanceInfo.minDistanceDungeonEntrance = sqrMagnitude;
					}
					if (sqrMagnitude > distanceInfo.maxDistanceDungeonEntrance)
					{
						distanceInfo.maxDistanceDungeonEntrance = sqrMagnitude;
					}
				}
			}
		}
		if (global::TerrainMeta.Path != null)
		{
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				float num2 = monumentInfo.SqrDistance(obb);
				if (num2 < distanceInfo.minDistanceDifferentType)
				{
					distanceInfo.minDistanceDifferentType = num2;
				}
				if (num2 > distanceInfo.maxDistanceDifferentType)
				{
					distanceInfo.maxDistanceDifferentType = num2;
				}
			}
			foreach (global::DungeonGridInfo dungeonGridInfo in global::TerrainMeta.Path.DungeonGridEntrances)
			{
				float num3 = dungeonGridInfo.SqrDistance(dungeonPos);
				if (num3 < distanceInfo.minDistanceDungeonEntrance)
				{
					distanceInfo.minDistanceDungeonEntrance = num3;
				}
				if (num3 > distanceInfo.maxDistanceDungeonEntrance)
				{
					distanceInfo.maxDistanceDungeonEntrance = num3;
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
		if (distanceInfo.minDistanceDifferentType != 3.4028235E+38f)
		{
			distanceInfo.minDistanceDifferentType = Mathf.Sqrt(distanceInfo.minDistanceDifferentType);
		}
		if (distanceInfo.maxDistanceDifferentType != -3.4028235E+38f)
		{
			distanceInfo.maxDistanceDifferentType = Mathf.Sqrt(distanceInfo.maxDistanceDifferentType);
		}
		if (distanceInfo.minDistanceDungeonEntrance != 3.4028235E+38f)
		{
			distanceInfo.minDistanceDungeonEntrance = Mathf.Sqrt(distanceInfo.minDistanceDungeonEntrance);
		}
		if (distanceInfo.maxDistanceDungeonEntrance != -3.4028235E+38f)
		{
			distanceInfo.maxDistanceDungeonEntrance = Mathf.Sqrt(distanceInfo.maxDistanceDungeonEntrance);
		}
		return distanceInfo;
	}

	// Token: 0x0400531D RID: 21277
	public global::SpawnFilter Filter;

	// Token: 0x0400531E RID: 21278
	public string ResourceFolder = string.Empty;

	// Token: 0x0400531F RID: 21279
	public int TargetCount;

	// Token: 0x04005320 RID: 21280
	public AnimationCurve TargetCountWorldSizeMultiplier = AnimationCurve.Constant(1000f, 6000f, 1f);

	// Token: 0x04005321 RID: 21281
	[FormerlySerializedAs("MinDistance")]
	public int MinDistanceSameType = 500;

	// Token: 0x04005322 RID: 21282
	public int MinDistanceDifferentType;

	// Token: 0x04005323 RID: 21283
	[FormerlySerializedAs("MinSize")]
	public int MinWorldSize;

	// Token: 0x04005324 RID: 21284
	[Tooltip("Distance to monuments of the same type")]
	public global::PlaceMonuments.DistanceMode DistanceSameType = global::PlaceMonuments.DistanceMode.Max;

	// Token: 0x04005325 RID: 21285
	[Tooltip("Distance to monuments of a different type")]
	public global::PlaceMonuments.DistanceMode DistanceDifferentType;

	// Token: 0x04005326 RID: 21286
	[Tooltip("Enable to only spawn these monuments when running as a nexus")]
	public bool NexusOnly;

	// Token: 0x04005327 RID: 21287
	public const int GroupCandidates = 8;

	// Token: 0x04005328 RID: 21288
	public const int IndividualCandidates = 8;

	// Token: 0x04005329 RID: 21289
	public const int Attempts = 10000;

	// Token: 0x0400532A RID: 21290
	private const int MaxDepth = 100000;

	// Token: 0x02000E77 RID: 3703
	public struct WorldSizeInfo
	{
		// Token: 0x0400532B RID: 21291
		public int WorldSizeMin;

		// Token: 0x0400532C RID: 21292
		public int WorldSizeMax;

		// Token: 0x0400532D RID: 21293
		public int TargetCount;
	}

	// Token: 0x02000E78 RID: 3704
	public struct SpawnInfo
	{
		// Token: 0x0400532E RID: 21294
		public global::Prefab<global::MonumentInfo> prefab;

		// Token: 0x0400532F RID: 21295
		public Vector3 position;

		// Token: 0x04005330 RID: 21296
		public Quaternion rotation;

		// Token: 0x04005331 RID: 21297
		public Vector3 scale;

		// Token: 0x04005332 RID: 21298
		public bool dungeonEntrance;

		// Token: 0x04005333 RID: 21299
		public Vector3 dungeonEntrancePos;
	}

	// Token: 0x02000E79 RID: 3705
	private struct DistanceInfo
	{
		// Token: 0x04005334 RID: 21300
		public float minDistanceSameType;

		// Token: 0x04005335 RID: 21301
		public float maxDistanceSameType;

		// Token: 0x04005336 RID: 21302
		public float minDistanceDifferentType;

		// Token: 0x04005337 RID: 21303
		public float maxDistanceDifferentType;

		// Token: 0x04005338 RID: 21304
		public float minDistanceDungeonEntrance;

		// Token: 0x04005339 RID: 21305
		public float maxDistanceDungeonEntrance;
	}

	// Token: 0x02000E7A RID: 3706
	public enum DistanceMode
	{
		// Token: 0x0400533B RID: 21307
		Any,
		// Token: 0x0400533C RID: 21308
		Min,
		// Token: 0x0400533D RID: 21309
		Max
	}
}
