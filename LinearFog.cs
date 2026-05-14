using System;
using UnityEngine;

// Token: 0x02000BEC RID: 3052
[ExecuteInEditMode]
public class LinearFog : MonoBehaviour
{
	// Token: 0x060059DD RID: 23005 RVA: 0x001FDE34 File Offset: 0x001FC034
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.fogMaterial)
		{
			Graphics.Blit(source, destination);
			return;
		}
		this.fogMaterial.SetColor("_FogColor", this.fogColor);
		this.fogMaterial.SetFloat("_Start", this.fogStart);
		this.fogMaterial.SetFloat("_Range", this.fogRange);
		this.fogMaterial.SetFloat("_Density", this.fogDensity);
		if (this.fogSky)
		{
			this.fogMaterial.SetFloat("_CutOff", 2f);
		}
		else
		{
			this.fogMaterial.SetFloat("_CutOff", 1f);
		}
		for (int i = 0; i < this.fogMaterial.passCount; i++)
		{
			Graphics.Blit(source, destination, this.fogMaterial, i);
		}
	}

	// Token: 0x04004804 RID: 18436
	public Material fogMaterial;

	// Token: 0x04004805 RID: 18437
	public Color fogColor = Color.white;

	// Token: 0x04004806 RID: 18438
	public float fogStart;

	// Token: 0x04004807 RID: 18439
	public float fogRange = 1f;

	// Token: 0x04004808 RID: 18440
	public float fogDensity = 1f;

	// Token: 0x04004809 RID: 18441
	public bool fogSky;
}
