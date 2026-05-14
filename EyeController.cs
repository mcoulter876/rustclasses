using System;
using UnityEngine;

// Token: 0x02000710 RID: 1808
public class EyeController : MonoBehaviour
{
	// Token: 0x040030AD RID: 12461
	public const float MaxLookDot = 0.8f;

	// Token: 0x040030AE RID: 12462
	public bool debug;

	// Token: 0x040030AF RID: 12463
	public Transform LeftEye;

	// Token: 0x040030B0 RID: 12464
	public Transform RightEye;

	// Token: 0x040030B1 RID: 12465
	public Transform EyeTransform;

	// Token: 0x040030B2 RID: 12466
	public Vector3 Fudge = new Vector3(0f, 90f, 0f);

	// Token: 0x040030B3 RID: 12467
	public Vector3 FlickerRange;

	// Token: 0x040030B4 RID: 12468
	private Transform Focus;

	// Token: 0x040030B5 RID: 12469
	private float FocusUpdateTime;
}
