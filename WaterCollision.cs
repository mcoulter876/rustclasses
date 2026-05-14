using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UtilityJobs;

// Token: 0x02000EBD RID: 3773
public class WaterCollision : MonoBehaviour
{
	// Token: 0x170007C5 RID: 1989
	// (get) Token: 0x0600650C RID: 25868 RVA: 0x00247A4C File Offset: 0x00245C4C
	public global::WaterVisibilityGrid VisibilityGrid
	{
		get
		{
			return this.visibilityGrid;
		}
	}

	// Token: 0x0600650D RID: 25869 RVA: 0x00247A54 File Offset: 0x00245C54
	public void Setup()
	{
		this.ignoredColliders = new ListDictionary<Collider, List<Collider>>();
		this.waterColliders = new HashSet<Collider>();
		if (this.visibilityGrid != null)
		{
			this.visibilityGrid.Dispose();
		}
		this.visibilityGrid = new global::WaterVisibilityGrid();
	}

	// Token: 0x0600650E RID: 25870 RVA: 0x00247A8C File Offset: 0x00245C8C
	private void OnDestroy()
	{
		global::WaterVisibilityGrid waterVisibilityGrid = this.visibilityGrid;
		if (waterVisibilityGrid != null)
		{
			waterVisibilityGrid.Dispose();
		}
		ref this.indicesToCheck.SafeDispose<int>();
	}

	// Token: 0x0600650F RID: 25871 RVA: 0x00247AAC File Offset: 0x00245CAC
	public void Clear()
	{
		if (this.waterColliders.Count == 0)
		{
			return;
		}
		HashSet<Collider>.Enumerator enumerator = this.waterColliders.GetEnumerator();
		while (enumerator.MoveNext())
		{
			foreach (Collider collider in this.ignoredColliders.Keys)
			{
				Physics.IgnoreCollision(collider, enumerator.Current, false);
			}
		}
		this.ignoredColliders.Clear();
	}

	// Token: 0x06006510 RID: 25872 RVA: 0x00247B3C File Offset: 0x00245D3C
	public void Reset(Collider collider)
	{
		if (this.waterColliders.Count == 0 || !collider)
		{
			return;
		}
		foreach (Collider collider2 in this.waterColliders)
		{
			Physics.IgnoreCollision(collider, collider2, false);
		}
		this.ignoredColliders.Remove(collider);
	}

	// Token: 0x06006511 RID: 25873 RVA: 0x00247B94 File Offset: 0x00245D94
	public bool GetIgnore(Vector3 pos, float radius = 0.01f)
	{
		global::WaterVisibilityGrid waterVisibilityGrid = this.visibilityGrid;
		return (waterVisibilityGrid == null || waterVisibilityGrid.Check(pos, radius)) && global::GamePhysics.CheckSphere<global::WaterVisibilityTrigger>(pos, radius, 262144, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06006512 RID: 25874 RVA: 0x00247BC0 File Offset: 0x00245DC0
	private void PrepareIndiciesToCheckList(int length)
	{
		if (!this.indicesToCheck.IsCreated)
		{
			this.indicesToCheck = new NativeList<int>(length, Allocator.Persistent);
			return;
		}
		if (length > this.indicesToCheck.Capacity)
		{
			this.indicesToCheck.Capacity = length;
		}
		this.indicesToCheck.Clear();
	}

	// Token: 0x06006513 RID: 25875 RVA: 0x00247C14 File Offset: 0x00245E14
	public void GetIgnore(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeArray<bool> results)
	{
		using (TimeWarning.New("WaterCollision.GetIgnore", 0))
		{
			UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
			{
				Values = results,
				Value = false
			};
			ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			this.PrepareIndiciesToCheckList(positions.Length);
			JobHandle jobHandle;
			if (this.visibilityGrid != null)
			{
				jobHandle = this.visibilityGrid.Check(positions, radii, this.indicesToCheck);
			}
			else
			{
				jobHandle = new UtilityJobs.GenerateAscSeqListJob
				{
					Values = this.indicesToCheck,
					Start = 0,
					Step = 1,
					Count = positions.Length
				}.Schedule(default(JobHandle));
			}
			jobHandle.Complete();
			if (!this.indicesToCheck.IsEmpty)
			{
				NativeArray<Vector3> results2 = new NativeArray<Vector3>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<Vector3> gatherJob = new UtilityJobs.GatherJob<Vector3>
				{
					Results = results2,
					Source = positions,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob.RunByRef<UtilityJobs.GatherJob<Vector3>>();
				NativeArray<float> results3 = new NativeArray<float>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<float> gatherJob2 = new UtilityJobs.GatherJob<float>
				{
					Results = results3,
					Source = radii,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob2.RunByRef<UtilityJobs.GatherJob<float>>();
				NativeArray<int> values = new NativeArray<int>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.FillJob<int> fillJob2 = new UtilityJobs.FillJob<int>
				{
					Values = values,
					Value = 262144
				};
				ref fillJob2.RunByRef<UtilityJobs.FillJob<int>>();
				global::GamePhysics.CheckSpheres<global::WaterVisibilityTrigger>(results2.AsReadOnly(), results3.AsReadOnly(), values.AsReadOnly(), results, QueryTriggerInteraction.Collide, 16, global::GamePhysics.MasksToValidate.None);
				Span<bool> values2 = results;
				NativeArray<int>.ReadOnly readOnly = this.indicesToCheck.AsReadOnly();
				global::CollectionUtil.ScatterOutInplace<bool>(values2, readOnly, false);
				values.Dispose();
				results3.Dispose();
				results2.Dispose();
			}
		}
	}

	// Token: 0x06006514 RID: 25876 RVA: 0x00247E28 File Offset: 0x00246028
	public void GetIgnoreIndirect(NativeArray<Vector3>.ReadOnly pos, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeArray<bool> results)
	{
		using (TimeWarning.New("WaterCollision.GetIgnoreIndirect", 0))
		{
			UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
			{
				Values = results,
				Value = false
			};
			ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			this.PrepareIndiciesToCheckList(indices.Length);
			JobHandle jobHandle = default(JobHandle);
			if (this.visibilityGrid != null)
			{
				jobHandle = this.visibilityGrid.CheckIndirect(pos, radii, indices, this.indicesToCheck);
			}
			else
			{
				ref this.indicesToCheck.CopyFrom(indices);
			}
			jobHandle.Complete();
			if (!this.indicesToCheck.IsEmpty)
			{
				NativeArray<Vector3> results2 = new NativeArray<Vector3>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<Vector3> gatherJob = new UtilityJobs.GatherJob<Vector3>
				{
					Results = results2,
					Source = pos,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob.RunByRef<UtilityJobs.GatherJob<Vector3>>();
				NativeArray<float> results3 = new NativeArray<float>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<float> gatherJob2 = new UtilityJobs.GatherJob<float>
				{
					Results = results3,
					Source = radii,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob2.RunByRef<UtilityJobs.GatherJob<float>>();
				NativeArray<int> values = new NativeArray<int>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.FillJob<int> fillJob2 = new UtilityJobs.FillJob<int>
				{
					Values = values,
					Value = 262144
				};
				ref fillJob2.RunByRef<UtilityJobs.FillJob<int>>();
				NativeArray<bool> nativeArray = new NativeArray<bool>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				global::GamePhysics.CheckSpheres<global::WaterVisibilityTrigger>(results2.AsReadOnly(), results3.AsReadOnly(), values.AsReadOnly(), nativeArray, QueryTriggerInteraction.Collide, 16, global::GamePhysics.MasksToValidate.None);
				ReadOnlySpan<bool> from = nativeArray;
				Span<bool> to = results;
				NativeArray<int>.ReadOnly readOnly = this.indicesToCheck.AsReadOnly();
				global::CollectionUtil.ScatterTo<bool>(from, to, readOnly);
				nativeArray.Dispose();
				values.Dispose();
				results3.Dispose();
				results2.Dispose();
			}
		}
	}

	// Token: 0x06006515 RID: 25877 RVA: 0x00248030 File Offset: 0x00246230
	public bool GetIgnore(Bounds bounds)
	{
		global::WaterVisibilityGrid waterVisibilityGrid = this.visibilityGrid;
		return (waterVisibilityGrid == null || waterVisibilityGrid.Check(bounds)) && global::GamePhysics.CheckBounds<global::WaterVisibilityTrigger>(bounds, 262144, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06006516 RID: 25878 RVA: 0x00248058 File Offset: 0x00246258
	public bool GetIgnore(Vector3 start, Vector3 end, float radius)
	{
		global::WaterVisibilityGrid waterVisibilityGrid = this.visibilityGrid;
		return (waterVisibilityGrid == null || waterVisibilityGrid.Check(start, end, radius)) && global::GamePhysics.CheckCapsule<global::WaterVisibilityTrigger>(start, end, radius, 262144, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06006517 RID: 25879 RVA: 0x00248084 File Offset: 0x00246284
	public void GetIgnoreIndirect(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeArray<bool> results)
	{
		using (TimeWarning.New("WaterCollision.GetIgnoreIndirect", 0))
		{
			UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
			{
				Values = results,
				Value = false
			};
			ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			this.PrepareIndiciesToCheckList(indices.Length);
			JobHandle jobHandle = default(JobHandle);
			if (this.visibilityGrid != null)
			{
				jobHandle = this.visibilityGrid.CheckIndirect(starts, ends, radii, indices, this.indicesToCheck);
			}
			else
			{
				ref this.indicesToCheck.CopyFrom(indices);
			}
			jobHandle.Complete();
			if (!this.indicesToCheck.IsEmpty)
			{
				NativeArray<Vector3> results2 = new NativeArray<Vector3>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<Vector3> gatherJob = new UtilityJobs.GatherJob<Vector3>
				{
					Results = results2,
					Source = starts,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob.RunByRef<UtilityJobs.GatherJob<Vector3>>();
				NativeArray<Vector3> results3 = new NativeArray<Vector3>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<Vector3> gatherJob2 = new UtilityJobs.GatherJob<Vector3>
				{
					Results = results3,
					Source = ends,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob2.RunByRef<UtilityJobs.GatherJob<Vector3>>();
				NativeArray<float> results4 = new NativeArray<float>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<float> gatherJob3 = new UtilityJobs.GatherJob<float>
				{
					Results = results4,
					Source = radii,
					Indices = this.indicesToCheck.AsReadOnly()
				};
				ref gatherJob3.RunByRef<UtilityJobs.GatherJob<float>>();
				NativeArray<int> values = new NativeArray<int>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.FillJob<int> fillJob2 = new UtilityJobs.FillJob<int>
				{
					Values = values,
					Value = 262144
				};
				ref fillJob2.RunByRef<UtilityJobs.FillJob<int>>();
				NativeArray<bool> nativeArray = new NativeArray<bool>(this.indicesToCheck.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				global::GamePhysics.CheckCapsules<global::WaterVisibilityTrigger>(results2.AsReadOnly(), results3.AsReadOnly(), results4.AsReadOnly(), values.AsReadOnly(), nativeArray, QueryTriggerInteraction.Collide, 16, global::GamePhysics.MasksToValidate.None, true);
				ReadOnlySpan<bool> from = nativeArray;
				Span<bool> to = results;
				NativeArray<int>.ReadOnly readOnly = this.indicesToCheck.AsReadOnly();
				global::CollectionUtil.ScatterTo<bool>(from, to, readOnly);
				nativeArray.Dispose();
				values.Dispose();
				results4.Dispose();
				results3.Dispose();
				results2.Dispose();
			}
		}
	}

	// Token: 0x06006518 RID: 25880 RVA: 0x002482E8 File Offset: 0x002464E8
	public bool GetIgnore(RaycastHit hit)
	{
		return this.waterColliders.Contains(hit.collider) && this.GetIgnore(hit.point, 0.01f);
	}

	// Token: 0x06006519 RID: 25881 RVA: 0x00248314 File Offset: 0x00246514
	public bool GetIgnore(Collider collider)
	{
		return this.waterColliders.Count != 0 && collider && this.ignoredColliders.Contains(collider);
	}

	// Token: 0x0600651A RID: 25882 RVA: 0x0024833C File Offset: 0x0024653C
	public void SetIgnore(Collider collider, Collider trigger, bool ignore = true)
	{
		if (this.waterColliders.Count == 0 || !collider)
		{
			return;
		}
		if (!this.GetIgnore(collider))
		{
			if (ignore)
			{
				List<Collider> val = new List<Collider>
				{
					trigger
				};
				foreach (Collider collider2 in this.waterColliders)
				{
					Physics.IgnoreCollision(collider, collider2, true);
				}
				this.ignoredColliders.Add(collider, val);
				return;
			}
		}
		else
		{
			List<Collider> list = this.ignoredColliders[collider];
			if (ignore)
			{
				if (!list.Contains(trigger))
				{
					list.Add(trigger);
					return;
				}
			}
			else if (list.Contains(trigger))
			{
				list.Remove(trigger);
			}
		}
	}

	// Token: 0x0600651B RID: 25883 RVA: 0x002483E0 File Offset: 0x002465E0
	protected void LateUpdate()
	{
		if (this.ignoredColliders == null)
		{
			return;
		}
		for (int i = 0; i < this.ignoredColliders.Count; i++)
		{
			KeyValuePair<Collider, List<Collider>> byIndex = this.ignoredColliders.GetByIndex(i);
			Collider key = byIndex.Key;
			List<Collider> value = byIndex.Value;
			if (key == null)
			{
				this.ignoredColliders.RemoveAt(i--);
			}
			else if (value.Count == 0)
			{
				foreach (Collider collider in this.waterColliders)
				{
					Physics.IgnoreCollision(key, collider, false);
				}
				this.ignoredColliders.RemoveAt(i--);
			}
		}
	}

	// Token: 0x04005468 RID: 21608
	private ListDictionary<Collider, List<Collider>> ignoredColliders;

	// Token: 0x04005469 RID: 21609
	private HashSet<Collider> waterColliders;

	// Token: 0x0400546A RID: 21610
	private global::WaterVisibilityGrid visibilityGrid;

	// Token: 0x0400546B RID: 21611
	public const float IgnoreRadius = 0.01f;

	// Token: 0x0400546C RID: 21612
	private NativeList<int> indicesToCheck;
}
