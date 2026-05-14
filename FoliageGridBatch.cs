using System;
using ConVar;
using Facepunch;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020012A6 RID: 4774
public class FoliageGridBatch : global::MeshBatch
{
	// Token: 0x17000897 RID: 2199
	// (get) Token: 0x06006F6D RID: 28525 RVA: 0x00278B08 File Offset: 0x00276D08
	public override int VertexCapacity
	{
		get
		{
			return ConVar.Batching.renderer_capacity;
		}
	}

	// Token: 0x17000898 RID: 2200
	// (get) Token: 0x06006F6E RID: 28526 RVA: 0x00278B10 File Offset: 0x00276D10
	public override int VertexCutoff
	{
		get
		{
			return ConVar.Batching.renderer_vertices;
		}
	}

	// Token: 0x06006F6F RID: 28527 RVA: 0x00278B18 File Offset: 0x00276D18
	protected void Awake()
	{
		this.hasRunAwake = true;
		this.meshFilter = base.GetComponent<MeshFilter>();
		this.meshRenderer = base.GetComponent<MeshRenderer>();
		this.meshData = new global::FoliageGridMeshData();
	}

	// Token: 0x06006F70 RID: 28528 RVA: 0x00278B44 File Offset: 0x00276D44
	public void Setup(Vector3 position, Material material, ShadowCastingMode shadows, int layer)
	{
		if (!this.hasRunAwake)
		{
			this.Awake();
		}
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

	// Token: 0x06006F71 RID: 28529 RVA: 0x00278C00 File Offset: 0x00276E00
	public void Add(global::MeshInstance instance)
	{
		instance.position -= this.position;
		this.meshGroup.Add(instance);
		base.AddVertices(instance.mesh.vertexCount);
	}

	// Token: 0x06006F72 RID: 28530 RVA: 0x00278C40 File Offset: 0x00276E40
	protected override void AllocMemory()
	{
		this.meshGroup = Facepunch.Pool.Get<global::MeshGroup>();
		this.meshData.Alloc();
	}

	// Token: 0x06006F73 RID: 28531 RVA: 0x00278C58 File Offset: 0x00276E58
	protected override void FreeMemory()
	{
		Facepunch.Pool.Free<global::MeshGroup>(ref this.meshGroup);
		this.meshData.Free();
	}

	// Token: 0x06006F74 RID: 28532 RVA: 0x00278C70 File Offset: 0x00276E70
	protected override void RefreshMesh()
	{
		this.meshData.Clear();
		this.meshData.Combine(this.meshGroup);
	}

	// Token: 0x06006F75 RID: 28533 RVA: 0x00278C90 File Offset: 0x00276E90
	protected override void ApplyMesh()
	{
		if (!this.meshBatch)
		{
			this.meshBatch = AssetPool.Get<UnityEngine.Mesh>();
		}
		this.meshData.Apply(this.meshBatch);
		this.meshBatch.UploadMeshData(false);
	}

	// Token: 0x06006F76 RID: 28534 RVA: 0x00278CC8 File Offset: 0x00276EC8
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

	// Token: 0x06006F77 RID: 28535 RVA: 0x00278D44 File Offset: 0x00276F44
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

	// Token: 0x0400687B RID: 26747
	private Vector3 position;

	// Token: 0x0400687C RID: 26748
	private UnityEngine.Mesh meshBatch;

	// Token: 0x0400687D RID: 26749
	private MeshFilter meshFilter;

	// Token: 0x0400687E RID: 26750
	private MeshRenderer meshRenderer;

	// Token: 0x0400687F RID: 26751
	private global::FoliageGridMeshData meshData;

	// Token: 0x04006880 RID: 26752
	private global::MeshGroup meshGroup;

	// Token: 0x04006881 RID: 26753
	private bool hasRunAwake;
}
