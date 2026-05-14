using System;
using UnityEngine;

// Token: 0x02001296 RID: 4758
public class BlendTexture : global::ProcessedTexture
{
	// Token: 0x06006F34 RID: 28468 RVA: 0x00277438 File Offset: 0x00275638
	public BlendTexture(int width, int height, bool linear = true)
	{
		this.material = base.CreateMaterial("Hidden/BlitCopyAlpha");
		this.result = base.CreateRenderTexture("Blend Texture", width, height, linear);
	}

	// Token: 0x06006F35 RID: 28469 RVA: 0x00277468 File Offset: 0x00275668
	public void Blend(Texture source, Texture target, float alpha)
	{
		this.material.SetTexture("_BlendTex", target);
		this.material.SetFloat("_Alpha", Mathf.Clamp01(alpha));
		Graphics.Blit(source, this.result, this.material);
	}

	// Token: 0x06006F36 RID: 28470 RVA: 0x002774A4 File Offset: 0x002756A4
	public void CopyTo(global::BlendTexture target)
	{
		Graphics.Blit(this.result, target.result);
	}
}
