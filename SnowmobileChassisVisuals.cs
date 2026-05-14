using System;
using UnityEngine;

// Token: 0x020009CD RID: 2509
public class SnowmobileChassisVisuals : global::VehicleChassisVisuals<global::Snowmobile>, IClientComponent
{
	// Token: 0x04003ED7 RID: 16087
	[SerializeField]
	private Animator animator;

	// Token: 0x04003ED8 RID: 16088
	[SerializeField]
	private global::SnowmobileAudio audioScript;

	// Token: 0x04003ED9 RID: 16089
	[SerializeField]
	private global::SnowmobileChassisVisuals.TreadRenderer[] treadRenderers;

	// Token: 0x04003EDA RID: 16090
	[SerializeField]
	private float treadSpeedMultiplier = 0.01f;

	// Token: 0x04003EDB RID: 16091
	[SerializeField]
	private bool flipRightSkiExtension;

	// Token: 0x04003EDC RID: 16092
	[SerializeField]
	private Transform leftSki;

	// Token: 0x04003EDD RID: 16093
	[SerializeField]
	private Transform leftSkiPistonIn;

	// Token: 0x04003EDE RID: 16094
	[SerializeField]
	private Transform leftSkiPistonOut;

	// Token: 0x04003EDF RID: 16095
	[SerializeField]
	private Transform rightSki;

	// Token: 0x04003EE0 RID: 16096
	[SerializeField]
	private Transform rightSkiPistonIn;

	// Token: 0x04003EE1 RID: 16097
	[SerializeField]
	private Transform rightSkiPistonOut;

	// Token: 0x04003EE2 RID: 16098
	[SerializeField]
	private float skiVisualAdjust;

	// Token: 0x04003EE3 RID: 16099
	[SerializeField]
	private float treadVisualAdjust;

	// Token: 0x04003EE4 RID: 16100
	[SerializeField]
	private float skiVisualMaxExtension;

	// Token: 0x04003EE5 RID: 16101
	[SerializeField]
	private float treadVisualMaxExtension;

	// Token: 0x04003EE6 RID: 16102
	[SerializeField]
	private float wheelSizeVisualMultiplier = 1f;

	// Token: 0x020009CE RID: 2510
	[Serializable]
	private class TreadRenderer
	{
		// Token: 0x04003EE7 RID: 16103
		public Renderer renderer;

		// Token: 0x04003EE8 RID: 16104
		public int materialIndex;
	}
}
