using System;
using UnityEngine;

// Token: 0x02000998 RID: 2456
public class RidableHorseAudio : FacepunchBehaviour, IClientComponent
{
	// Token: 0x04003DCA RID: 15818
	[SerializeField]
	private global::RidableHorse horse;

	// Token: 0x04003DCB RID: 15819
	[SerializeField]
	private Animator animator;

	// Token: 0x04003DCC RID: 15820
	[Space]
	[SerializeField]
	public global::SoundPlayer breathingSound;

	// Token: 0x04003DCD RID: 15821
	[SerializeField]
	private global::SoundDefinition saddleMovementSoundDef;

	// Token: 0x04003DCE RID: 15822
	[SerializeField]
	private global::SoundDefinition saddleMovementSoundDefWood;

	// Token: 0x04003DCF RID: 15823
	[SerializeField]
	private global::SoundDefinition saddleMovementSoundDefRoadsign;

	// Token: 0x04003DD0 RID: 15824
	[SerializeField]
	private AnimationCurve saddleMovementGainCurve;

	// Token: 0x04003DD1 RID: 15825
	[SerializeField]
	[Space]
	private global::MaterialEffect footstepEffects;

	// Token: 0x04003DD2 RID: 15826
	[SerializeField]
	private Transform[] feet;

	// Token: 0x04003DD3 RID: 15827
	[SerializeField]
	[Space]
	private global::GameObjectRef swimmingSloshEffect;

	// Token: 0x04003DD4 RID: 15828
	[SerializeField]
	private string BaseFolder;

	// Token: 0x04003DD5 RID: 15829
	[SerializeField]
	[Space]
	private global::SoundDefinition skidLoopSoundDef;

	// Token: 0x04003DD6 RID: 15830
	[SerializeField]
	private AnimationCurve skidLoopGainCurve;
}
