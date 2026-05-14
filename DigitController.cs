using System;
using UnityEngine;

// Token: 0x0200049E RID: 1182
public class DigitController : MonoBehaviour
{
	// Token: 0x060039AA RID: 14762 RVA: 0x0016686C File Offset: 0x00164A6C
	public void SetDigitActive(int digit)
	{
		for (int i = 0; i < this.AllDigits.Length; i++)
		{
			this.AllDigits[i].gameObject.SetActive(i == digit);
		}
	}

	// Token: 0x060039AB RID: 14763 RVA: 0x001668A4 File Offset: 0x00164AA4
	public void SetAllDigitsTransparency(float normalizedAlpha, MaterialPropertyBlock materialPropertyBlock, int colorProperty)
	{
		for (int i = 0; i < this.AllDigits.Length; i++)
		{
			this.SetDigitTransparency(i, normalizedAlpha, materialPropertyBlock, colorProperty);
		}
	}

	// Token: 0x060039AC RID: 14764 RVA: 0x001668D0 File Offset: 0x00164AD0
	public void SetDigitTransparency(int digit, float normalizedAlpha, MaterialPropertyBlock materialPropertyBlock, int colorProperty)
	{
		MeshRenderer meshRenderer = this.AllDigits[digit];
		meshRenderer.GetPropertyBlock(materialPropertyBlock);
		Color color = materialPropertyBlock.GetColor(colorProperty);
		color.a = Mathf.Lerp(0f, meshRenderer.sharedMaterial.color.a, normalizedAlpha);
		materialPropertyBlock.SetColor(colorProperty, color);
		meshRenderer.SetPropertyBlock(materialPropertyBlock);
	}

	// Token: 0x040025D3 RID: 9683
	public MeshRenderer[] AllDigits;
}
