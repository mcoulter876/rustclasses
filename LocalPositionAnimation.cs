using System;
using UnityEngine;

// Token: 0x0200065C RID: 1628
public class LocalPositionAnimation : MonoBehaviour, IClientComponent
{
	// Token: 0x04002DAD RID: 11693
	public Vector3 centerPosition;

	// Token: 0x04002DAE RID: 11694
	public bool worldSpace;

	// Token: 0x04002DAF RID: 11695
	public float scaleX = 1f;

	// Token: 0x04002DB0 RID: 11696
	public float timeScaleX = 1f;

	// Token: 0x04002DB1 RID: 11697
	public AnimationCurve movementX = new AnimationCurve();

	// Token: 0x04002DB2 RID: 11698
	public float scaleY = 1f;

	// Token: 0x04002DB3 RID: 11699
	public float timeScaleY = 1f;

	// Token: 0x04002DB4 RID: 11700
	public AnimationCurve movementY = new AnimationCurve();

	// Token: 0x04002DB5 RID: 11701
	public float scaleZ = 1f;

	// Token: 0x04002DB6 RID: 11702
	public float timeScaleZ = 1f;

	// Token: 0x04002DB7 RID: 11703
	public AnimationCurve movementZ = new AnimationCurve();
}
