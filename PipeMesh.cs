using System;
using UnityEngine;

// Token: 0x02000477 RID: 1143
public class PipeMesh : MonoBehaviour
{
	// Token: 0x04002508 RID: 9480
	public float PipeRadius = 0.04f;

	// Token: 0x04002509 RID: 9481
	public Material PipeMaterial;

	// Token: 0x0400250A RID: 9482
	public float StraightLength = 0.3f;

	// Token: 0x0400250B RID: 9483
	public int PipeSubdivisions = 8;

	// Token: 0x0400250C RID: 9484
	public int BendTesselation = 6;

	// Token: 0x0400250D RID: 9485
	public float RidgeHeight = 0.05f;

	// Token: 0x0400250E RID: 9486
	public float UvScaleMultiplier = 2f;

	// Token: 0x0400250F RID: 9487
	public float RidgeIncrements = 0.5f;

	// Token: 0x04002510 RID: 9488
	public float RidgeLength = 0.05f;

	// Token: 0x04002511 RID: 9489
	public Vector2 HorizontalUvRange = new Vector2(0f, 0.2f);
}
