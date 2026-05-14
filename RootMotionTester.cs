using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001903 RID: 6403
	public class RootMotionTester : MonoBehaviour
	{
		// Token: 0x04008CCC RID: 36044
		public global::RootMotionData anim;

		// Token: 0x04008CCD RID: 36045
		public Transform target;

		// Token: 0x04008CCE RID: 36046
		public float timeStep = 0.1f;

		// Token: 0x04008CCF RID: 36047
		public float trackingSpeed = 90f;

		// Token: 0x04008CD0 RID: 36048
		public float trackingDuration = 1f;

		// Token: 0x04008CD1 RID: 36049
		public float rotArrowLength = 0.2f;

		// Token: 0x04008CD2 RID: 36050
		public float targetVelocityYaw = 45f;

		// Token: 0x04008CD3 RID: 36051
		public float targetVelocityMagnitude = 5f;

		// Token: 0x04008CD4 RID: 36052
		public int trackingStepIndex;

		// Token: 0x04008CD5 RID: 36053
		public float parentFrontOffset;
	}
}
