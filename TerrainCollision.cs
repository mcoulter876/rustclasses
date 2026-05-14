using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UtilityJobs;

// Token: 0x02000DB1 RID: 3505
public class TerrainCollision : global::TerrainExtension
{
	// Token: 0x060060F9 RID: 24825 RVA: 0x00226384 File Offset: 0x00224584
	public override void Setup()
	{
		this.ignoredColliders = new ListDictionary<Collider, List<Collider>>();
		this.terrainCollider = this.terrain.GetComponent<TerrainCollider>();
		this.TerrainIgnoreGrid = new global::TerrainIgnoreGrid();
	}

	// Token: 0x060060FA RID: 24826 RVA: 0x002263B0 File Offset: 0x002245B0
	private void OnDestroy()
	{
		this.TerrainIgnoreGrid.Dispose();
	}

	// Token: 0x060060FB RID: 24827 RVA: 0x002263C0 File Offset: 0x002245C0
	public void Clear()
	{
		if (!this.terrainCollider)
		{
			return;
		}
		foreach (Collider collider in this.ignoredColliders.Keys)
		{
			Physics.IgnoreCollision(collider, this.terrainCollider, false);
		}
		this.ignoredColliders.Clear();
	}

	// Token: 0x060060FC RID: 24828 RVA: 0x00226438 File Offset: 0x00224638
	public void Reset(Collider collider)
	{
		if (!this.terrainCollider || !collider)
		{
			return;
		}
		Physics.IgnoreCollision(collider, this.terrainCollider, false);
		this.ignoredColliders.Remove(collider);
	}

	// Token: 0x060060FD RID: 24829 RVA: 0x0022646C File Offset: 0x0022466C
	public bool GetIgnore(Vector3 pos, float radius = 0.01f)
	{
		bool result;
		using (TimeWarning.New("TerrainCollision.GetIgnore", 0))
		{
			if (this.TerrainIgnoreGrid != null && !this.TerrainIgnoreGrid.Check(pos, radius))
			{
				result = false;
			}
			else
			{
				result = global::GamePhysics.CheckSphere<global::TerrainCollisionTrigger>(pos, radius, 262144, QueryTriggerInteraction.Collide);
			}
		}
		return result;
	}

	// Token: 0x060060FE RID: 24830 RVA: 0x002264CC File Offset: 0x002246CC
	public void GetIgnore(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeArray<bool> results)
	{
		using (TimeWarning.New("TerrainCollision.GetIgnore", 0))
		{
			UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
			{
				Values = results,
				Value = false
			};
			ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			NativeList<int> nativeList = new NativeList<int>(positions.Length, Allocator.TempJob);
			JobHandle jobHandle;
			if (this.TerrainIgnoreGrid != null)
			{
				jobHandle = this.TerrainIgnoreGrid.Check(positions, radii, nativeList);
			}
			else
			{
				jobHandle = new UtilityJobs.GenerateAscSeqListJob
				{
					Values = nativeList,
					Start = 0,
					Step = 1,
					Count = positions.Length
				}.Schedule(default(JobHandle));
			}
			jobHandle.Complete();
			if (!nativeList.IsEmpty)
			{
				NativeArray<Vector3> results2 = new NativeArray<Vector3>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<Vector3> gatherJob = new UtilityJobs.GatherJob<Vector3>
				{
					Results = results2,
					Source = positions,
					Indices = nativeList.AsReadOnly()
				};
				ref gatherJob.RunByRef<UtilityJobs.GatherJob<Vector3>>();
				NativeArray<float> results3 = new NativeArray<float>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.GatherJob<float> gatherJob2 = new UtilityJobs.GatherJob<float>
				{
					Results = results3,
					Source = radii,
					Indices = nativeList.AsReadOnly()
				};
				ref gatherJob2.RunByRef<UtilityJobs.GatherJob<float>>();
				NativeArray<int> values = new NativeArray<int>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UtilityJobs.FillJob<int> fillJob2 = new UtilityJobs.FillJob<int>
				{
					Values = values,
					Value = 262144
				};
				ref fillJob2.RunByRef<UtilityJobs.FillJob<int>>();
				new QueryParameters(262144, false, QueryTriggerInteraction.Collide, false);
				global::GamePhysics.CheckSpheres<global::TerrainCollisionTrigger>(results2.AsReadOnly(), results3.AsReadOnly(), values.AsReadOnly(), results, QueryTriggerInteraction.Collide, 16, global::GamePhysics.MasksToValidate.None);
				Span<bool> values2 = results;
				NativeArray<int>.ReadOnly readOnly = nativeList.AsReadOnly();
				global::CollectionUtil.ScatterOutInplace<bool>(values2, readOnly, false);
				values.Dispose();
				results3.Dispose();
				results2.Dispose();
			}
			nativeList.Dispose();
		}
	}

	// Token: 0x060060FF RID: 24831 RVA: 0x002266D8 File Offset: 0x002248D8
	public bool GetIgnore(RaycastHit hit)
	{
		bool result;
		using (TimeWarning.New("TerrainCollision.GetIgnore", 0))
		{
			if (!(hit.collider is TerrainCollider))
			{
				result = false;
			}
			else if (!this.TerrainIgnoreGrid.Check(hit.point))
			{
				result = false;
			}
			else
			{
				result = (hit.collider is TerrainCollider && this.GetIgnore(hit.point, 0.01f));
			}
		}
		return result;
	}

	// Token: 0x06006100 RID: 24832 RVA: 0x0022675C File Offset: 0x0022495C
	public bool GetIgnore(Collider collider)
	{
		return this.terrainCollider && collider && this.ignoredColliders.Contains(collider);
	}

	// Token: 0x06006101 RID: 24833 RVA: 0x00226784 File Offset: 0x00224984
	public void SetIgnore(Collider collider, Collider trigger, bool ignore = true)
	{
		if (!this.terrainCollider || !collider)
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
				Physics.IgnoreCollision(collider, this.terrainCollider, true);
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

	// Token: 0x06006102 RID: 24834 RVA: 0x00226810 File Offset: 0x00224A10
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
				Physics.IgnoreCollision(key, this.terrainCollider, false);
				this.ignoredColliders.RemoveAt(i--);
			}
		}
	}

	// Token: 0x04005049 RID: 20553
	public global::TerrainIgnoreGrid TerrainIgnoreGrid;

	// Token: 0x0400504A RID: 20554
	public ListDictionary<Collider, List<Collider>> ignoredColliders;

	// Token: 0x0400504B RID: 20555
	public TerrainCollider terrainCollider;

	// Token: 0x0400504C RID: 20556
	public const float IgnoreRadius = 0.01f;
}
