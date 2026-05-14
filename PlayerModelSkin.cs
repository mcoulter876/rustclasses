using System;
using UnityEngine;

// Token: 0x02000676 RID: 1654
public class PlayerModelSkin : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x0600410E RID: 16654 RVA: 0x00188738 File Offset: 0x00186938
	public void Setup(global::SkinSet skin, float hairNum)
	{
		if (!this.SkinRenderer)
		{
			return;
		}
		if (!skin)
		{
			return;
		}
		this.SkinRenderer.enabled = true;
		switch (this.MaterialType)
		{
		case global::PlayerModelSkin.SkinMaterialType.HEAD:
			this.SkinRenderer.sharedMaterial = skin.HeadMaterial;
			return;
		case global::PlayerModelSkin.SkinMaterialType.EYE:
			this.SkinRenderer.sharedMaterial = skin.EyeMaterial;
			return;
		case global::PlayerModelSkin.SkinMaterialType.BODY:
			this.SkinRenderer.sharedMaterial = skin.BodyMaterial;
			return;
		default:
			this.SkinRenderer.sharedMaterial = skin.BodyMaterial;
			return;
		}
	}

	// Token: 0x0600410F RID: 16655 RVA: 0x001887CC File Offset: 0x001869CC
	public void ToggleSkinRenderer(bool toggle)
	{
		if (this.SkinRenderer)
		{
			this.SkinRenderer.enabled = toggle;
		}
	}

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x06004110 RID: 16656 RVA: 0x001887E8 File Offset: 0x001869E8
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004111 RID: 16657 RVA: 0x001887EC File Offset: 0x001869EC
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (!clientside)
		{
			return;
		}
		this.SkinRenderer = base.GetComponent<Renderer>();
	}

	// Token: 0x04002E29 RID: 11817
	public global::PlayerModelSkin.SkinMaterialType MaterialType;

	// Token: 0x04002E2A RID: 11818
	public Renderer SkinRenderer;

	// Token: 0x02000677 RID: 1655
	public enum SkinMaterialType
	{
		// Token: 0x04002E2C RID: 11820
		HEAD,
		// Token: 0x04002E2D RID: 11821
		EYE,
		// Token: 0x04002E2E RID: 11822
		BODY
	}
}
