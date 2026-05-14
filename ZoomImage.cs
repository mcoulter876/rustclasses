using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200109A RID: 4250
public class ZoomImage : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	// Token: 0x06006B03 RID: 27395 RVA: 0x0026ADD4 File Offset: 0x00268FD4
	private void Awake()
	{
		this._thisTransform = (base.transform as RectTransform);
		this._scale.Set(this._initialScale, this._initialScale, 1f);
		this._thisTransform.localScale = this._scale;
	}

	// Token: 0x06006B04 RID: 27396 RVA: 0x0026AE14 File Offset: 0x00269014
	public void OnScroll(PointerEventData eventData)
	{
		Vector2 a;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(this._thisTransform, Input.mousePosition, null, out a);
		float y = eventData.scrollDelta.y;
		if (y > 0f && this._scale.x < this._maximumScale)
		{
			this._scale.Set(this._scale.x + this._scaleIncrement, this._scale.y + this._scaleIncrement, 1f);
			this._thisTransform.localScale = this._scale;
			this._thisTransform.anchoredPosition -= a * this._scaleIncrement;
			return;
		}
		if (y < 0f && this._scale.x > this._minimumScale)
		{
			this._scale.Set(this._scale.x - this._scaleIncrement, this._scale.y - this._scaleIncrement, 1f);
			this._thisTransform.localScale = this._scale;
			this._thisTransform.anchoredPosition += a * this._scaleIncrement;
		}
	}

	// Token: 0x04005E5D RID: 24157
	[SerializeField]
	private float _minimumScale = 0.5f;

	// Token: 0x04005E5E RID: 24158
	[SerializeField]
	private float _initialScale = 1f;

	// Token: 0x04005E5F RID: 24159
	[SerializeField]
	private float _maximumScale = 3f;

	// Token: 0x04005E60 RID: 24160
	[SerializeField]
	private float _scaleIncrement = 0.5f;

	// Token: 0x04005E61 RID: 24161
	[HideInInspector]
	private Vector3 _scale;

	// Token: 0x04005E62 RID: 24162
	private RectTransform _thisTransform;
}
