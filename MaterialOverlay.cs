using System;
using UnityEngine;

// Token: 0x02000BED RID: 3053
[ExecuteInEditMode]
public class MaterialOverlay : MonoBehaviour
{
	// Token: 0x060059DF RID: 23007 RVA: 0x001FDF34 File Offset: 0x001FC134
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.material)
		{
			Graphics.Blit(source, destination);
			return;
		}
		for (int i = 0; i < this.material.passCount; i++)
		{
			Graphics.Blit(source, destination, this.material, i);
		}
	}

	// Token: 0x0400480A RID: 18442
	public Material material;
}
