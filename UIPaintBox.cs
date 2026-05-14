using System;
using Painting;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020010DE RID: 4318
public class UIPaintBox : MonoBehaviour
{
	// Token: 0x06006B88 RID: 27528 RVA: 0x0026CC10 File Offset: 0x0026AE10
	public void UpdateBrushSize(int size)
	{
		this.brush.brushSize = Vector2.one * (float)size;
		this.brush.spacing = Mathf.Clamp((float)size * 0.1f, 1f, 3f);
		this.OnChanged();
	}

	// Token: 0x06006B89 RID: 27529 RVA: 0x0026CC5C File Offset: 0x0026AE5C
	public void UpdateBrushTexture(Texture2D tex)
	{
		this.brush.texture = tex;
		this.OnChanged();
	}

	// Token: 0x06006B8A RID: 27530 RVA: 0x0026CC70 File Offset: 0x0026AE70
	public void UpdateBrushColor(Color col)
	{
		this.brush.color.r = col.r;
		this.brush.color.g = col.g;
		this.brush.color.b = col.b;
		this.OnChanged();
	}

	// Token: 0x06006B8B RID: 27531 RVA: 0x0026CCC8 File Offset: 0x0026AEC8
	public void UpdateBrushAlpha(float a)
	{
		this.brush.color.a = a;
		this.OnChanged();
	}

	// Token: 0x06006B8C RID: 27532 RVA: 0x0026CCE4 File Offset: 0x0026AEE4
	public void UpdateBrushEraser(bool b)
	{
		this.brush.erase = b;
	}

	// Token: 0x06006B8D RID: 27533 RVA: 0x0026CCF4 File Offset: 0x0026AEF4
	private void OnChanged()
	{
		this.onBrushChanged.Invoke(this.brush);
	}

	// Token: 0x0400602A RID: 24618
	public global::UIPaintBox.OnBrushChanged onBrushChanged = new global::UIPaintBox.OnBrushChanged();

	// Token: 0x0400602B RID: 24619
	public Painting.Brush brush;

	// Token: 0x020010DF RID: 4319
	[Serializable]
	public class OnBrushChanged : UnityEvent<Painting.Brush>
	{
	}
}
