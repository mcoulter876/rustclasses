using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200002D RID: 45
public class SkinViewerEvents : MonoBehaviour
{
	// Token: 0x060000B3 RID: 179 RVA: 0x00004768 File Offset: 0x00002968
	public void OnEnteredFullScreen()
	{
		UnityEvent onEnteredFullScreenEvent = this.OnEnteredFullScreenEvent;
		if (onEnteredFullScreenEvent == null)
		{
			return;
		}
		onEnteredFullScreenEvent.Invoke();
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x0000477C File Offset: 0x0000297C
	public void OnExitFullScreen()
	{
		UnityEvent onExitFullScreenEvent = this.OnExitFullScreenEvent;
		if (onExitFullScreenEvent == null)
		{
			return;
		}
		onExitFullScreenEvent.Invoke();
	}

	// Token: 0x0400007F RID: 127
	public UnityEvent OnEnteredFullScreenEvent = new UnityEvent();

	// Token: 0x04000080 RID: 128
	public UnityEvent OnExitFullScreenEvent = new UnityEvent();
}
