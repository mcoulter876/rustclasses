using System;
using UnityEngine;

// Token: 0x02000662 RID: 1634
public class MeshPaintable : global::BaseMeshPaintable
{
	// Token: 0x04002DC3 RID: 11715
	public string replacementTextureName = "_MainTex";

	// Token: 0x04002DC4 RID: 11716
	public int textureWidth = 256;

	// Token: 0x04002DC5 RID: 11717
	public int textureHeight = 256;

	// Token: 0x04002DC6 RID: 11718
	public Color clearColor = Color.clear;

	// Token: 0x04002DC7 RID: 11719
	public Texture2D targetTexture;

	// Token: 0x04002DC8 RID: 11720
	public bool hasChanges;
}
