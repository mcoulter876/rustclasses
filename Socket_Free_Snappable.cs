using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005FC RID: 1532
public class Socket_Free_Snappable : global::Socket_Free
{
	// Token: 0x06003FF8 RID: 16376 RVA: 0x00182D6C File Offset: 0x00180F6C
	private void AddDirections(global::Construction.Target target, PooledList<Vector3> directions, bool rayAligned)
	{
		directions.Clear();
		Vector3 vector;
		Vector3 vector2;
		if (rayAligned)
		{
			vector = target.ray.direction;
			vector.y = 0f;
			vector2 = -Vector3.Cross(vector, Vector3.up);
		}
		else
		{
			vector = target.entity.transform.forward;
			vector2 = target.entity.transform.right;
		}
		directions.Add(vector);
		directions.Add(-vector);
		directions.Add(vector2);
		directions.Add(-vector2);
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x00182DF8 File Offset: 0x00180FF8
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.staticEntity = rootObj.GetComponent<global::BaseEntity>();
		this.staticConstruction = rootObj.GetComponent<global::Construction>();
	}

	// Token: 0x06003FFA RID: 16378 RVA: 0x00182E20 File Offset: 0x00181020
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		if (global::Socket_Free_Snappable.SnappingMode == 0)
		{
			return base.DoPlacement(target);
		}
		if (!target.isHoldingShift || target.entity == null)
		{
			return base.DoPlacement(target);
		}
		if (target.buildingBlocked)
		{
			return base.DoPlacement(target);
		}
		global::Construction.Placement result;
		using (TimeWarning.New("Socket_Free_Snappable.DoPlacement", 0))
		{
			Vector3 origin = target.position + target.normal * 0.05f;
			Ray ray = new Ray(origin, Vector3.down);
			using (PooledList<RaycastHit> pooledList = Pool.Get<PooledList<RaycastHit>>())
			{
				global::GamePhysics.TraceAll(ray, 0f, pooledList, 2f, 2097152, QueryTriggerInteraction.UseGlobal, null);
				if (pooledList.Count > 0)
				{
					using (List<RaycastHit>.Enumerator enumerator = pooledList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							RaycastHit raycastHit = enumerator.Current;
							if (global::GamePhysics.LineOfSight(target.ray.origin, raycastHit.point + Vector3.up * 0.1f, 2097152, null) && Vector3Ex.Distance2D(target.ray.origin, raycastHit.point) <= this.staticConstruction.maxplaceDistance)
							{
								float d = this.staticEntity.bounds.extents.y - this.staticEntity.bounds.center.y;
								Vector3 b = Vector3.up * d;
								target.position = raycastHit.point + b;
								float buildingBlockPadding = this.GetBuildingBlockPadding(raycastHit.collider.name, true, raycastHit.collider.transform, raycastHit.normal);
								target.position += Vector3.up * buildingBlockPadding;
							}
						}
						goto IL_1DD;
					}
					goto IL_1C7;
					IL_1DD:
					global::Socket_Free_Snappable.results.Clear();
					if (global::Socket_Free_Snappable.SnappingMode == 2)
					{
						global::Socket_Free_Snappable.results.Add(this.TryCornerSnap(target));
						global::Socket_Free_Snappable.results.Add(this.TryMatchingDeployableSnap(target));
					}
					global::Socket_Free_Snappable.results.Add(this.TryWallSnap(target));
					global::Socket_Free_Snappable.SnapResult snapResult = global::Socket_Free_Snappable.SnapResult.Invalid;
					foreach (global::Socket_Free_Snappable.SnapResult snapResult2 in global::Socket_Free_Snappable.results)
					{
						if (global::Socket_Free_Snappable.DebugSnapping && snapResult2.Valid)
						{
							Debug.Log(string.Format("[Snapping] Placement:{0} (score: {1:F3} (valid: {2})", snapResult2.Label, snapResult2.Score, snapResult2.Valid));
						}
						if (snapResult2.Valid && snapResult2.Score < snapResult.Score && global::ContainerCorpse.IsValidPointForEntity(this.staticEntity.prefabID, snapResult2.Placement.position, snapResult2.Placement.rotation, null, 536870912, false))
						{
							if (global::Socket_Free_Snappable.DebugSnapping)
							{
								Debug.Log(string.Format("Selected best: {0}, Score: {1}", snapResult2.Label, snapResult2.Score));
							}
							snapResult = snapResult2;
						}
					}
					if (global::Socket_Free_Snappable.DebugSnapping)
					{
						Debug.Log(string.Format("Final Best Valid: {0}, Score: {1}, Label: {2}", snapResult.Valid, snapResult.Score, snapResult.Label));
					}
					if (snapResult.Valid)
					{
						if (global::Socket_Free_Snappable.DebugSnapping)
						{
							Debug.Log(string.Format("[Snapping] Best placement: {0} (score: {1:F3})", snapResult.Label, snapResult.Score));
						}
						return snapResult.Placement;
					}
					target.valid = false;
					return base.DoPlacement(target);
				}
				IL_1C7:
				target.valid = false;
				result = base.DoPlacement(target);
			}
		}
		return result;
	}

	// Token: 0x06003FFB RID: 16379 RVA: 0x00183240 File Offset: 0x00181440
	private float GetMaxDistance()
	{
		return 2.5f;
	}

	// Token: 0x06003FFC RID: 16380 RVA: 0x00183248 File Offset: 0x00181448
	private float GetBuildingBlockPadding(string name, bool yPadding, Transform buildingBlockTransform, Vector3 rayNormal)
	{
		global::Socket_Free_Snappable.BuildingBlockPadding buildingBlockPadding;
		if (global::Socket_Free_Snappable._buildingBlockPaddingDatabase.TryGetValue(name, out buildingBlockPadding))
		{
			if (yPadding)
			{
				return buildingBlockPadding.YPadding;
			}
			if (this.ShouldAddPadding(buildingBlockTransform, rayNormal, buildingBlockPadding.PaddingMode))
			{
				return buildingBlockPadding.NormalPadding;
			}
		}
		return 0f;
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x0018328C File Offset: 0x0018148C
	private bool ShouldAddPadding(Transform buildingBlockTransform, Vector3 rayNormal, global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType type)
	{
		if (type == global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.Both)
		{
			return true;
		}
		Vector3 b = buildingBlockTransform.worldToLocalMatrix.MultiplyVector(-rayNormal);
		float num = this.worldForward.DotDegrees(b);
		bool result;
		if (type != global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.WeaksideOnly)
		{
			result = (type == global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.StrongsideOnly && num < 90f);
		}
		else
		{
			result = (num > 90f);
		}
		return result;
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x001832E4 File Offset: 0x001814E4
	private global::Socket_Free_Snappable.SnapResult TryWallSnap(global::Construction.Target target)
	{
		global::Socket_Free_Snappable.SnapResult snapResult;
		using (TimeWarning.New("Socket_Free_Snappable.DoPlacement.TryWallSnap", 0))
		{
			RaycastHit bestHit;
			if (this.TryFindBestSnappingHit(target, out bestHit))
			{
				Quaternion quaternion = this.ComputeSnappedRotation(target, bestHit);
				Vector3 position = this.ComputeSnappedPosition(target, bestHit, quaternion);
				float score = Vector3Ex.Distance2D(target.position, bestHit.point);
				snapResult = default(global::Socket_Free_Snappable.SnapResult);
				snapResult.Valid = true;
				snapResult.Score = score;
				snapResult.Placement = new global::Construction.Placement(target)
				{
					position = position,
					rotation = quaternion
				};
				snapResult.Label = "Wall";
				snapResult = snapResult;
			}
			else
			{
				snapResult = global::Socket_Free_Snappable.SnapResult.Invalid;
			}
		}
		return snapResult;
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x001833A0 File Offset: 0x001815A0
	private bool TryFindBestSnappingHit(global::Construction.Target target, out RaycastHit bestHit)
	{
		bestHit = default(RaycastHit);
		bool result;
		using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
		{
			this.AddDirections(target, pooledList, false);
			Vector3 vector = target.position + Vector3.up * 0.05f;
			using (PooledList<RaycastHit> pooledList2 = Pool.Get<PooledList<RaycastHit>>())
			{
				foreach (Vector3 direction in pooledList)
				{
					Ray ray = new Ray(vector, direction);
					using (PooledList<RaycastHit> pooledList3 = Pool.Get<PooledList<RaycastHit>>())
					{
						global::GamePhysics.TraceAll(ray, 0f, pooledList3, this.GetMaxDistance(), 2097152, QueryTriggerInteraction.UseGlobal, null);
						if (pooledList3.Count > 0)
						{
							foreach (RaycastHit item in pooledList3)
							{
								pooledList2.Add(item);
							}
						}
					}
				}
				float num = float.MaxValue;
				foreach (RaycastHit raycastHit in pooledList2)
				{
					if (Vector3.Distance(raycastHit.point, target.ray.origin) <= this.staticConstruction.maxplaceDistance)
					{
						float num2 = Vector3Ex.Distance2D(vector, raycastHit.point);
						if (num2 < num)
						{
							num = num2;
							bestHit = raycastHit;
						}
					}
				}
				result = (Math.Abs(num - float.MaxValue) > Mathf.Epsilon);
			}
		}
		return result;
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x001835C8 File Offset: 0x001817C8
	private Quaternion ComputeSnappedRotation(global::Construction.Target target, RaycastHit bestHit)
	{
		Vector3 normal = bestHit.normal;
		normal.y = 0f;
		Quaternion lhs = (normal == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(normal, Vector3.up);
		Vector3 forward = -(bestHit.point - target.ray.origin).normalized;
		forward.y = 0f;
		Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up) * Quaternion.Euler(target.rotation);
		Quaternion quaternion = lhs * Quaternion.Euler(target.rotation);
		Vector3 vector = quaternion * bestHit.normal;
		Vector3 vector2 = rotation * bestHit.normal;
		if (Mathf.Abs(Vector3.Dot(vector2, vector)) < 0.5f)
		{
			Quaternion rhs = Quaternion.AngleAxis(Mathf.Round(Vector3.SignedAngle(vector, vector2, Vector3.up) / 90f) * 90f, Vector3.up);
			quaternion *= rhs;
		}
		return quaternion;
	}

	// Token: 0x06004001 RID: 16385 RVA: 0x001836D0 File Offset: 0x001818D0
	private Vector3 ComputeSnappedPosition(global::Construction.Target target, RaycastHit bestHit, Quaternion targetRotation)
	{
		Vector3 normal = bestHit.normal;
		normal.y = 0f;
		Matrix4x4 matrix4x = Matrix4x4.TRS(target.position, targetRotation, this.staticEntity.transform.lossyScale);
		Vector3 vector = Vector3.Scale(matrix4x.inverse.MultiplyVector(normal), this.staticEntity.bounds.extents);
		Vector3 b = matrix4x.MultiplyVector(vector);
		Vector3 lhs = targetRotation * this.staticEntity.bounds.center;
		lhs.y = 0f;
		float d = Vector3.Dot(lhs, normal);
		Vector3 vector2 = bestHit.point + normal * this.snappingPadding + b - normal * d;
		vector2 += normal * this.generalPadding;
		if (bestHit.collider != null)
		{
			float buildingBlockPadding = this.GetBuildingBlockPadding(bestHit.collider.name, false, bestHit.collider.transform, bestHit.normal);
			vector2 += normal * buildingBlockPadding;
		}
		vector2.y = target.position.y;
		return vector2;
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x0018380C File Offset: 0x00181A0C
	private global::Socket_Free_Snappable.SnapResult TryCornerSnap(global::Construction.Target target)
	{
		if (!this.allowSnappingToCorners)
		{
			return global::Socket_Free_Snappable.SnapResult.Invalid;
		}
		global::Socket_Free_Snappable.SnapResult snapResult;
		using (TimeWarning.New("Socket_Free_Snappable.DoPlacement.TryCornerSnap", 0))
		{
			RaycastHit raycastHit;
			RaycastHit raycastHit2;
			if (this.TryFindCornerHits(target, out raycastHit, out raycastHit2))
			{
				RaycastHit bestHit = (Vector3Ex.Distance2D(target.position, raycastHit.point) < Vector3Ex.Distance2D(target.position, raycastHit2.point)) ? raycastHit : raycastHit2;
				Quaternion quaternion = this.ComputeSnappedRotation(target, bestHit);
				Vector3 position = this.ComputeCornerSnappedPosition(target, raycastHit, raycastHit2, quaternion);
				float a = Vector3Ex.Distance2D(target.position, raycastHit.point);
				float b = Vector3Ex.Distance2D(target.position, raycastHit2.point);
				float num = Mathf.Min(a, b);
				num *= 0.7f;
				snapResult = default(global::Socket_Free_Snappable.SnapResult);
				snapResult.Valid = true;
				snapResult.Score = num;
				snapResult.Placement = new global::Construction.Placement(target)
				{
					position = position,
					rotation = quaternion
				};
				snapResult.Label = "Corner";
				snapResult = snapResult;
			}
			else
			{
				snapResult = global::Socket_Free_Snappable.SnapResult.Invalid;
			}
		}
		return snapResult;
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x00183934 File Offset: 0x00181B34
	private bool TryFindCornerHits(global::Construction.Target target, out RaycastHit hitA, out RaycastHit hitB)
	{
		hitA = default(RaycastHit);
		hitB = default(RaycastHit);
		bool result;
		using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
		{
			this.AddDirections(target, pooledList, false);
			Vector3 vector = target.position + Vector3.up * 0.5f;
			float num = float.MaxValue;
			using (PooledList<RaycastHit> pooledList2 = Pool.Get<PooledList<RaycastHit>>())
			{
				foreach (Vector3 direction in pooledList)
				{
					Ray ray = new Ray(vector, direction);
					using (PooledList<RaycastHit> pooledList3 = Pool.Get<PooledList<RaycastHit>>())
					{
						global::GamePhysics.TraceAll(ray, 0f, pooledList3, this.GetMaxDistance() / 2.5f, 2097408, QueryTriggerInteraction.UseGlobal, null);
						if (pooledList3.Count > 0)
						{
							foreach (RaycastHit item in pooledList3)
							{
								pooledList2.Add(item);
							}
						}
					}
				}
				for (int i = 0; i < pooledList2.Count; i++)
				{
					global::BaseEntity entity = pooledList2[i].GetEntity();
					if (!(entity == null) && entity.net != null)
					{
						for (int j = i + 1; j < pooledList2.Count; j++)
						{
							global::BaseEntity entity2 = pooledList2[j].GetEntity();
							if (!(entity2 == null) && entity2.net != null && !(entity.net.ID == entity2.net.ID))
							{
								Vector3 normal = pooledList2[i].normal;
								Vector3 normal2 = pooledList2[j].normal;
								float num2 = Mathf.Abs(Vector3.Dot(normal.normalized, normal2.normalized));
								float num3 = Vector3Ex.Distance2D(vector, pooledList2[i].point);
								num3 += Vector3Ex.Distance2D(vector, pooledList2[j].point);
								if (num2 < 0.3f && num3 < num)
								{
									hitA = pooledList2[i];
									hitB = pooledList2[j];
									num = num3;
								}
							}
						}
					}
				}
				result = (Math.Abs(num - float.MaxValue) > Mathf.Epsilon);
			}
		}
		return result;
	}

	// Token: 0x06004004 RID: 16388 RVA: 0x00183C28 File Offset: 0x00181E28
	private Vector3 GetPlaneIntersectionPoint(Vector3 normal1, Vector3 point1, Vector3 normal2, Vector3 point2)
	{
		Vector3 vector = Vector3.Cross(normal1, normal2);
		if (vector.sqrMagnitude < Mathf.Epsilon)
		{
			return Vector3.zero;
		}
		float d = Vector3.Dot(normal1, point1);
		float d2 = Vector3.Dot(normal2, point2);
		Vector3 a = Vector3.Cross(normal2, vector) * d + Vector3.Cross(vector, normal1) * d2;
		float d3 = vector.magnitude * vector.magnitude;
		return a / d3;
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x00183C98 File Offset: 0x00181E98
	private Vector3 ComputeCornerSnappedPosition(global::Construction.Target target, RaycastHit hitA, RaycastHit hitB, Quaternion targetRotation)
	{
		Vector3 normal = hitA.normal;
		Vector3 normal2 = hitB.normal;
		normal.y = 0f;
		normal2.y = 0f;
		Vector3 planeIntersectionPoint = this.GetPlaneIntersectionPoint(normal, hitA.point, normal2, hitB.point);
		planeIntersectionPoint.y = target.position.y;
		Vector3 normalized = (normal + normal2).normalized;
		Vector3 b = targetRotation * this.staticEntity.bounds.center;
		Matrix4x4 matrix4x = Matrix4x4.TRS(planeIntersectionPoint + b, targetRotation, this.staticEntity.transform.lossyScale);
		Vector3 a = Vector3.Scale(matrix4x.inverse.MultiplyVector(normal), this.staticEntity.bounds.extents);
		Vector3 b2 = Vector3.Scale(matrix4x.inverse.MultiplyVector(normal2), this.staticEntity.bounds.extents);
		Vector3 b3 = matrix4x.MultiplyVector(a + b2);
		Vector3 vector = planeIntersectionPoint + b3;
		vector += normalized * this.cornerPadding;
		vector += normalized * this.generalPadding;
		float num = 0f;
		if (hitA.collider != null)
		{
			num = Mathf.Max(num, this.GetBuildingBlockPadding(hitA.collider.name, false, hitA.collider.transform, hitA.normal));
		}
		if (hitB.collider != null)
		{
			num = Mathf.Max(num, this.GetBuildingBlockPadding(hitB.collider.name, false, hitB.collider.transform, hitB.normal));
		}
		vector += normalized * num;
		vector.y = target.position.y;
		return vector;
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x00183E80 File Offset: 0x00182080
	private global::Socket_Free_Snappable.SnapResult TryMatchingDeployableSnap(global::Construction.Target target)
	{
		if (!this.allowSnappingToSameDeployable)
		{
			return global::Socket_Free_Snappable.SnapResult.Invalid;
		}
		global::Socket_Free_Snappable.SnapResult snapResult;
		using (TimeWarning.New("Socket_Free_Snappable.DoPlacement.TryMatchingDeployableSnap", 0))
		{
			RaycastHit bestHit;
			if (this.TryFindMatchingDeployables(target, out bestHit))
			{
				Quaternion rotation = bestHit.transform.root.rotation;
				Vector3 position = this.ComputeSnappedMatchingDeployablePosition(target, bestHit, rotation);
				float num = Vector3Ex.Distance2D(target.position, bestHit.point);
				if (target.entity.prefabID == this.staticEntity.prefabID)
				{
					num *= 0.9f;
				}
				snapResult = default(global::Socket_Free_Snappable.SnapResult);
				snapResult.Valid = true;
				snapResult.Score = num;
				snapResult.Placement = new global::Construction.Placement(target)
				{
					position = position,
					rotation = rotation
				};
				snapResult.Label = "Deployable";
				snapResult = snapResult;
			}
			else
			{
				snapResult = global::Socket_Free_Snappable.SnapResult.Invalid;
			}
		}
		return snapResult;
	}

	// Token: 0x06004007 RID: 16391 RVA: 0x00183F78 File Offset: 0x00182178
	private Vector3 ComputeSnappedMatchingDeployablePosition(global::Construction.Target target, RaycastHit bestHit, Quaternion targetRotation)
	{
		global::BaseEntity entity = bestHit.GetEntity();
		if (entity == null)
		{
			return target.position;
		}
		OBB obb = entity.WorldSpaceBounds();
		Vector3 lhs = bestHit.point - obb.position;
		lhs.y = 0f;
		Vector3[] array = new Vector3[]
		{
			obb.right,
			-obb.right,
			obb.forward,
			-obb.forward
		};
		Vector3 vector = obb.forward;
		float num = -1f;
		foreach (Vector3 vector2 in array)
		{
			float num2 = Vector3.Dot(lhs, vector2);
			if (num2 > num)
			{
				num = num2;
				vector = vector2;
			}
		}
		Matrix4x4 matrix4x = Matrix4x4.TRS(target.position, targetRotation, this.staticEntity.transform.lossyScale);
		Vector3 vector3 = Vector3.Scale(matrix4x.inverse.MultiplyVector(vector.normalized), this.staticEntity.bounds.size);
		Vector3 b = matrix4x.MultiplyVector(vector3);
		Vector3 lhs2 = targetRotation * this.staticEntity.bounds.center;
		lhs2.y = 0f;
		float d = Vector3.Dot(lhs2, vector);
		return entity.transform.position + vector * this.sameDeployablePadding + b - vector * d + vector * this.generalPadding;
	}

	// Token: 0x06004008 RID: 16392 RVA: 0x00184114 File Offset: 0x00182314
	private bool TryFindMatchingDeployables(global::Construction.Target target, out RaycastHit bestHit)
	{
		bestHit = default(RaycastHit);
		bool result;
		using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
		{
			this.AddDirections(target, pooledList, false);
			Vector3 vector = target.position + Vector3.up * 0.05f;
			using (PooledList<RaycastHit> pooledList2 = Pool.Get<PooledList<RaycastHit>>())
			{
				foreach (Vector3 direction in pooledList)
				{
					Ray ray = new Ray(vector, direction);
					using (PooledList<RaycastHit> pooledList3 = Pool.Get<PooledList<RaycastHit>>())
					{
						global::GamePhysics.TraceAll(ray, 0f, pooledList3, this.GetMaxDistance() * 1.5f, 256, QueryTriggerInteraction.UseGlobal, null);
						if (pooledList3.Count > 0)
						{
							foreach (RaycastHit raycastHit in pooledList3)
							{
								if (!(raycastHit.collider == null))
								{
									global::BaseEntity entity = raycastHit.GetEntity();
									if (!(entity == null) && entity.prefabID == this.staticEntity.prefabID)
									{
										pooledList2.Add(raycastHit);
									}
								}
							}
						}
					}
				}
				float num = float.MaxValue;
				foreach (RaycastHit raycastHit2 in pooledList2)
				{
					if (Vector3.Distance(raycastHit2.point, target.ray.origin) <= this.staticConstruction.maxplaceDistance)
					{
						float num2 = Vector3Ex.Distance2D(vector, raycastHit2.point);
						if (num2 < num)
						{
							num = num2;
							bestHit = raycastHit2;
						}
					}
				}
				result = (Math.Abs(num - float.MaxValue) > Mathf.Epsilon);
			}
		}
		return result;
	}

	// Token: 0x04002C63 RID: 11363
	[ClientVar(Saved = true, Help = "The current snapping mode for deployables.")]
	public static int SnappingMode = 2;

	// Token: 0x04002C64 RID: 11364
	[ClientVar]
	public static bool DebugSnapping = false;

	// Token: 0x04002C65 RID: 11365
	[Range(-1f, 1f)]
	[SerializeField]
	[Header("Snapping - General")]
	private float generalPadding;

	// Token: 0x04002C66 RID: 11366
	[Range(-1f, 1f)]
	[SerializeField]
	[Header("Snapping - Walls")]
	private float snappingPadding;

	// Token: 0x04002C67 RID: 11367
	[SerializeField]
	[Header("Snapping - Corners")]
	private bool allowSnappingToCorners = true;

	// Token: 0x04002C68 RID: 11368
	[Range(-1f, 1f)]
	[SerializeField]
	private float cornerPadding = -0.01f;

	// Token: 0x04002C69 RID: 11369
	[SerializeField]
	[Header("Snapping - Same Deployable")]
	private bool allowSnappingToSameDeployable = true;

	// Token: 0x04002C6A RID: 11370
	[SerializeField]
	[Range(-1f, 1f)]
	private float sameDeployablePadding;

	// Token: 0x04002C6B RID: 11371
	private global::BaseEntity staticEntity;

	// Token: 0x04002C6C RID: 11372
	private global::Construction staticConstruction;

	// Token: 0x04002C6D RID: 11373
	private static List<global::Socket_Free_Snappable.SnapResult> results = new List<global::Socket_Free_Snappable.SnapResult>();

	// Token: 0x04002C6E RID: 11374
	private static readonly Dictionary<string, global::Socket_Free_Snappable.BuildingBlockPadding> _buildingBlockPaddingDatabase = new Dictionary<string, global::Socket_Free_Snappable.BuildingBlockPadding>
	{
		{
			"assets/prefabs/building core/foundation/foundation.container.prefab",
			new global::Socket_Free_Snappable.BuildingBlockPadding
			{
				YPadding = 0.02f,
				NormalPadding = 0f,
				PaddingMode = global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.Both
			}
		},
		{
			"assets/prefabs/building core/wall/wall.wood.full.prefab",
			new global::Socket_Free_Snappable.BuildingBlockPadding
			{
				YPadding = 0f,
				NormalPadding = 0.1f,
				PaddingMode = global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.StrongsideOnly
			}
		},
		{
			"assets/prefabs/building core/wall/wall.twig.prefab",
			new global::Socket_Free_Snappable.BuildingBlockPadding
			{
				YPadding = 0f,
				NormalPadding = 0.1f,
				PaddingMode = global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType.Both
			}
		}
	};

	// Token: 0x020005FD RID: 1533
	private struct SnapResult
	{
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600400B RID: 16395 RVA: 0x00184468 File Offset: 0x00182668
		public static global::Socket_Free_Snappable.SnapResult Invalid
		{
			get
			{
				return new global::Socket_Free_Snappable.SnapResult
				{
					Valid = false,
					Score = float.MaxValue
				};
			}
		}

		// Token: 0x04002C6F RID: 11375
		public bool Valid;

		// Token: 0x04002C70 RID: 11376
		public float Score;

		// Token: 0x04002C71 RID: 11377
		public global::Construction.Placement Placement;

		// Token: 0x04002C72 RID: 11378
		public string Label;
	}

	// Token: 0x020005FE RID: 1534
	private struct BuildingBlockPadding
	{
		// Token: 0x04002C73 RID: 11379
		public float YPadding;

		// Token: 0x04002C74 RID: 11380
		public float NormalPadding;

		// Token: 0x04002C75 RID: 11381
		public global::Socket_Free_Snappable.BuildingBlockPadding.PaddingType PaddingMode;

		// Token: 0x020005FF RID: 1535
		public enum PaddingType
		{
			// Token: 0x04002C77 RID: 11383
			WeaksideOnly,
			// Token: 0x04002C78 RID: 11384
			StrongsideOnly,
			// Token: 0x04002C79 RID: 11385
			Both
		}
	}
}
