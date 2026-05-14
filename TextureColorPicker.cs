using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x02000691 RID: 1681
public class TextureColorPicker : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	// Token: 0x06004159 RID: 16729 RVA: 0x00189974 File Offset: 0x00187B74
	public virtual void OnPointerDown(PointerEventData eventData)
	{
		this.OnDrag(eventData);
	}

	// Token: 0x0600415A RID: 16730 RVA: 0x00189980 File Offset: 0x00187B80
	public virtual void OnDrag(PointerEventData eventData)
	{
		RectTransform rectTransform = base.transform as RectTransform;
		Vector2 vector = default(Vector2);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out vector))
		{
			vector.x += rectTransform.rect.width * rectTransform.pivot.x;
			vector.y += rectTransform.rect.height * rectTransform.pivot.y;
			vector.x /= rectTransform.rect.width;
			vector.y /= rectTransform.rect.height;
			Color pixel = this.texture.GetPixel((int)(vector.x * (float)this.texture.width), (int)(vector.y * (float)this.texture.height));
			this.onColorSelected.Invoke(pixel);
		}
	}

	// Token: 0x04002ECD RID: 11981
	public Texture2D texture;

	// Token: 0x04002ECE RID: 11982
	public global::TextureColorPicker.onColorSelectedEvent onColorSelected = new global::TextureColorPicker.onColorSelectedEvent();

	// Token: 0x02000692 RID: 1682
	[Serializable]
	public class onColorSelectedEvent : UnityEvent<Color>
	{
	}
}
