using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200114A RID: 4426
public class SquareBorder : MonoBehaviour
{
	// Token: 0x06006C1F RID: 27679 RVA: 0x0026E2EC File Offset: 0x0026C4EC
	private void Update()
	{
		if (this._lastSize != this.Size)
		{
			this.Top.offsetMin = new Vector2(0f, -this.Size);
			this.Bottom.offsetMax = new Vector2(0f, this.Size);
			this.Left.offsetMin = new Vector2(0f, this.Size);
			this.Left.offsetMax = new Vector2(this.Size, -this.Size);
			this.Right.offsetMin = new Vector2(-this.Size, this.Size);
			this.Right.offsetMax = new Vector2(0f, -this.Size);
			this._lastSize = this.Size;
		}
		if (this._lastColor != this.Color)
		{
			this.TopImage.color = this.Color;
			this.BottomImage.color = this.Color;
			this.LeftImage.color = this.Color;
			this.RightImage.color = this.Color;
			this._lastColor = this.Color;
		}
	}

	// Token: 0x040062D7 RID: 25303
	public float Size;

	// Token: 0x040062D8 RID: 25304
	public Color Color;

	// Token: 0x040062D9 RID: 25305
	public RectTransform Top;

	// Token: 0x040062DA RID: 25306
	public RectTransform Bottom;

	// Token: 0x040062DB RID: 25307
	public RectTransform Left;

	// Token: 0x040062DC RID: 25308
	public RectTransform Right;

	// Token: 0x040062DD RID: 25309
	public Image TopImage;

	// Token: 0x040062DE RID: 25310
	public Image BottomImage;

	// Token: 0x040062DF RID: 25311
	public Image LeftImage;

	// Token: 0x040062E0 RID: 25312
	public Image RightImage;

	// Token: 0x040062E1 RID: 25313
	private float _lastSize;

	// Token: 0x040062E2 RID: 25314
	private Color _lastColor;
}
