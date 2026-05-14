using System;
using UnityEngine;

// Token: 0x02000948 RID: 2376
public class BikeChassisVisuals : global::VehicleChassisVisuals<global::Bike>, IClientComponent
{
	// Token: 0x04003B6A RID: 15210
	[SerializeField]
	private global::BikeChassisVisuals.SuspensionSettings suspension;

	// Token: 0x04003B6B RID: 15211
	[SerializeField]
	private global::BikeChassisVisuals.PedalBikeSettings pedals;

	// Token: 0x04003B6C RID: 15212
	[SerializeField]
	private global::BikeChassisVisuals.KickstandSettiongs kickstand;

	// Token: 0x04003B6D RID: 15213
	[SerializeField]
	private global::BikeVehicleAudio audioScript;

	// Token: 0x04003B6E RID: 15214
	[SerializeField]
	private global::BikeChassisVisuals.ChainRenderer[] chainRenderers;

	// Token: 0x04003B6F RID: 15215
	[SerializeField]
	private float chainSpeedMultiplier = 1f;

	// Token: 0x04003B70 RID: 15216
	[SerializeField]
	private Animator animator;

	// Token: 0x04003B71 RID: 15217
	[SerializeField]
	private float minGroundFXSpeed = 3f;

	// Token: 0x02000949 RID: 2377
	[Serializable]
	private class SuspensionSettings
	{
		// Token: 0x04003B72 RID: 15218
		public bool enabled;

		// Token: 0x04003B73 RID: 15219
		public Transform front;

		// Token: 0x04003B74 RID: 15220
		public float frontMinZ = 0.3f;

		// Token: 0x04003B75 RID: 15221
		public float frontMaxZ = 0.55f;

		// Token: 0x04003B76 RID: 15222
		public Transform rearTop;

		// Token: 0x04003B77 RID: 15223
		public Transform rearBottom;

		// Token: 0x04003B78 RID: 15224
		public Transform rearSwingArm;

		// Token: 0x04003B79 RID: 15225
		public float swingArmMinAngle = 5f;

		// Token: 0x04003B7A RID: 15226
		public float swingArmMaxAngle = 25f;
	}

	// Token: 0x0200094A RID: 2378
	[Serializable]
	private class PedalBikeSettings
	{
		// Token: 0x04003B7B RID: 15227
		public bool enabled;

		// Token: 0x04003B7C RID: 15228
		public Transform axle;

		// Token: 0x04003B7D RID: 15229
		public float ratio = 0.5f;

		// Token: 0x04003B7E RID: 15230
		public Transform left;

		// Token: 0x04003B7F RID: 15231
		public Transform right;

		// Token: 0x04003B80 RID: 15232
		public Transform[] clockwiseCogs;

		// Token: 0x04003B81 RID: 15233
		public Transform[] anticlockwiseCogs;

		// Token: 0x04003B82 RID: 15234
		public float cogRatio = 1f;
	}

	// Token: 0x0200094B RID: 2379
	[Serializable]
	private class KickstandSettiongs
	{
		// Token: 0x04003B83 RID: 15235
		public bool enabled;

		// Token: 0x04003B84 RID: 15236
		public Transform pivot;

		// Token: 0x04003B85 RID: 15237
		public Transform spring;

		// Token: 0x04003B86 RID: 15238
		public Transform springTarget;

		// Token: 0x04003B87 RID: 15239
		public float kickstandZ;

		// Token: 0x04003B88 RID: 15240
		public float upX = 180f;

		// Token: 0x04003B89 RID: 15241
		public float downX = 80f;
	}

	// Token: 0x0200094C RID: 2380
	[Serializable]
	private class ChainRenderer
	{
		// Token: 0x04003B8A RID: 15242
		public Renderer renderer;

		// Token: 0x04003B8B RID: 15243
		public int materialIndex;
	}
}
