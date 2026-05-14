using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Spatial;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018EC RID: 6380
	public class NpcCoverManager : SingletonComponent<NpcCoverManager>, IServerComponent
	{
		// Token: 0x060092AF RID: 37551 RVA: 0x0034282C File Offset: 0x00340A2C
		public void Add(CoverComponent cover)
		{
			this.coverGrid.Add(cover, cover.transform.position.x, cover.transform.position.z);
		}

		// Token: 0x060092B0 RID: 37552 RVA: 0x0034285C File Offset: 0x00340A5C
		public void Remove(CoverComponent cover)
		{
			this.coverGrid.Remove(cover);
		}

		// Token: 0x060092B1 RID: 37553 RVA: 0x0034286C File Offset: 0x00340A6C
		public void GetCoversAround(global::BaseEntity entity, Vector3 origin, Vector3 threatPosition, float range, List<Cover> covers)
		{
			using (TimeWarning.New("NpcCoverManager.GetCoverAround", 0))
			{
				if (this.coverGrid != null)
				{
					using (PooledList<CoverComponent> pooledList = Pool.Get<PooledList<CoverComponent>>())
					{
						this.coverGrid.Query(origin.x, origin.z, range, pooledList);
						foreach (CoverComponent coverComponent in pooledList)
						{
							coverComponent.GetCovers(covers, threatPosition);
						}
						using (PooledList<global::BaseEntity> pooledList2 = Pool.Get<PooledList<global::BaseEntity>>())
						{
							global::BaseEntity.Query.Server.GetInSphere<global::BaseEntity>(origin, range, pooledList2, global::BaseEntity.Query.DistanceCheckType.OnlyCenter);
							foreach (global::BaseEntity baseEntity in pooledList2)
							{
								if (baseEntity is global::TreeEntity || baseEntity is global::OreResourceEntity || baseEntity is global::LootContainer)
								{
									Bounds bounds = baseEntity.GetComponentInChildren<Collider>().bounds;
									float num = Mathf.Max(bounds.extents.x, bounds.extents.z);
									if (num <= 1.5f && num >= 0.5f)
									{
										using (PillarCoverGroup pillarCoverGroup = Pool.Get<PillarCoverGroup>())
										{
											pillarCoverGroup.GenerateCovers(baseEntity.gameObject);
											pillarCoverGroup.GetCovers(baseEntity.transform, covers, threatPosition);
										}
									}
								}
							}
							for (int i = covers.Count - 1; i >= 0; i--)
							{
								global::BaseEntity x;
								if (this.coverToEntity.TryGetValue(covers[i], out x) && x != entity)
								{
									covers.RemoveAt(i);
								}
								else if (Vector3.Distance(covers[i].position, origin) > range)
								{
									covers.RemoveAt(i);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060092B2 RID: 37554 RVA: 0x00342AD4 File Offset: 0x00340CD4
		public Cover? FindBestCover(LimitedTurnNavAgent agent, Vector3 threatPosition, float radius, float preferedEngagementDistance, ref NavMeshPath path, bool requireLoS, float? targetRadius = null)
		{
			Cover? firstUsableCover;
			using (TimeWarning.New("FindBestCover", 0))
			{
				using (PooledList<Cover> pooledList = Pool.Get<PooledList<Cover>>())
				{
					global::BaseEntity baseEntity = agent.GetBaseEntity();
					this.GetCoversAround(baseEntity, agent.transform.position, threatPosition, radius, pooledList);
					using (PooledList<ValueTuple<Cover, float>> pooledList2 = Pool.Get<PooledList<ValueTuple<Cover, float>>>())
					{
						foreach (Cover cover in pooledList)
						{
							if (cover.ProtectsFrom(threatPosition))
							{
								float num = -Mathf.Abs(Vector3.Distance(cover.position, threatPosition) - preferedEngagementDistance);
								float item = -Vector3.Distance(agent.transform.position, cover.position) * 4f + num;
								pooledList2.Add(new ValueTuple<Cover, float>(cover, item));
							}
						}
						pooledList2.Sort(([TupleElementNames(new string[]
						{
							"cover",
							"score"
						})] ValueTuple<Cover, float> a, [TupleElementNames(new string[]
						{
							"cover",
							"score"
						})] ValueTuple<Cover, float> b) => b.Item2.CompareTo(a.Item2));
						pooledList.Clear();
						foreach (ValueTuple<Cover, float> valueTuple in pooledList2)
						{
							pooledList.Add(valueTuple.Item1);
						}
						firstUsableCover = NpcCoverManager.GetFirstUsableCover(agent, threatPosition, pooledList, radius * 4f, ref path, requireLoS, targetRadius);
					}
				}
			}
			return firstUsableCover;
		}

		// Token: 0x060092B3 RID: 37555 RVA: 0x00342CB0 File Offset: 0x00340EB0
		private static Cover? GetFirstUsableCover(LimitedTurnNavAgent agent, Vector3 threatPosition, List<Cover> covers, float maxPathLength, ref NavMeshPath navPath, bool requireLoS, float? targetRadius)
		{
			Cover? result;
			using (TimeWarning.New("GetFirstUsableCover", 0))
			{
				global::BaseEntity baseEntity = agent.GetBaseEntity();
				foreach (Cover cover in covers)
				{
					if ((!requireLoS || cover.GetFirstUnoccludedPeek(threatPosition, baseEntity) != Cover.Peeks.None) && agent.CalculatePathCustom(cover.position, navPath) && navPath.status == NavMeshPathStatus.PathComplete && navPath.GetPathLength() <= maxPathLength && (targetRadius == null || !NpcCoverManager.DoesPathIntersectTarget(navPath, threatPosition, targetRadius.Value)))
					{
						return new Cover?(cover);
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060092B4 RID: 37556 RVA: 0x00342D8C File Offset: 0x00340F8C
		private static bool DoesPathIntersectTarget(NavMeshPath path, Vector3 targetPosition, float targetRadius)
		{
			for (int i = 0; i < path.corners.Length - 1; i++)
			{
				Vector3 start = path.corners[i];
				Vector3 end = path.corners[i + 1];
				if (NpcCoverManager.SegmentSphereIntersection(start, end, targetPosition, targetRadius))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060092B5 RID: 37557 RVA: 0x00342DD8 File Offset: 0x00340FD8
		private static bool SegmentSphereIntersection(Vector3 start, Vector3 end, Vector3 center, float radius)
		{
			Vector3 vector = end - start;
			Vector3 vector2 = start - center;
			if (vector.sqrMagnitude == 0f)
			{
				return false;
			}
			float num = Vector3.Dot(vector, vector);
			float num2 = 2f * Vector3.Dot(vector2, vector);
			float num3 = Vector3.Dot(vector2, vector2) - radius * radius;
			float num4 = num2 * num2 - 4f * num * num3;
			if (Mathf.Abs(num4) < Mathf.Epsilon)
			{
				num4 = 0f;
			}
			if (num4 < 0f)
			{
				return false;
			}
			num4 = Mathf.Sqrt(num4);
			float num5 = (-num2 - num4) / (2f * num);
			float num6 = (-num2 + num4) / (2f * num);
			if (vector2.sqrMagnitude <= radius * radius)
			{
				return (end - center).sqrMagnitude <= radius * radius;
			}
			return (num5 >= 0f && num5 <= 1f) || (num6 >= 0f && num6 <= 1f);
		}

		// Token: 0x060092B6 RID: 37558 RVA: 0x00342ED4 File Offset: 0x003410D4
		public void Reserve(Cover cover, global::BaseEntity entity)
		{
			Cover cover2;
			if (this.TryGetCover(entity, out cover2))
			{
				this.Release(cover2);
			}
			this.coverToEntity[cover] = entity;
			this.entityToCover[entity] = cover;
		}

		// Token: 0x060092B7 RID: 37559 RVA: 0x00342F10 File Offset: 0x00341110
		public void Release(Cover cover)
		{
			this.entityToCover.Remove(this.coverToEntity[cover]);
			this.coverToEntity.Remove(cover);
		}

		// Token: 0x060092B8 RID: 37560 RVA: 0x00342F38 File Offset: 0x00341138
		public bool TryGetCover(global::BaseEntity entity, out Cover cover)
		{
			return this.entityToCover.TryGetValue(entity, out cover);
		}

		// Token: 0x060092B9 RID: 37561 RVA: 0x00342F4C File Offset: 0x0034114C
		public void Tick()
		{
			using (TimeWarning.New("NpcCoverManager.Tick", 0))
			{
				using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
				{
					foreach (KeyValuePair<global::BaseEntity, Cover> keyValuePair in this.entityToCover)
					{
						global::BaseEntity key = keyValuePair.Key;
						if (key.IsValid())
						{
							global::BaseCombatEntity baseCombatEntity = key as global::BaseCombatEntity;
							if (baseCombatEntity == null || !baseCombatEntity.IsDead())
							{
								continue;
							}
						}
						pooledList.Add(keyValuePair.Key);
					}
					foreach (global::BaseEntity key2 in pooledList)
					{
						this.Release(this.entityToCover[key2]);
					}
				}
			}
		}

		// Token: 0x04008C47 RID: 35911
		private const float worldSize = 8096f;

		// Token: 0x04008C48 RID: 35912
		private const int cellSize = 32;

		// Token: 0x04008C49 RID: 35913
		private Grid<CoverComponent> coverGrid = new Grid<CoverComponent>(32, 8096f);

		// Token: 0x04008C4A RID: 35914
		private Dictionary<Cover, global::BaseEntity> coverToEntity = new Dictionary<Cover, global::BaseEntity>();

		// Token: 0x04008C4B RID: 35915
		private Dictionary<global::BaseEntity, Cover> entityToCover = new Dictionary<global::BaseEntity, Cover>();
	}
}
