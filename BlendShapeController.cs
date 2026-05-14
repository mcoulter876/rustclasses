using System;
using UnityEngine;

// Token: 0x0200060B RID: 1547
public class BlendShapeController : MonoBehaviour
{
	// Token: 0x04002C9C RID: 11420
	public SkinnedMeshRenderer TargetRenderer;

	// Token: 0x04002C9D RID: 11421
	public global::BlendShapeController.BlendState[] States;

	// Token: 0x04002C9E RID: 11422
	public float LerpSpeed = 0.25f;

	// Token: 0x04002C9F RID: 11423
	public global::BlendShapeController.BlendMode CurrentMode;

	// Token: 0x0200060C RID: 1548
	public enum BlendMode
	{
		// Token: 0x04002CA1 RID: 11425
		Idle,
		// Token: 0x04002CA2 RID: 11426
		Happy,
		// Token: 0x04002CA3 RID: 11427
		Angry
	}

	// Token: 0x0200060D RID: 1549
	[Serializable]
	public struct BlendState
	{
		// Token: 0x04002CA4 RID: 11428
		[Range(0f, 100f)]
		public float[] States;

		// Token: 0x04002CA5 RID: 11429
		public global::BlendShapeController.BlendMode Mode;
	}
}
