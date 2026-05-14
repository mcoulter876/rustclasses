using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020011BF RID: 4543
[RequireComponent(typeof(RawImage))]
public class ImageAlphaRaycastFilter : UIBehaviour, ICanvasRaycastFilter
{
	// Token: 0x1700086B RID: 2155
	// (get) Token: 0x06006D17 RID: 27927 RVA: 0x00270CCC File Offset: 0x0026EECC
	protected RawImage rawImage
	{
		get
		{
			RawImage result;
			if ((result = this.m_rawImage) == null)
			{
				result = (this.m_rawImage = base.GetComponent<RawImage>());
			}
			return result;
		}
	}

	// Token: 0x06006D18 RID: 27928 RVA: 0x00270CF4 File Offset: 0x0026EEF4
	public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (this.rChannelHitTestMinimumThreshold <= 0f)
		{
			return true;
		}
		if (this.rChannelHitTestMinimumThreshold > 1f)
		{
			return false;
		}
		Texture2D texture2D = this.rawImage.mainTexture as Texture2D;
		Vector2 vector;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rawImage.rectTransform, screenPoint, eventCamera, out vector))
		{
			return false;
		}
		Rect pixelAdjustedRect = this.rawImage.GetPixelAdjustedRect();
		vector.x += this.rawImage.rectTransform.pivot.x * pixelAdjustedRect.width;
		vector.y += this.rawImage.rectTransform.pivot.y * pixelAdjustedRect.height;
		vector = new Vector2(vector.x / pixelAdjustedRect.width, vector.y / pixelAdjustedRect.height);
		if (texture2D != null && !texture2D.isReadable)
		{
			return false;
		}
		bool result;
		try
		{
			result = (texture2D.GetPixelBilinear(vector.x, vector.y).r <= this.rChannelHitTestMinimumThreshold);
		}
		catch (UnityException ex)
		{
			Debug.LogError("Using alphaHitTestMinimumThreshold greater than 0 on Graphic whose sprite texture cannot be read. " + ex.Message + " Also make sure to disable sprite packing for this sprite.", this);
			result = true;
		}
		return result;
	}

	// Token: 0x04006554 RID: 25940
	[NonSerialized]
	private RawImage m_rawImage;

	// Token: 0x04006555 RID: 25941
	public float rChannelHitTestMinimumThreshold = 1f;
}
