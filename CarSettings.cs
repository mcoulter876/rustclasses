using System;
using UnityEngine;

// Token: 0x02000965 RID: 2405
[Serializable]
public class CarSettings
{
	// Token: 0x04003C48 RID: 15432
	[Header("Vehicle Setup")]
	[Range(0f, 1f)]
	public float rollingResistance = 0.05f;

	// Token: 0x04003C49 RID: 15433
	[Range(0f, 1f)]
	public float antiRoll;

	// Token: 0x04003C4A RID: 15434
	public bool canSleep = true;

	// Token: 0x04003C4B RID: 15435
	public bool kinematicWhileAsleep;

	// Token: 0x04003C4C RID: 15436
	[Header("Wheels")]
	public bool tankSteering;

	// Token: 0x04003C4D RID: 15437
	[Range(0f, 50f)]
	public float maxSteerAngle = 35f;

	// Token: 0x04003C4E RID: 15438
	public bool steeringAssist = true;

	// Token: 0x04003C4F RID: 15439
	[Range(0f, 1f)]
	public float steeringAssistRatio = 0.5f;

	// Token: 0x04003C50 RID: 15440
	public bool steeringLimit;

	// Token: 0x04003C51 RID: 15441
	[Range(0f, 50f)]
	public float minSteerLimitAngle = 6f;

	// Token: 0x04003C52 RID: 15442
	[Range(10f, 50f)]
	public float minSteerLimitSpeed = 30f;

	// Token: 0x04003C53 RID: 15443
	[Range(0f, 1f)]
	public float rearWheelSteer = 1f;

	// Token: 0x04003C54 RID: 15444
	public float steerMinLerpSpeed = 75f;

	// Token: 0x04003C55 RID: 15445
	public float steerMaxLerpSpeed = 150f;

	// Token: 0x04003C56 RID: 15446
	public float steerReturnLerpSpeed = 200f;

	// Token: 0x04003C57 RID: 15447
	public bool retainLerpSpeed;

	// Token: 0x04003C58 RID: 15448
	[Header("Motor")]
	public float maxDriveSlip = 4f;

	// Token: 0x04003C59 RID: 15449
	public float driveForceToMaxSlip = 1000f;

	// Token: 0x04003C5A RID: 15450
	public float reversePercentSpeed = 0.3f;

	// Token: 0x04003C5B RID: 15451
	[Header("Brakes")]
	public float brakeForceMultiplier = 1000f;

	// Token: 0x04003C5C RID: 15452
	public bool disableHandbrakes;

	// Token: 0x04003C5D RID: 15453
	[Header("Front/Rear Vehicle Balance")]
	[Range(0f, 1f)]
	public float handlingBias = 0.5f;
}
