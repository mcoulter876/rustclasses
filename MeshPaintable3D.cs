using System;
using UnityEngine;

// Token: 0x02000663 RID: 1635
public class MeshPaintable3D : global::BaseMeshPaintable
{
	// Token: 0x04002DC9 RID: 11721
	[ClientVar]
	public static float brushScale = 2f;

	// Token: 0x04002DCA RID: 11722
	[ClientVar]
	public static float uvBufferScale = 2f;

	// Token: 0x04002DCB RID: 11723
	public string replacementTextureName = "_MainTex";

	// Token: 0x04002DCC RID: 11724
	public int textureWidth = 256;

	// Token: 0x04002DCD RID: 11725
	public int textureHeight = 256;

	// Token: 0x04002DCE RID: 11726
	public Camera cameraPreview;

	// Token: 0x04002DCF RID: 11727
	public Camera camera3D;
}
