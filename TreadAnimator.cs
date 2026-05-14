using System;
using UnityEngine;

// Token: 0x0200045A RID: 1114
public class TreadAnimator : MonoBehaviour, IClientComponent
{
	// Token: 0x04002466 RID: 9318
	public Animator mainBodyAnimator;

	// Token: 0x04002467 RID: 9319
	public Transform[] wheelBones;

	// Token: 0x04002468 RID: 9320
	public Vector3[] vecShocksOffsetPosition;

	// Token: 0x04002469 RID: 9321
	public Vector3[] wheelBoneOrigin;

	// Token: 0x0400246A RID: 9322
	public float wheelBoneDistMax = 0.26f;

	// Token: 0x0400246B RID: 9323
	public global::TreadAnimator.TreadRenderer[] treadRenderers;

	// Token: 0x0400246C RID: 9324
	public global::TreadEffects treadEffects;

	// Token: 0x0400246D RID: 9325
	public float traceThickness = 0.25f;

	// Token: 0x0400246E RID: 9326
	public float heightFudge = 0.13f;

	// Token: 0x0400246F RID: 9327
	public bool useWheelYOrigin;

	// Token: 0x04002470 RID: 9328
	public Vector2 treadTextureDirection = new Vector2(1f, 0f);

	// Token: 0x04002471 RID: 9329
	public bool isMetallic;

	// Token: 0x04002472 RID: 9330
	public float angularTreadConstant = 0.05f;

	// Token: 0x04002473 RID: 9331
	public float treadConstant = 0.14f;

	// Token: 0x04002474 RID: 9332
	public float wheelSpinConstant = 80f;

	// Token: 0x04002475 RID: 9333
	public float traceLineMin = 0.55f;

	// Token: 0x04002476 RID: 9334
	public float traceLineMax = 0.79f;

	// Token: 0x04002477 RID: 9335
	public float maxShockDist = 0.26f;

	// Token: 0x0200045B RID: 1115
	[Serializable]
	public struct TreadRenderer
	{
		// Token: 0x04002478 RID: 9336
		public Renderer Renderer;

		// Token: 0x04002479 RID: 9337
		public int leftMaterialIndex;

		// Token: 0x0400247A RID: 9338
		public int rightMaterialIndex;
	}
}
