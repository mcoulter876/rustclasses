using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020012B6 RID: 4790
public class MeshRendererBatch : global::MeshBatch
{
	// Token: 0x170008A2 RID: 2210
	// (get) Token: 0x06006FBE RID: 28606 RVA: 0x00279EDC File Offset: 0x002780DC
	public override int VertexCapacity
	{
		get
		{
			return ConVar.Batching.renderer_capacity;
		}
	}

	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x06006FBF RID: 28607 RVA: 0x00279EE4 File Offset: 0x002780E4
	public override int VertexCutoff
	{
		get
		{
			return ConVar.Batching.renderer_vertices;
		}
	}

	// Token: 0x06006FC0 RID: 28608 RVA: 0x00279EEC File Offset: 0x002780EC
	protected void Awake()
	{
		this.meshFilter = base.GetComponent<MeshFilter>();
		this.meshRenderer = base.GetComponent<MeshRenderer>();
		this.meshData = new global::MeshRendererData();
		this.meshLookup = new global::MeshRendererLookup();
	}

	// Token: 0x06006FC1 RID: 28609 RVA: 0x00279F1C File Offset: 0x0027811C
	public void SetupColor(Color color)
	{
		if (global::MeshRendererBatch.propertyBlock == null)
		{
			global::MeshRendererBatch.propertyBlock = new MaterialPropertyBlock();
		}
		this.meshRenderer.GetPropertyBlock(global::MeshRendererBatch.propertyBlock);
		this.meshRenderer.SetPropertyBlock(global::MeshRendererBatch.propertyBlock);
	}

	// Token: 0x06006FC2 RID: 28610 RVA: 0x00279F50 File Offset: 0x00278150
	public void Setup(Vector3 position, Material material, ShadowCastingMode shadows, int layer, Color color)
	{
		base.transform.position = position;
		this.position = position;
		base.gameObject.layer = layer;
		this.meshRenderer.sharedMaterial = material;
		this.meshRenderer.shadowCastingMode = shadows;
		this.SetupColor(color);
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

	// Token: 0x06006FC3 RID: 28611 RVA: 0x0027A004 File Offset: 0x00278204
	public void Add(global::MeshRendererInstance instance)
	{
		instance.position -= this.position;
		this.meshGroup.Add(instance);
		base.AddVertices(instance.mesh.vertexCount);
	}

	// Token: 0x06006FC4 RID: 28612 RVA: 0x0027A044 File Offset: 0x00278244
	protected override void AllocMemory()
	{
		this.meshGroup = Facepunch.Pool.Get<global::MeshRendererGroup>();
		this.meshData.Alloc();
	}

	// Token: 0x06006FC5 RID: 28613 RVA: 0x0027A05C File Offset: 0x0027825C
	protected override void FreeMemory()
	{
		Facepunch.Pool.Free<global::MeshRendererGroup>(ref this.meshGroup);
		this.meshData.Free();
	}

	// Token: 0x06006FC6 RID: 28614 RVA: 0x0027A074 File Offset: 0x00278274
	protected override void RefreshMesh()
	{
		this.meshLookup.dst.Clear();
		this.meshData.Clear();
		this.meshData.Combine(this.meshGroup, this.meshLookup);
	}

	// Token: 0x06006FC7 RID: 28615 RVA: 0x0027A0A8 File Offset: 0x002782A8
	protected override void ApplyMesh()
	{
		if (!this.meshBatch)
		{
			this.meshBatch = AssetPool.Get<UnityEngine.Mesh>();
		}
		this.meshLookup.Apply();
		this.meshData.Apply(this.meshBatch);
		using (TimeWarning.New("MeshRendererBatch.RecalculateUVMetrics", 0))
		{
			this.meshBatch.RecalculateUVDistributionMetrics(1E-09f);
		}
		this.meshBatch.UploadMeshData(false);
	}

	// Token: 0x06006FC8 RID: 28616 RVA: 0x0027A130 File Offset: 0x00278330
	protected override void ToggleMesh(bool state)
	{
		List<global::MeshRendererLookup.LookupEntry> data = this.meshLookup.src.data;
		for (int i = 0; i < data.Count; i++)
		{
			Renderer renderer = data[i].renderer;
			if (renderer)
			{
				renderer.enabled = !state;
			}
		}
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

	// Token: 0x06006FC9 RID: 28617 RVA: 0x0027A1EC File Offset: 0x002783EC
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
			Facepunch.Pool.Free<global::MeshRendererGroup>(ref this.meshGroup);
		}
		this.meshLookup.src.Clear();
		this.meshLookup.dst.Clear();
	}

	// Token: 0x04006891 RID: 26769
	private Vector3 position;

	// Token: 0x04006892 RID: 26770
	private UnityEngine.Mesh meshBatch;

	// Token: 0x04006893 RID: 26771
	private MeshFilter meshFilter;

	// Token: 0x04006894 RID: 26772
	private MeshRenderer meshRenderer;

	// Token: 0x04006895 RID: 26773
	private global::MeshRendererData meshData;

	// Token: 0x04006896 RID: 26774
	private global::MeshRendererGroup meshGroup;

	// Token: 0x04006897 RID: 26775
	private global::MeshRendererLookup meshLookup;

	// Token: 0x04006898 RID: 26776
	private static MaterialPropertyBlock propertyBlock;
}
