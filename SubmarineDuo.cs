using System;
using Sonar;
using UnityEngine;

// Token: 0x020009D2 RID: 2514
public class SubmarineDuo : global::BaseSubmarine
{
	// Token: 0x04003F0E RID: 16142
	[Header("Duo Sub Seating & Controls")]
	[SerializeField]
	private Transform steeringWheel;

	// Token: 0x04003F0F RID: 16143
	[SerializeField]
	private Transform steeringWheelLeftGrip;

	// Token: 0x04003F10 RID: 16144
	[SerializeField]
	private Transform steeringWheelRightGrip;

	// Token: 0x04003F11 RID: 16145
	[SerializeField]
	private Transform leftPedal;

	// Token: 0x04003F12 RID: 16146
	[SerializeField]
	private Transform rightPedal;

	// Token: 0x04003F13 RID: 16147
	[SerializeField]
	private Transform driverLeftFoot;

	// Token: 0x04003F14 RID: 16148
	[SerializeField]
	private Transform driverRightFoot;

	// Token: 0x04003F15 RID: 16149
	[SerializeField]
	private Transform mphNeedle;

	// Token: 0x04003F16 RID: 16150
	[SerializeField]
	private Transform fuelNeedle;

	// Token: 0x04003F17 RID: 16151
	[SerializeField]
	private Transform waterDepthNeedle;

	// Token: 0x04003F18 RID: 16152
	[SerializeField]
	private Transform ammoFlag;

	// Token: 0x04003F19 RID: 16153
	[SerializeField]
	private Sonar.SonarSystem sonar;

	// Token: 0x04003F1A RID: 16154
	[SerializeField]
	private Transform torpedoTubeHatch;
}
