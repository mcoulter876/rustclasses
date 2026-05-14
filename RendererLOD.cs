using System;
using Rust.Rendering.IndirectInstancing;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000B05 RID: 2821
public class RendererLOD : Rust.Rendering.IndirectInstancing.InstancedLODComponent, global::IBatchingHandler, IPrefabPreProcess, ICustomMaterialReplacer, global::IHLODMeshSource
{
	// Token: 0x060055DC RID: 21980 RVA: 0x001E86B4 File Offset: 0x001E68B4
	public Mesh GetFinalLodMesh(out Matrix4x4 localToWorldMatrix)
	{
		localToWorldMatrix = base.transform.localToWorldMatrix;
		for (int i = this.States.Length - 1; i >= 0; i--)
		{
			Mesh mesh = null;
			MeshFilter meshFilter;
			if (this.States[i].renderer != null && this.States[i].renderer.TryGetComponent<MeshFilter>(out meshFilter))
			{
				mesh = meshFilter.sharedMesh;
			}
			if (mesh != null)
			{
				localToWorldMatrix = this.States[i].renderer.transform.localToWorldMatrix;
				return mesh;
			}
		}
		return null;
	}

	// Token: 0x170006B4 RID: 1716
	// (get) Token: 0x060055DD RID: 21981 RVA: 0x001E8744 File Offset: 0x001E6944
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060055DE RID: 21982 RVA: 0x001E8748 File Offset: 0x001E6948
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x0400440E RID: 17422
	public float minDistanceMultiplier;

	// Token: 0x0400440F RID: 17423
	public global::RendererLOD.State[] States;

	// Token: 0x04004410 RID: 17424
	public bool shouldNotifyOnLODChange;

	// Token: 0x04004411 RID: 17425
	[ReadOnly]
	public MeshRenderer collapsedRenderer;

	// Token: 0x04004412 RID: 17426
	[ReadOnly]
	public MeshFilter collapsedFilter;

	// Token: 0x02000B06 RID: 2822
	[Serializable]
	public class State
	{
		// Token: 0x04004413 RID: 17427
		public float distance;

		// Token: 0x04004414 RID: 17428
		public Renderer renderer;

		// Token: 0x04004415 RID: 17429
		[NonSerialized]
		public MeshFilter filter;

		// Token: 0x04004416 RID: 17430
		[NonSerialized]
		public ShadowCastingMode shadowMode;

		// Token: 0x04004417 RID: 17431
		[NonSerialized]
		public bool isImpostor;

		// Token: 0x04004418 RID: 17432
		[ReadOnly]
		public bool hasCached;

		// Token: 0x04004419 RID: 17433
		[ReadOnly]
		public Mesh stateMesh;

		// Token: 0x0400441A RID: 17434
		[ReadOnly]
		public Material[] stateMaterials;

		// Token: 0x0400441B RID: 17435
		[ReadOnly]
		public ShadowCastingMode cachedShadowMode;
	}
}
