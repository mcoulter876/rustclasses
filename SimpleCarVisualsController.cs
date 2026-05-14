using System;
using UnityEngine;

// Token: 0x020009C9 RID: 2505
[Serializable]
public class SimpleCarVisualsController
{
	// Token: 0x060050E2 RID: 20706 RVA: 0x001D15E0 File Offset: 0x001CF7E0
	public void Updated()
	{
		this.timeSinceUpdated = 0f;
	}

	// Token: 0x04003EBF RID: 16063
	[Header("Simple Visuals Settings")]
	public float wheelLerpSpeed = 5f;

	// Token: 0x04003EC0 RID: 16064
	public float wheelAngleMaximum = 40f;

	// Token: 0x04003EC1 RID: 16065
	public float timeSinceLastUpdateMinimum = 0.5f;

	// Token: 0x04003EC2 RID: 16066
	[Tooltip("Should the wheels be rotated on the Y axis?")]
	public global::SimpleCarVisualsController.RotationAxis rotateAxis = global::SimpleCarVisualsController.RotationAxis.Z;

	// Token: 0x04003EC3 RID: 16067
	public global::SimpleCarVisualsController.RotationAxis steerAxis;

	// Token: 0x04003EC4 RID: 16068
	public TimeSince timeSinceUpdated;

	// Token: 0x020009CA RID: 2506
	public enum RotationAxis
	{
		// Token: 0x04003EC6 RID: 16070
		X,
		// Token: 0x04003EC7 RID: 16071
		Z,
		// Token: 0x04003EC8 RID: 16072
		Y
	}
}
