using System;
using UnityEngine;

// Token: 0x02000069 RID: 105
public class CargoShipSounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04000238 RID: 568
	public global::CargoShip cargoShip;

	// Token: 0x04000239 RID: 569
	public global::SoundDefinition waveSoundDef;

	// Token: 0x0400023A RID: 570
	public AnimationCurve waveSoundYGainCurve;

	// Token: 0x0400023B RID: 571
	public AnimationCurve waveSoundEdgeDistanceGainCurve;

	// Token: 0x0400023C RID: 572
	private global::Sound waveSoundL;

	// Token: 0x0400023D RID: 573
	private global::Sound waveSoundR;

	// Token: 0x0400023E RID: 574
	private global::SoundModulation.Modulator waveSoundLGainMod;

	// Token: 0x0400023F RID: 575
	private global::SoundModulation.Modulator waveSoundRGainMod;

	// Token: 0x04000240 RID: 576
	public global::SoundDefinition sternWakeSoundDef;

	// Token: 0x04000241 RID: 577
	private global::Sound sternWakeSound;

	// Token: 0x04000242 RID: 578
	private global::SoundModulation.Modulator sternWakeSoundGainMod;

	// Token: 0x04000243 RID: 579
	public global::SoundDefinition idleWaveSoundDef;

	// Token: 0x04000244 RID: 580
	public global::SoundDefinition engineHumSoundDef;

	// Token: 0x04000245 RID: 581
	private global::Sound engineHumSound;

	// Token: 0x04000246 RID: 582
	private global::SoundModulation.Modulator enginePitchMod;

	// Token: 0x04000247 RID: 583
	public GameObject engineHumTarget;

	// Token: 0x04000248 RID: 584
	public float enginePitchChangeSpeed = 0.03f;

	// Token: 0x04000249 RID: 585
	public global::SoundDefinition hugeRumbleSoundDef;

	// Token: 0x0400024A RID: 586
	public AnimationCurve hugeRumbleYDiffCurve;

	// Token: 0x0400024B RID: 587
	public AnimationCurve hugeRumbleRelativeSpeedCurve;

	// Token: 0x0400024C RID: 588
	private global::Sound hugeRumbleSound;

	// Token: 0x0400024D RID: 589
	private global::SoundModulation.Modulator hugeRumbleGainMod;

	// Token: 0x0400024E RID: 590
	private Vector3 lastCameraPos;

	// Token: 0x0400024F RID: 591
	private Vector3 lastRumblePos;

	// Token: 0x04000250 RID: 592
	private Vector3 lastRumbleLocalPos;

	// Token: 0x04000251 RID: 593
	public Collider soundFollowCollider;

	// Token: 0x04000252 RID: 594
	public Collider soundFollowColliderL;

	// Token: 0x04000253 RID: 595
	public Collider soundFollowColliderR;

	// Token: 0x04000254 RID: 596
	public Collider sternSoundFollowCollider;

	// Token: 0x04000255 RID: 597
	public global::SoundDefinition metalGroanSoundDef;

	// Token: 0x04000256 RID: 598
	public float metalGroanMinInterval = 1f;

	// Token: 0x04000257 RID: 599
	public float metalGroanMaxInterval = 30f;
}
