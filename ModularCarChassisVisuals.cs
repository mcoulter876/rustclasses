using System;
using UnityEngine;

// Token: 0x020009B2 RID: 2482
public class ModularCarChassisVisuals : global::VehicleChassisVisuals<global::ModularCar>, IClientComponent
{
	// Token: 0x04003E62 RID: 15970
	public Transform frontAxle;

	// Token: 0x04003E63 RID: 15971
	public Transform rearAxle;

	// Token: 0x04003E64 RID: 15972
	public global::ModularCarChassisVisuals.Steering steering;

	// Token: 0x04003E65 RID: 15973
	public global::ModularCarChassisVisuals.LookAtTarget transmission;

	// Token: 0x020009B3 RID: 2483
	[Serializable]
	public class Steering
	{
		// Token: 0x04003E66 RID: 15974
		public Transform steerL;

		// Token: 0x04003E67 RID: 15975
		public Transform steerR;

		// Token: 0x04003E68 RID: 15976
		public global::ModularCarChassisVisuals.LookAtTarget steerRodL;

		// Token: 0x04003E69 RID: 15977
		public global::ModularCarChassisVisuals.LookAtTarget steerRodR;

		// Token: 0x04003E6A RID: 15978
		public global::ModularCarChassisVisuals.LookAtTarget steeringArm;
	}

	// Token: 0x020009B4 RID: 2484
	[Serializable]
	public class LookAtTarget
	{
		// Token: 0x04003E6B RID: 15979
		public Transform aim;

		// Token: 0x04003E6C RID: 15980
		public Transform target;

		// Token: 0x04003E6D RID: 15981
		public Vector3 angleAdjust;
	}
}
