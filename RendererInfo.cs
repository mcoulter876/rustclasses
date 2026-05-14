using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000644 RID: 1604
public class RendererInfo : global::ComponentInfo<Renderer>
{
	// Token: 0x060040A3 RID: 16547 RVA: 0x00187538 File Offset: 0x00185738
	public override void Reset()
	{
		this.component.shadowCastingMode = this.shadows;
		if (this.material)
		{
			this.component.sharedMaterial = this.material;
		}
		SkinnedMeshRenderer skinnedMeshRenderer = this.component as SkinnedMeshRenderer;
		if (skinnedMeshRenderer != null)
		{
			skinnedMeshRenderer.sharedMesh = this.mesh;
			return;
		}
		if (this.component is MeshRenderer)
		{
			this.meshFilter.sharedMesh = this.mesh;
		}
	}

	// Token: 0x060040A4 RID: 16548 RVA: 0x001875B0 File Offset: 0x001857B0
	public override void Setup()
	{
		this.shadows = this.component.shadowCastingMode;
		this.material = this.component.sharedMaterial;
		SkinnedMeshRenderer skinnedMeshRenderer = this.component as SkinnedMeshRenderer;
		if (skinnedMeshRenderer != null)
		{
			this.mesh = skinnedMeshRenderer.sharedMesh;
			return;
		}
		if (this.component is MeshRenderer)
		{
			this.meshFilter = base.GetComponent<MeshFilter>();
			this.mesh = this.meshFilter.sharedMesh;
		}
	}

	// Token: 0x04002D78 RID: 11640
	public ShadowCastingMode shadows;

	// Token: 0x04002D79 RID: 11641
	public Material material;

	// Token: 0x04002D7A RID: 11642
	public Mesh mesh;

	// Token: 0x04002D7B RID: 11643
	public MeshFilter meshFilter;
}
