using System;
using UnityEngine;

// Token: 0x02000802 RID: 2050
public class EntityItem_RotateWhenOn : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x0400347E RID: 13438
	public global::EntityItem_RotateWhenOn.State on;

	// Token: 0x0400347F RID: 13439
	public global::EntityItem_RotateWhenOn.State off;

	// Token: 0x04003480 RID: 13440
	internal bool currentlyOn;

	// Token: 0x04003481 RID: 13441
	internal bool stateInitialized;

	// Token: 0x04003482 RID: 13442
	public global::BaseEntity.Flags targetFlag = global::BaseEntity.Flags.On;

	// Token: 0x02000803 RID: 2051
	[Serializable]
	public class State
	{
		// Token: 0x04003483 RID: 13443
		public Vector3 rotation;

		// Token: 0x04003484 RID: 13444
		public float initialDelay;

		// Token: 0x04003485 RID: 13445
		public float timeToTake = 2f;

		// Token: 0x04003486 RID: 13446
		public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04003487 RID: 13447
		public string effectOnStart = "";

		// Token: 0x04003488 RID: 13448
		public string effectOnFinish = "";

		// Token: 0x04003489 RID: 13449
		public global::SoundDefinition movementLoop;

		// Token: 0x0400348A RID: 13450
		public float movementLoopFadeOutTime = 0.1f;

		// Token: 0x0400348B RID: 13451
		public global::SoundDefinition startSound;

		// Token: 0x0400348C RID: 13452
		public global::SoundDefinition stopSound;
	}
}
