using System;
using UnityEngine;

// Token: 0x02000966 RID: 2406
[Serializable]
public class CarWheel
{
	// Token: 0x04003C5E RID: 15454
	public WheelCollider wheelCollider;

	// Token: 0x04003C5F RID: 15455
	[Range(0.0001f, 3f)]
	public float tyreFriction = 1f;

	// Token: 0x04003C60 RID: 15456
	public bool steerWheel;

	// Token: 0x04003C61 RID: 15457
	public bool brakeWheel = true;

	// Token: 0x04003C62 RID: 15458
	public bool powerWheel = true;
}
