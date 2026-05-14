using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200121B RID: 4635
public abstract class UIRoot : MonoBehaviour
{
	// Token: 0x06006DDD RID: 28125 RVA: 0x00273254 File Offset: 0x00271454
	private void ToggleRaycasters(bool state)
	{
		for (int i = 0; i < this.graphicRaycasters.Length; i++)
		{
			GraphicRaycaster graphicRaycaster = this.graphicRaycasters[i];
			if (graphicRaycaster.enabled != state)
			{
				graphicRaycaster.enabled = state;
			}
		}
	}

	// Token: 0x06006DDE RID: 28126 RVA: 0x00273290 File Offset: 0x00271490
	protected virtual void Awake()
	{
	}

	// Token: 0x06006DDF RID: 28127 RVA: 0x00273294 File Offset: 0x00271494
	protected virtual void Start()
	{
		this.graphicRaycasters = base.GetComponentsInChildren<GraphicRaycaster>(true);
	}

	// Token: 0x06006DE0 RID: 28128 RVA: 0x002732A4 File Offset: 0x002714A4
	protected void Update()
	{
		this.Refresh();
	}

	// Token: 0x06006DE1 RID: 28129
	protected abstract void Refresh();

	// Token: 0x04006726 RID: 26406
	private GraphicRaycaster[] graphicRaycasters;

	// Token: 0x04006727 RID: 26407
	public Canvas overlayCanvas;
}
