using System;
using UnityEngine;

// Token: 0x02001297 RID: 4759
public class BlurTexture : global::ProcessedTexture
{
	// Token: 0x06006F37 RID: 28471 RVA: 0x002774B8 File Offset: 0x002756B8
	public BlurTexture(int width, int height, bool linear = true)
	{
		this.material = base.CreateMaterial("Hidden/Rust/SeparableBlur");
		this.result = base.CreateRenderTexture("Blur Texture", width, height, linear);
	}

	// Token: 0x06006F38 RID: 28472 RVA: 0x002774E8 File Offset: 0x002756E8
	public void Blur(float radius)
	{
		this.Blur(this.result, radius);
	}

	// Token: 0x06006F39 RID: 28473 RVA: 0x002774F8 File Offset: 0x002756F8
	public void Blur(Texture source, float radius)
	{
		RenderTexture renderTexture = base.CreateTemporary();
		this.material.SetVector("offsets", new Vector4(radius / (float)Screen.width, 0f, 0f, 0f));
		Graphics.Blit(source, renderTexture, this.material, 0);
		this.material.SetVector("offsets", new Vector4(0f, radius / (float)Screen.height, 0f, 0f));
		Graphics.Blit(renderTexture, this.result, this.material, 0);
		base.ReleaseTemporary(renderTexture);
	}
}
