using System;
using UnityEngine;

// Token: 0x02001299 RID: 4761
public class ClimateBlendTexture : global::ProcessedTexture
{
	// Token: 0x06006F3D RID: 28477 RVA: 0x00277830 File Offset: 0x00275A30
	public ClimateBlendTexture(int width, int height, bool linear = true)
	{
		this.material = base.CreateMaterial("Hidden/ClimateBlendLUTs");
		this.result = base.CreateRenderTexture("Climate Blend Texture", width, height, linear);
		this.result.wrapMode = TextureWrapMode.Clamp;
	}

	// Token: 0x06006F3E RID: 28478 RVA: 0x0027786C File Offset: 0x00275A6C
	public bool CheckLostData()
	{
		if (!this.result.IsCreated())
		{
			this.result.Create();
			return true;
		}
		return false;
	}

	// Token: 0x06006F3F RID: 28479 RVA: 0x0027788C File Offset: 0x00275A8C
	public void Blend(Texture srcLut1, Texture dstLut1, float lerpLut1, Texture srcLut2, Texture dstLut2, float lerpLut2, float lerp, global::ClimateBlendTexture prevLut, float time)
	{
		this.material.SetTexture("_srcLut1", srcLut1);
		this.material.SetTexture("_dstLut1", dstLut1);
		this.material.SetTexture("_srcLut2", srcLut2);
		this.material.SetTexture("_dstLut2", dstLut2);
		this.material.SetTexture("_prevLut", prevLut);
		this.material.SetFloat("_lerpLut1", lerpLut1);
		this.material.SetFloat("_lerpLut2", lerpLut2);
		this.material.SetFloat("_lerp", lerp);
		this.material.SetFloat("_time", time);
		Graphics.Blit(null, this.result, this.material);
	}

	// Token: 0x06006F40 RID: 28480 RVA: 0x00277950 File Offset: 0x00275B50
	public static void Swap(ref global::ClimateBlendTexture a, ref global::ClimateBlendTexture b)
	{
		global::ClimateBlendTexture climateBlendTexture = a;
		a = b;
		b = climateBlendTexture;
	}
}
