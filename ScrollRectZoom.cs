using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020011E5 RID: 4581
public class ScrollRectZoom : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	// Token: 0x17000876 RID: 2166
	// (get) Token: 0x06006D52 RID: 27986 RVA: 0x002719E0 File Offset: 0x0026FBE0
	public RectTransform rectTransform
	{
		get
		{
			return this.scrollRect.transform as RectTransform;
		}
	}

	// Token: 0x06006D53 RID: 27987 RVA: 0x002719F4 File Offset: 0x0026FBF4
	private void OnEnable()
	{
		this.SetZoom(this.zoom, true);
	}

	// Token: 0x06006D54 RID: 27988 RVA: 0x00271A04 File Offset: 0x0026FC04
	public void OnScroll(PointerEventData data)
	{
		if (this.mouseWheelZoom)
		{
			this.SetZoom(this.zoom + this.scrollAmount * data.scrollDelta.y, true);
		}
	}

	// Token: 0x06006D55 RID: 27989 RVA: 0x00271A30 File Offset: 0x0026FC30
	public void SetZoom(float z, bool expZoom = true)
	{
		z = Mathf.Clamp(z, this.min, this.max);
		this.zoom = z;
		Vector2 normalizedPosition = this.scrollRect.normalizedPosition;
		if (expZoom)
		{
			this.scrollRect.content.localScale = Vector3.one * Mathf.Exp(this.zoom);
		}
		else
		{
			this.scrollRect.content.localScale = Vector3.one * this.zoom;
		}
		this.scrollRect.normalizedPosition = normalizedPosition;
	}

	// Token: 0x0400662A RID: 26154
	public UnityEngine.UI.ScrollRectEx scrollRect;

	// Token: 0x0400662B RID: 26155
	public float zoom = 1f;

	// Token: 0x0400662C RID: 26156
	public float max = 1.5f;

	// Token: 0x0400662D RID: 26157
	public float min = 0.5f;

	// Token: 0x0400662E RID: 26158
	public bool mouseWheelZoom = true;

	// Token: 0x0400662F RID: 26159
	public float scrollAmount = 0.2f;
}
