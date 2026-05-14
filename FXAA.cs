using System;
using UnityEngine;

// Token: 0x0200135D RID: 4957
[AddComponentMenu("Image Effects/FXAA")]
public class FXAA : global::FXAAPostEffectsBase, IImageEffect
{
	// Token: 0x060071D2 RID: 29138 RVA: 0x00283074 File Offset: 0x00281274
	private void CreateMaterials()
	{
		if (this.mat == null)
		{
			this.mat = base.CheckShaderAndCreateMaterial(this.shader, this.mat);
		}
	}

	// Token: 0x060071D3 RID: 29139 RVA: 0x0028309C File Offset: 0x0028129C
	private void Start()
	{
		this.CreateMaterials();
		base.CheckSupport(false);
	}

	// Token: 0x060071D4 RID: 29140 RVA: 0x002830AC File Offset: 0x002812AC
	public bool IsActive()
	{
		return base.enabled;
	}

	// Token: 0x060071D5 RID: 29141 RVA: 0x002830B4 File Offset: 0x002812B4
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.CreateMaterials();
		float num = 1f / (float)Screen.width;
		float num2 = 1f / (float)Screen.height;
		this.mat.SetVector("_rcpFrame", new Vector4(num, num2, 0f, 0f));
		this.mat.SetVector("_rcpFrameOpt", new Vector4(num * 2f, num2 * 2f, num * 0.5f, num2 * 0.5f));
		Graphics.Blit(source, destination, this.mat);
	}

	// Token: 0x04006B40 RID: 27456
	public Shader shader;

	// Token: 0x04006B41 RID: 27457
	private Material mat;
}
