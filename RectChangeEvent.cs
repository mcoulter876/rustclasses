using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x0200122F RID: 4655
public class RectChangeEvent : UIBehaviour
{
	// Token: 0x06006E09 RID: 28169 RVA: 0x002735C0 File Offset: 0x002717C0
	protected override void OnRectTransformDimensionsChange()
	{
		this.action.Invoke();
	}

	// Token: 0x0400674F RID: 26447
	public UnityEvent action;
}
