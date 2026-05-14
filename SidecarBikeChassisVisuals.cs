using System;
using UnityEngine;

// Token: 0x02000951 RID: 2385
public class SidecarBikeChassisVisuals : global::BikeChassisVisuals
{
	// Token: 0x04003B9D RID: 15261
	[SerializeField]
	private global::SidecarBikeChassisVisuals.SidecarSuspensionSettings sidecarSuspension;

	// Token: 0x02000952 RID: 2386
	[Serializable]
	private class SidecarSuspensionSettings
	{
		// Token: 0x04003B9E RID: 15262
		public Transform sidecarVisualHinge;

		// Token: 0x04003B9F RID: 15263
		public Transform sidecarTop;

		// Token: 0x04003BA0 RID: 15264
		public Transform sidecarBottom;

		// Token: 0x04003BA1 RID: 15265
		public Transform sidecarSwingArm;

		// Token: 0x04003BA2 RID: 15266
		public float scSwingArmMinAngle = -10f;

		// Token: 0x04003BA3 RID: 15267
		public float scSwingArmMaxAngle = 10f;
	}
}
