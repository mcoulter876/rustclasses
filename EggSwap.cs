using System;
using UnityEngine;

// Token: 0x020003CE RID: 974
public class EggSwap : MonoBehaviour
{
	// Token: 0x0600361F RID: 13855 RVA: 0x00156838 File Offset: 0x00154A38
	public void Show(int index)
	{
		this.HideAll();
		this.eggRenderers[index].enabled = true;
	}

	// Token: 0x06003620 RID: 13856 RVA: 0x00156850 File Offset: 0x00154A50
	public void HideAll()
	{
		Renderer[] array = this.eggRenderers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
	}

	// Token: 0x0400219E RID: 8606
	public Renderer[] eggRenderers;
}
