using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011C2 RID: 4546
public class UIPaintableImage : MonoBehaviour
{
	// Token: 0x1700086D RID: 2157
	// (get) Token: 0x06006D1D RID: 27933 RVA: 0x00270E80 File Offset: 0x0026F080
	public RectTransform rectTransform
	{
		get
		{
			return base.transform as RectTransform;
		}
	}

	// Token: 0x0400655E RID: 25950
	public RawImage image;

	// Token: 0x0400655F RID: 25951
	public int texSize = 64;

	// Token: 0x04006560 RID: 25952
	public Color clearColor = Color.clear;

	// Token: 0x04006561 RID: 25953
	public FilterMode filterMode = FilterMode.Bilinear;

	// Token: 0x04006562 RID: 25954
	public bool mipmaps;

	// Token: 0x04006563 RID: 25955
	public bool readOnly;

	// Token: 0x020011C3 RID: 4547
	public enum DrawMode
	{
		// Token: 0x04006565 RID: 25957
		AlphaBlended,
		// Token: 0x04006566 RID: 25958
		Additive,
		// Token: 0x04006567 RID: 25959
		Lighten,
		// Token: 0x04006568 RID: 25960
		Erase
	}
}
