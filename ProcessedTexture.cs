using System;
using UnityEngine;

// Token: 0x0200129B RID: 4763
public class ProcessedTexture
{
	// Token: 0x06006F49 RID: 28489 RVA: 0x002781F4 File Offset: 0x002763F4
	public void Dispose()
	{
		this.DestroyRenderTexture(ref this.result);
		this.DestroyMaterial(ref this.material);
	}

	// Token: 0x06006F4A RID: 28490 RVA: 0x00278210 File Offset: 0x00276410
	protected RenderTexture CreateRenderTexture(string name, int width, int height, bool linear)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, linear ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
		renderTexture.hideFlags = HideFlags.DontSave;
		renderTexture.name = name;
		renderTexture.filterMode = FilterMode.Bilinear;
		renderTexture.anisoLevel = 0;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x06006F4B RID: 28491 RVA: 0x00278248 File Offset: 0x00276448
	protected void DestroyRenderTexture(ref RenderTexture rt)
	{
		if (rt == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(rt);
		rt = null;
	}

	// Token: 0x06006F4C RID: 28492 RVA: 0x00278260 File Offset: 0x00276460
	protected RenderTexture CreateTemporary()
	{
		return RenderTexture.GetTemporary(this.result.width, this.result.height, this.result.depth, this.result.format, this.result.sRGB ? RenderTextureReadWrite.sRGB : RenderTextureReadWrite.Linear);
	}

	// Token: 0x06006F4D RID: 28493 RVA: 0x002782B0 File Offset: 0x002764B0
	protected void ReleaseTemporary(RenderTexture rt)
	{
		RenderTexture.ReleaseTemporary(rt);
	}

	// Token: 0x06006F4E RID: 28494 RVA: 0x002782B8 File Offset: 0x002764B8
	protected Material CreateMaterial(string shader)
	{
		return this.CreateMaterial(Shader.Find(shader));
	}

	// Token: 0x06006F4F RID: 28495 RVA: 0x002782C8 File Offset: 0x002764C8
	protected Material CreateMaterial(Shader shader)
	{
		return new Material(shader)
		{
			hideFlags = HideFlags.DontSave
		};
	}

	// Token: 0x06006F50 RID: 28496 RVA: 0x002782D8 File Offset: 0x002764D8
	protected void DestroyMaterial(ref Material mat)
	{
		if (mat == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(mat);
		mat = null;
	}

	// Token: 0x06006F51 RID: 28497 RVA: 0x002782F0 File Offset: 0x002764F0
	public static implicit operator Texture(global::ProcessedTexture t)
	{
		return t.result;
	}

	// Token: 0x04006861 RID: 26721
	protected RenderTexture result;

	// Token: 0x04006862 RID: 26722
	protected Material material;
}
