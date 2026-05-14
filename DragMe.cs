using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02001227 RID: 4647
public class DragMe : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	// Token: 0x06006DF3 RID: 28147 RVA: 0x00273458 File Offset: 0x00271658
	public virtual void OnBeginDrag(PointerEventData eventData)
	{
	}

	// Token: 0x17000882 RID: 2178
	// (get) Token: 0x06006DF4 RID: 28148 RVA: 0x0027345C File Offset: 0x0027165C
	protected virtual Canvas TopCanvas
	{
		get
		{
			return global::UIRootScaled.DragOverlayCanvas;
		}
	}

	// Token: 0x06006DF5 RID: 28149 RVA: 0x00273464 File Offset: 0x00271664
	public virtual void OnDrag(PointerEventData eventData)
	{
	}

	// Token: 0x06006DF6 RID: 28150 RVA: 0x00273468 File Offset: 0x00271668
	public static void SetDropAppearance()
	{
	}

	// Token: 0x06006DF7 RID: 28151 RVA: 0x0027346C File Offset: 0x0027166C
	public virtual void OnEndDrag(PointerEventData eventData)
	{
	}

	// Token: 0x06006DF8 RID: 28152 RVA: 0x00273470 File Offset: 0x00271670
	public void CancelDrag()
	{
		this.OnEndDrag(new PointerEventData(EventSystem.current));
	}

	// Token: 0x04006740 RID: 26432
	public static global::DragMe dragging;

	// Token: 0x04006741 RID: 26433
	public static GameObject dragIcon;

	// Token: 0x04006742 RID: 26434
	public static Image dragImage;

	// Token: 0x04006743 RID: 26435
	public static object data;

	// Token: 0x04006744 RID: 26436
	[NonSerialized]
	public string dragType = "generic";
}
