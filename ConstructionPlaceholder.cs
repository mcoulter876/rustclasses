using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020005BA RID: 1466
[ExecuteInEditMode]
public class ConstructionPlaceholder : global::PrefabAttribute, IPrefabPreProcess
{
	// Token: 0x06003F1B RID: 16155 RVA: 0x0017EA94 File Offset: 0x0017CC94
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		if (clientside && base.enabled)
		{
			if (this.renderer)
			{
				this.MeshFilter = rootObj.GetComponent<MeshFilter>();
				this.MeshRenderer = rootObj.GetComponent<MeshRenderer>();
				if (!this.MeshFilter)
				{
					this.MeshFilter = rootObj.AddComponent<MeshFilter>();
					this.MeshFilter.sharedMesh = this.mesh;
				}
				if (!this.MeshRenderer)
				{
					this.MeshRenderer = rootObj.AddComponent<MeshRenderer>();
					this.MeshRenderer.sharedMaterial = this.material;
					this.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				}
			}
			if (this.collider)
			{
				this.MeshCollider = rootObj.GetComponent<MeshCollider>();
				if (!this.MeshCollider)
				{
					this.MeshCollider = rootObj.AddComponent<MeshCollider>();
					this.MeshCollider.sharedMesh = this.mesh;
				}
			}
		}
	}

	// Token: 0x06003F1C RID: 16156 RVA: 0x0017EB80 File Offset: 0x0017CD80
	protected override Type GetIndexedType()
	{
		return typeof(global::ConstructionPlaceholder);
	}

	// Token: 0x04002B6A RID: 11114
	public Mesh mesh;

	// Token: 0x04002B6B RID: 11115
	public Material material;

	// Token: 0x04002B6C RID: 11116
	public bool renderer;

	// Token: 0x04002B6D RID: 11117
	public bool collider;

	// Token: 0x04002B6E RID: 11118
	[NonSerialized]
	public MeshRenderer MeshRenderer;

	// Token: 0x04002B6F RID: 11119
	[NonSerialized]
	public MeshFilter MeshFilter;

	// Token: 0x04002B70 RID: 11120
	[NonSerialized]
	public MeshCollider MeshCollider;
}
