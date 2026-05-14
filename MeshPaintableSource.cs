using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000664 RID: 1636
public class MeshPaintableSource : MonoBehaviour, IClientComponent
{
	// Token: 0x060040DE RID: 16606 RVA: 0x00187C1C File Offset: 0x00185E1C
	public void Init()
	{
		if (this.texture == null)
		{
			this.texture = new Texture2D(this.texWidth, this.texHeight, TextureFormat.ARGB32, false);
			this.texture.name = "MeshPaintableSource_" + base.gameObject.name;
			this.texture.wrapMode = TextureWrapMode.Clamp;
			this.texture.Clear(Color.clear);
		}
		if (global::MeshPaintableSource.block == null)
		{
			global::MeshPaintableSource.block = new MaterialPropertyBlock();
		}
		else
		{
			global::MeshPaintableSource.block.Clear();
		}
		this.UpdateMaterials(global::MeshPaintableSource.block, null, false, this.isSelected);
		List<Renderer> list = Pool.Get<List<Renderer>>();
		Transform transform = this.applyToAllRenderers ? base.transform.root : base.transform;
		if (this.applyToSkinRenderers)
		{
			global::BaseEntity componentInParent = base.GetComponentInParent<global::BaseEntity>(true);
			if (componentInParent != null)
			{
				transform = componentInParent.transform;
			}
		}
		transform.GetComponentsInChildren<Renderer>(true, list);
		foreach (Renderer renderer in list)
		{
			global::PlayerModelSkin playerModelSkin;
			if (!this.ignoreRenderers.Contains(renderer) && (this.applyToSkinRenderers || !renderer.TryGetComponent<global::PlayerModelSkin>(out playerModelSkin)))
			{
				renderer.SetPropertyBlock(global::MeshPaintableSource.block);
			}
		}
		if (this.extraRenderers != null)
		{
			foreach (Renderer renderer2 in this.extraRenderers)
			{
				if (renderer2 != null)
				{
					renderer2.SetPropertyBlock(global::MeshPaintableSource.block);
				}
			}
		}
		if (this.applyToFirstPersonLegs && this.legRenderer != null)
		{
			this.legRenderer.SetPropertyBlock(global::MeshPaintableSource.block);
		}
		Pool.FreeUnmanaged<Renderer>(ref list);
	}

	// Token: 0x060040DF RID: 16607 RVA: 0x00187DE4 File Offset: 0x00185FE4
	public void Free()
	{
		if (this.texture)
		{
			UnityEngine.Object.Destroy(this.texture);
			this.texture = null;
		}
	}

	// Token: 0x060040E0 RID: 16608 RVA: 0x00187E08 File Offset: 0x00186008
	public void OnDestroy()
	{
		this.Free();
	}

	// Token: 0x060040E1 RID: 16609 RVA: 0x00187E10 File Offset: 0x00186010
	public virtual void UpdateMaterials(MaterialPropertyBlock block, Texture2D textureOverride = null, bool forEditing = false, bool isSelected = false)
	{
		block.SetTexture(this.replacementTextureName, textureOverride ?? this.texture);
	}

	// Token: 0x060040E2 RID: 16610 RVA: 0x00187E2C File Offset: 0x0018602C
	public virtual Color32[] UpdateFrom(Texture2D input)
	{
		this.Init();
		Color32[] pixels = input.GetPixels32();
		this.texture.SetPixels32(pixels);
		this.texture.Apply(true, false);
		return pixels;
	}

	// Token: 0x060040E3 RID: 16611 RVA: 0x00187E60 File Offset: 0x00186060
	public void Load(byte[] data)
	{
		this.Init();
		if (data != null)
		{
			this.texture.LoadImage(data);
			this.texture.Apply(true, false);
		}
	}

	// Token: 0x060040E4 RID: 16612 RVA: 0x00187E88 File Offset: 0x00186088
	public void Clear()
	{
		if (this.texture == null)
		{
			return;
		}
		this.texture.Clear(new Color(0f, 0f, 0f, 0f));
		this.texture.Apply(true, false);
	}

	// Token: 0x04002DD0 RID: 11728
	public Vector4 uvRange = new Vector4(0f, 0f, 1f, 1f);

	// Token: 0x04002DD1 RID: 11729
	public int texWidth = 256;

	// Token: 0x04002DD2 RID: 11730
	public int texHeight = 128;

	// Token: 0x04002DD3 RID: 11731
	public string replacementTextureName = "_DecalTexture";

	// Token: 0x04002DD4 RID: 11732
	public float cameraFOV = 60f;

	// Token: 0x04002DD5 RID: 11733
	public float cameraDistance = 2f;

	// Token: 0x04002DD6 RID: 11734
	[NonSerialized]
	public Texture2D texture;

	// Token: 0x04002DD7 RID: 11735
	public GameObject sourceObject;

	// Token: 0x04002DD8 RID: 11736
	public Mesh collisionMesh;

	// Token: 0x04002DD9 RID: 11737
	public Vector3 localPosition;

	// Token: 0x04002DDA RID: 11738
	public Vector3 localRotation;

	// Token: 0x04002DDB RID: 11739
	public bool applyToAllRenderers = true;

	// Token: 0x04002DDC RID: 11740
	public Renderer[] extraRenderers;

	// Token: 0x04002DDD RID: 11741
	public List<Renderer> ignoreRenderers;

	// Token: 0x04002DDE RID: 11742
	public bool paint3D;

	// Token: 0x04002DDF RID: 11743
	public bool applyToSkinRenderers = true;

	// Token: 0x04002DE0 RID: 11744
	public bool applyToFirstPersonLegs = true;

	// Token: 0x04002DE1 RID: 11745
	[NonSerialized]
	public bool isSelected;

	// Token: 0x04002DE2 RID: 11746
	[NonSerialized]
	public Renderer legRenderer;

	// Token: 0x04002DE3 RID: 11747
	private static MaterialPropertyBlock block;
}
