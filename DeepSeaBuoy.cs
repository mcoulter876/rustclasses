using System;
using UnityEngine;

// Token: 0x02000832 RID: 2098
public class DeepSeaBuoy : MonoBehaviour
{
	// Token: 0x060048DF RID: 18655 RVA: 0x001ABD38 File Offset: 0x001A9F38
	private void OnEnable()
	{
		this.UpdateLights();
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x001ABD40 File Offset: 0x001A9F40
	public void UpdateLights()
	{
		global::DeepSeaManager deepSeaManager = global::DeepSeaManager.Get(false);
		bool flag = deepSeaManager != null && deepSeaManager.IsAccessible();
		if (this.lightClosed != null)
		{
			this.lightClosed.SetActive(!flag);
		}
		if (this.lightOpen != null)
		{
			this.lightOpen.SetActive(flag);
		}
		if (global::DeepSeaBuoy.propertyBlock == null)
		{
			global::DeepSeaBuoy.propertyBlock = new MaterialPropertyBlock();
		}
		global::DeepSeaBuoy.propertyBlock.SetColor(global::DeepSeaBuoy.EmissionColor, flag ? this.colorOpen : this.colorClosed);
		foreach (MeshRenderer meshRenderer in this.meshRenderers)
		{
			if (meshRenderer != null)
			{
				meshRenderer.SetPropertyBlock(global::DeepSeaBuoy.propertyBlock);
			}
		}
	}

	// Token: 0x0400351C RID: 13596
	[SerializeField]
	private MeshRenderer[] meshRenderers;

	// Token: 0x0400351D RID: 13597
	[SerializeField]
	[ColorUsage(true, true)]
	private Color colorOpen = Color.green;

	// Token: 0x0400351E RID: 13598
	[SerializeField]
	[ColorUsage(true, true)]
	private Color colorClosed = Color.red;

	// Token: 0x0400351F RID: 13599
	[SerializeField]
	private GameObject lightClosed;

	// Token: 0x04003520 RID: 13600
	[SerializeField]
	private GameObject lightOpen;

	// Token: 0x04003521 RID: 13601
	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	// Token: 0x04003522 RID: 13602
	private static MaterialPropertyBlock propertyBlock;
}
