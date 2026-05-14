using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015EE RID: 5614
	public class MarchingCubeManager : FacepunchBehaviour
	{
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06007C94 RID: 31892 RVA: 0x002C0928 File Offset: 0x002BEB28
		public static MarchingCubeManager Instance
		{
			get
			{
				if (MarchingCubeManager._instance != null)
				{
					return MarchingCubeManager._instance;
				}
				GameObject gameObject = new GameObject("MarchingCubeManager");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				MarchingCubeManager._instance = gameObject.AddComponent<MarchingCubeManager>();
				return MarchingCubeManager._instance;
			}
		}

		// Token: 0x06007C95 RID: 31893 RVA: 0x002C0958 File Offset: 0x002BEB58
		public void Awake()
		{
			this.AllCubesList = new List<MarchingCubesGenerator>();
			this._cubesWaitingForGeneration = new ListHashSet<MarchingCubesGenerator>();
			this._toAssignPhysics = new BufferList<MarchingCubesGenerator>();
		}

		// Token: 0x06007C96 RID: 31894 RVA: 0x002C097C File Offset: 0x002BEB7C
		public void FixedUpdate()
		{
			if (this._toAssignPhysics.Count == 0)
			{
				return;
			}
			using (TimeWarning.New("PhysicsBakeComplete", 0))
			{
				this._physicsBakeHandle.Complete();
				this._physicsBakeHandle = default(JobHandle);
			}
			using (TimeWarning.New("PhysicsMeshAssign", 0))
			{
				foreach (MarchingCubesGenerator marchingCubesGenerator in this._toAssignPhysics)
				{
					marchingCubesGenerator.MeshCollider.sharedMesh = marchingCubesGenerator.Mesh;
				}
			}
			this._toAssignPhysics.Clear();
		}

		// Token: 0x06007C97 RID: 31895 RVA: 0x002C0A50 File Offset: 0x002BEC50
		public void LateUpdate()
		{
			this.ProcessQueue();
		}

		// Token: 0x06007C98 RID: 31896 RVA: 0x002C0A58 File Offset: 0x002BEC58
		public void Add(MarchingCubesGenerator cubes)
		{
			this.AllCubesList.Add(cubes);
		}

		// Token: 0x06007C99 RID: 31897 RVA: 0x002C0A68 File Offset: 0x002BEC68
		public void Remove(MarchingCubesGenerator cubes)
		{
			this.AllCubesList.Remove(cubes);
		}

		// Token: 0x06007C9A RID: 31898 RVA: 0x002C0A78 File Offset: 0x002BEC78
		public void EnqueueUpdate(MarchingCubesGenerator cubes)
		{
			this._cubesWaitingForGeneration.TryAdd(cubes);
		}

		// Token: 0x06007C9B RID: 31899 RVA: 0x002C0A88 File Offset: 0x002BEC88
		private void ProcessQueue()
		{
			if (this._cubesWaitingForGeneration.Count == 0)
			{
				return;
			}
			int count = this._cubesWaitingForGeneration.Count;
			NativeArray<JobHandle> jobs = new NativeArray<JobHandle>(count, Allocator.Temp, NativeArrayOptions.ClearMemory);
			for (int i = 0; i < count; i++)
			{
				jobs[i] = this._cubesWaitingForGeneration[i].ScheduleMarch();
			}
			JobHandle.CompleteAll(jobs);
			NativeArray<int> meshIds = new NativeArray<int>(this._cubesWaitingForGeneration.Count, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			for (int j = 0; j < count; j++)
			{
				this._cubesWaitingForGeneration[j].ApplyUpdate(false);
				meshIds[j] = this._cubesWaitingForGeneration[j].MeshInstanceId;
				this._toAssignPhysics.Add(this._cubesWaitingForGeneration[j]);
			}
			this._physicsBakeHandle = new BakePhysicsMeshesJob
			{
				MeshIds = meshIds
			}.Schedule(count, 1, this._physicsBakeHandle);
			meshIds.Dispose(this._physicsBakeHandle);
			this._cubesWaitingForGeneration.Clear();
		}

		// Token: 0x040077A7 RID: 30631
		private static MarchingCubeManager _instance;

		// Token: 0x040077A8 RID: 30632
		public List<MarchingCubesGenerator> AllCubesList;

		// Token: 0x040077A9 RID: 30633
		private ListHashSet<MarchingCubesGenerator> _cubesWaitingForGeneration;

		// Token: 0x040077AA RID: 30634
		private BufferList<MarchingCubesGenerator> _toAssignPhysics;

		// Token: 0x040077AB RID: 30635
		private JobHandle _physicsBakeHandle;
	}
}
