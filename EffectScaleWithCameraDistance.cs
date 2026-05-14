using System;
using UnityEngine;

// Token: 0x0200070B RID: 1803
public class EffectScaleWithCameraDistance : MonoBehaviour, global::IEffect
{
	// Token: 0x0400308B RID: 12427
	public float minScale = 1f;

	// Token: 0x0400308C RID: 12428
	public float maxScale = 2.5f;

	// Token: 0x0400308D RID: 12429
	public float scaleStartDistance = 50f;

	// Token: 0x0400308E RID: 12430
	public float scaleEndDistance = 150f;
}
