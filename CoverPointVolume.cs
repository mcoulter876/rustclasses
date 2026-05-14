using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai
{
	// Token: 0x02001838 RID: 6200
	public class CoverPointVolume : MonoBehaviour, IServerComponent
	{
		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06008FAA RID: 36778 RVA: 0x0032EFF0 File Offset: 0x0032D1F0
		public bool repeat
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06008FAB RID: 36779 RVA: 0x0032EFF4 File Offset: 0x0032D1F4
		public float? ExecuteUpdate(float deltaTime, float nextInterval)
		{
			if (this.CoverPoints.Count == 0)
			{
				if (this._dynNavMeshBuildCompletionTime < 0f)
				{
					if (SingletonComponent<global::DynamicNavMesh>.Instance == null || !SingletonComponent<global::DynamicNavMesh>.Instance.enabled || !SingletonComponent<global::DynamicNavMesh>.Instance.IsBuilding)
					{
						this._dynNavMeshBuildCompletionTime = Time.realtimeSinceStartup;
					}
				}
				else if (this._genAttempts < 4 && Time.realtimeSinceStartup - this._dynNavMeshBuildCompletionTime > 0.25f)
				{
					this.GenerateCoverPoints(null);
					if (this.CoverPoints.Count != 0)
					{
						return null;
					}
					this._dynNavMeshBuildCompletionTime = Time.realtimeSinceStartup;
					this._genAttempts++;
					if (this._genAttempts >= 4)
					{
						UnityEngine.Object.Destroy(base.gameObject);
						return null;
					}
				}
			}
			return new float?(1f + UnityEngine.Random.value * 2f);
		}

		// Token: 0x06008FAC RID: 36780 RVA: 0x0032F0D8 File Offset: 0x0032D2D8
		[ContextMenu("Clear Cover Points")]
		private void ClearCoverPoints()
		{
			this.CoverPoints.Clear();
			this._coverPointBlockers.Clear();
		}

		// Token: 0x06008FAD RID: 36781 RVA: 0x0032F0F0 File Offset: 0x0032D2F0
		public Bounds GetBounds()
		{
			if (Mathf.Approximately(this.bounds.center.sqrMagnitude, 0f))
			{
				this.bounds = new Bounds(base.transform.position, base.transform.localScale);
			}
			return this.bounds;
		}

		// Token: 0x06008FAE RID: 36782 RVA: 0x0032F144 File Offset: 0x0032D344
		[ContextMenu("Pre-Generate Cover Points")]
		public void PreGenerateCoverPoints()
		{
			this.GenerateCoverPoints(null);
		}

		// Token: 0x06008FAF RID: 36783 RVA: 0x0032F150 File Offset: 0x0032D350
		[ContextMenu("Convert to Manual Cover Points")]
		public void ConvertToManualCoverPoints()
		{
			foreach (CoverPoint coverPoint in this.CoverPoints)
			{
				ManualCoverPoint manualCoverPoint = new GameObject("MCP").AddComponent<ManualCoverPoint>();
				manualCoverPoint.transform.localPosition = Vector3.zero;
				manualCoverPoint.transform.position = coverPoint.Position;
				manualCoverPoint.Normal = coverPoint.Normal;
				manualCoverPoint.NormalCoverType = coverPoint.NormalCoverType;
				manualCoverPoint.Volume = this;
			}
		}

		// Token: 0x06008FB0 RID: 36784 RVA: 0x0032F1EC File Offset: 0x0032D3EC
		public void GenerateCoverPoints(Transform coverPointGroup)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			this.ClearCoverPoints();
			if (this.ManualCoverPointGroup == null)
			{
				this.ManualCoverPointGroup = coverPointGroup;
			}
			if (this.ManualCoverPointGroup == null)
			{
				this.ManualCoverPointGroup = base.transform;
			}
			if (this.ManualCoverPointGroup.childCount > 0)
			{
				ManualCoverPoint[] componentsInChildren = this.ManualCoverPointGroup.GetComponentsInChildren<ManualCoverPoint>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					CoverPoint item = componentsInChildren[i].ToCoverPoint(this);
					this.CoverPoints.Add(item);
				}
			}
			if (this._coverPointBlockers.Count == 0 && this.BlockerGroup != null)
			{
				CoverPointBlockerVolume[] componentsInChildren2 = this.BlockerGroup.GetComponentsInChildren<CoverPointBlockerVolume>();
				if (componentsInChildren2 != null && componentsInChildren2.Length != 0)
				{
					this._coverPointBlockers.AddRange(componentsInChildren2);
				}
			}
			NavMeshHit navMeshHit;
			if (this.CoverPoints.Count == 0 && NavMesh.SamplePosition(base.transform.position, out navMeshHit, base.transform.localScale.y * CoverPointVolume.cover_point_sample_step_height, -1))
			{
				Vector3 position = base.transform.position;
				Vector3 vector = base.transform.lossyScale * 0.5f;
				for (float num = position.x - vector.x + 1f; num < position.x + vector.x - 1f; num += CoverPointVolume.cover_point_sample_step_size)
				{
					for (float num2 = position.z - vector.z + 1f; num2 < position.z + vector.z - 1f; num2 += CoverPointVolume.cover_point_sample_step_size)
					{
						for (float num3 = position.y - vector.y; num3 < position.y + vector.y; num3 += CoverPointVolume.cover_point_sample_step_height)
						{
							NavMeshHit info;
							if (NavMesh.FindClosestEdge(new Vector3(num, num3, num2), out info, navMeshHit.mask))
							{
								info.position = new Vector3(info.position.x, info.position.y + 0.5f, info.position.z);
								bool flag = true;
								using (List<CoverPoint>.Enumerator enumerator = this.CoverPoints.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										if ((enumerator.Current.Position - info.position).sqrMagnitude < CoverPointVolume.cover_point_sample_step_size * CoverPointVolume.cover_point_sample_step_size)
										{
											flag = false;
											break;
										}
									}
								}
								if (flag)
								{
									CoverPoint coverPoint = this.CalculateCoverPoint(info);
									if (coverPoint != null)
									{
										this.CoverPoints.Add(coverPoint);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06008FB1 RID: 36785 RVA: 0x0032F4AC File Offset: 0x0032D6AC
		private CoverPoint CalculateCoverPoint(NavMeshHit info)
		{
			RaycastHit raycastHit;
			CoverPointVolume.CoverType coverType = this.ProvidesCoverInDir(new Ray(info.position, -info.normal), this.CoverPointRayLength, out raycastHit);
			if (coverType == CoverPointVolume.CoverType.None)
			{
				return null;
			}
			CoverPoint coverPoint = new CoverPoint(this, this.DefaultCoverPointScore)
			{
				Position = info.position,
				Normal = -info.normal
			};
			if (coverType == CoverPointVolume.CoverType.Full)
			{
				coverPoint.NormalCoverType = CoverPoint.CoverType.Full;
			}
			else if (coverType == CoverPointVolume.CoverType.Partial)
			{
				coverPoint.NormalCoverType = CoverPoint.CoverType.Partial;
			}
			return coverPoint;
		}

		// Token: 0x06008FB2 RID: 36786 RVA: 0x0032F52C File Offset: 0x0032D72C
		internal CoverPointVolume.CoverType ProvidesCoverInDir(Ray ray, float maxDistance, out RaycastHit rayHit)
		{
			rayHit = default(RaycastHit);
			if (ray.origin.IsNaNOrInfinity())
			{
				return CoverPointVolume.CoverType.None;
			}
			if (ray.direction.IsNaNOrInfinity())
			{
				return CoverPointVolume.CoverType.None;
			}
			if (ray.direction == Vector3.zero)
			{
				return CoverPointVolume.CoverType.None;
			}
			ray.origin += global::PlayerEyes.EyeOffset;
			if (Physics.Raycast(ray.origin, ray.direction, out rayHit, maxDistance, this.CoverLayerMask))
			{
				return CoverPointVolume.CoverType.Full;
			}
			ray.origin += global::PlayerEyes.DuckOffset;
			if (Physics.Raycast(ray.origin, ray.direction, out rayHit, maxDistance, this.CoverLayerMask))
			{
				return CoverPointVolume.CoverType.Partial;
			}
			return CoverPointVolume.CoverType.None;
		}

		// Token: 0x06008FB3 RID: 36787 RVA: 0x0032F5F0 File Offset: 0x0032D7F0
		public bool Contains(Vector3 point)
		{
			Bounds bounds = new Bounds(base.transform.position, base.transform.localScale);
			return bounds.Contains(point);
		}

		// Token: 0x04008974 RID: 35188
		public float DefaultCoverPointScore = 1f;

		// Token: 0x04008975 RID: 35189
		public float CoverPointRayLength = 1f;

		// Token: 0x04008976 RID: 35190
		public LayerMask CoverLayerMask;

		// Token: 0x04008977 RID: 35191
		public Transform BlockerGroup;

		// Token: 0x04008978 RID: 35192
		public Transform ManualCoverPointGroup;

		// Token: 0x04008979 RID: 35193
		[ServerVar(Help = "cover_point_sample_step_size defines the size of the steps we do horizontally for the cover point volume's cover point generation (smaller steps gives more accurate cover points, but at a higher processing cost). (default: 6.0)")]
		public static float cover_point_sample_step_size = 6f;

		// Token: 0x0400897A RID: 35194
		[ServerVar(Help = "cover_point_sample_step_height defines the height of the steps we do vertically for the cover point volume's cover point generation (smaller steps gives more accurate cover points, but at a higher processing cost). (default: 2.0)")]
		public static float cover_point_sample_step_height = 2f;

		// Token: 0x0400897B RID: 35195
		public readonly List<CoverPoint> CoverPoints = new List<CoverPoint>();

		// Token: 0x0400897C RID: 35196
		private readonly List<CoverPointBlockerVolume> _coverPointBlockers = new List<CoverPointBlockerVolume>();

		// Token: 0x0400897D RID: 35197
		private float _dynNavMeshBuildCompletionTime = -1f;

		// Token: 0x0400897E RID: 35198
		private int _genAttempts;

		// Token: 0x0400897F RID: 35199
		private Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);

		// Token: 0x02001839 RID: 6201
		internal enum CoverType
		{
			// Token: 0x04008981 RID: 35201
			None,
			// Token: 0x04008982 RID: 35202
			Partial,
			// Token: 0x04008983 RID: 35203
			Full
		}
	}
}
