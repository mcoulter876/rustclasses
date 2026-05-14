using System;
using UnityEngine;

// Token: 0x0200070F RID: 1807
public class EyeBlink : MonoBehaviour
{
	// Token: 0x040030A1 RID: 12449
	public Transform LeftEye;

	// Token: 0x040030A2 RID: 12450
	public Transform LeftEyelid;

	// Token: 0x040030A3 RID: 12451
	public Vector3 LeftEyeOffset = new Vector3(0.01f, -0.002f, 0f);

	// Token: 0x040030A4 RID: 12452
	public Transform RightEye;

	// Token: 0x040030A5 RID: 12453
	public Transform RightEyelid;

	// Token: 0x040030A6 RID: 12454
	public Vector3 RightEyeOffset = new Vector3(0.01f, -0.002f, 0f);

	// Token: 0x040030A7 RID: 12455
	public Vector3 ClosedEyelidPosition;

	// Token: 0x040030A8 RID: 12456
	public Vector3 ClosedEyelidRotation;

	// Token: 0x040030A9 RID: 12457
	public Vector2 TimeWithoutBlinking = new Vector2(1f, 10f);

	// Token: 0x040030AA RID: 12458
	public float BlinkSpeed = 0.2f;

	// Token: 0x040030AB RID: 12459
	public Vector3 LeftEyeInitial;

	// Token: 0x040030AC RID: 12460
	public Vector3 RightEyeInitial;
}
