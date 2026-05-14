using System;
using UnityEngine;

// Token: 0x02000605 RID: 1541
public class CanvasOrderHack : MonoBehaviour
{
	// Token: 0x0600401F RID: 16415 RVA: 0x00184AF8 File Offset: 0x00182CF8
	private void OnEnable()
	{
		foreach (Canvas canvas in base.GetComponentsInChildren<Canvas>(true))
		{
			if (canvas.overrideSorting)
			{
				Canvas canvas2 = canvas;
				int sortingOrder = canvas2.sortingOrder;
				canvas2.sortingOrder = sortingOrder + 1;
			}
		}
		foreach (Canvas canvas3 in base.GetComponentsInChildren<Canvas>(true))
		{
			if (canvas3.overrideSorting)
			{
				Canvas canvas4 = canvas3;
				int sortingOrder = canvas4.sortingOrder;
				canvas4.sortingOrder = sortingOrder - 1;
			}
		}
	}
}
