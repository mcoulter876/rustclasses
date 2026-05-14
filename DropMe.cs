using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200122A RID: 4650
public class DropMe : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	// Token: 0x06006DFB RID: 28155 RVA: 0x002734A0 File Offset: 0x002716A0
	public virtual void OnDrop(PointerEventData eventData)
	{
	}

	// Token: 0x04006747 RID: 26439
	public string[] droppableTypes;
}
