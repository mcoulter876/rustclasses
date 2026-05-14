using System;
using ConVar;
using Facepunch;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020012B5 RID: 4789
public class MeshDataBatch : global::MeshBatch
{
	// Token: 0x170008A0 RID: 2208
	// (get) Token: 0x06006FB2 RID: 28594 RVA: 0x00279C34 File Offset: 0x00277E34
	public override int VertexCapacity
	{
		get
		{
			return ConVar.Batching.renderer_capacity;
		}
	}

	// Token: 0x170008A1 RID: 2209
	// (get) Token: 0x06006FB3 RID: 28595 RVA: 0x00279C3C File Offset: 0x00277E3C
	public override int VertexCutoff
	{
		get
		{
			return ConVar.Batching.renderer_vertices;
		}
	}

	// Token: 0x06006FB4 RID: 28596 RVA: 0x00279C44 File Offset: 0x00277E44
	protected void Awake()
	{
		this.meshFilter = base.GetComponent<MeshFilter>();
		this.meshRenderer = base.GetComponent<MeshRenderer>();
		this.meshData = new global::MeshData();
	}

	// Token: 0x06006FB5 RID: 28597 RVA: 0x00279C6C File Offset: 0x00277E6C
	public void Setup(Vector3 position, Material material, ShadowCastingMode shadows, int layer)
	{
		base.transform.position = position;
		this.position = position;
		base.gameObject.layer = layer;
		this.meshRenderer.sharedMaterial = material;
		this.meshRenderer.shadowCastingMode = shadows;
		if (shadows == ShadowCastingMode.ShadowsOnly)
		{
			this.meshRenderer.receiveShadows = false;
			this.meshRenderer.motionVectors = false;
			this.meshRenderer.lightProbeUsage = LightProbeUsage.Off;
			this.meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
			return;
		}
		this.meshRenderer.receiveShadows = true;
		this.meshRenderer.motionVectors = true;
		this.meshRenderer.lightProbeUsage = LightProbeUsage.BlendProbes;
		this.meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
	}

	// Token: 0x06006FB6 RID: 28598 RVA: 0x00279D18 File Offset: 0x00277F18
	public void Add(global::MeshInstance instance)
	{
		instance.position -= this.position;
		this.meshGroup.Add(instance);
		base.AddVertices(instance.mesh.vertexCount);
	}

	// Token: 0x06006FB7 RID: 28599 RVA: 0x00279D58 File Offset: 0x00277F58
	protected override void AllocMemory()
	{
		this.meshGroup = Facepunch.Pool.Get<global::MeshGroup>();
		this.meshData.Alloc();
	}

	// Token: 0x06006FB8 RID: 28600 RVA: 0x00279D70 File Offset: 0x00277F70
	protected override void FreeMemory()
	{
		Facepunch.Pool.Free<global::MeshGroup>(ref this.meshGroup);
		this.meshData.Free();
	}

	// Token: 0x06006FB9 RID: 28601 RVA: 0x00279D88 File Offset: 0x00277F88
	protected override void RefreshMesh()
	{
		this.meshData.Clear();
		this.meshData.Combine(this.meshGroup);
	}

	// Token: 0x06006FBA RID: 28602 RVA: 0x00279DA8 File Offset: 0x00277FA8
	protected override void ApplyMesh()
	{
		if (!this.meshBatch)
		{
			this.meshBatch = AssetPool.Get<UnityEngine.Mesh>();
		}
		this.meshData.Apply(this.meshBatch);
		this.meshBatch.UploadMeshData(false);
		this.meshBatch.RecalculateUVDistributionMetrics(1E-09f);
	}

	// Token: 0x06006FBB RID: 28603 RVA: 0x00279DFC File Offset: 0x00277FFC
	protected override void ToggleMesh(bool state)
	{
		if (state)
		{
			if (this.meshFilter)
			{
				this.meshFilter.sharedMesh = this.meshBatch;
			}
			if (this.meshRenderer)
			{
				this.meshRenderer.enabled = true;
				return;
			}
		}
		else
		{
			if (this.meshFilter)
			{
				this.meshFilter.sharedMesh = null;
			}
			if (this.meshRenderer)
			{
				this.meshRenderer.enabled = false;
			}
		}
	}

	// Token: 0x06006FBC RID: 28604 RVA: 0x00279E78 File Offset: 0x00278078
	protected override void OnPooled()
	{
		if (this.meshFilter)
		{
			this.meshFilter.sharedMesh = null;
		}
		if (this.meshBatch)
		{
			AssetPool.Free(ref this.meshBatch);
		}
		this.meshData.Free();
		if (this.meshGroup != null)
		{
			Facepunch.Pool.Free<global::MeshGroup>(ref this.meshGroup);
		}
	}

	// Token: 0x0400688B RID: 26763
	private Vector3 position;

	// Token: 0x0400688C RID: 26764
	private UnityEngine.Mesh meshBatch;

	// Token: 0x0400688D RID: 26765
	private MeshFilter meshFilter;

	// Token: 0x0400688E RID: 26766
	private MeshRenderer meshRenderer;

	// Token: 0x0400688F RID: 26767
	private global::MeshData meshData;

	// Token: 0x04006890 RID: 26768
	private global::MeshGroup meshGroup;
}
