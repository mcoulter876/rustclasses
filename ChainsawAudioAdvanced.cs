using System;
using UnityEngine;

// Token: 0x02000495 RID: 1173
public class ChainsawAudioAdvanced : FacepunchBehaviour, IClientComponent
{
	// Token: 0x0400257C RID: 9596
	public global::ChainsawAudioAdvanced.SoundLayer engineIdleLayer;

	// Token: 0x0400257D RID: 9597
	public global::ChainsawAudioAdvanced.SoundLayer engineLayer;

	// Token: 0x0400257E RID: 9598
	public global::ChainsawAudioAdvanced.SoundLayer mechanicsLayer;

	// Token: 0x0400257F RID: 9599
	public global::SoundDefinition engineStartDef;

	// Token: 0x04002580 RID: 9600
	public global::SoundDefinition engineStopDef;

	// Token: 0x04002581 RID: 9601
	public bool engineOn;

	// Token: 0x04002582 RID: 9602
	public bool active;

	// Token: 0x04002583 RID: 9603
	public bool hit;

	// Token: 0x04002584 RID: 9604
	public float engineChangeRateUp = 2f;

	// Token: 0x04002585 RID: 9605
	public float engineChangeRateDown = 1f;

	// Token: 0x04002586 RID: 9606
	public float mechanicsChangeRateUp = 2f;

	// Token: 0x04002587 RID: 9607
	public float mechanicsChangeRateDown = 0.25f;

	// Token: 0x04002588 RID: 9608
	public float runSpeedMaxActive = 1f;

	// Token: 0x04002589 RID: 9609
	public float runSpeedMaxHit = 0.8f;

	// Token: 0x0400258A RID: 9610
	public float runSpeed;

	// Token: 0x0400258B RID: 9611
	public float engine;

	// Token: 0x0400258C RID: 9612
	public float mechanics;

	// Token: 0x0400258D RID: 9613
	public float hitNoiseFrequency = 1f;

	// Token: 0x0400258E RID: 9614
	public float hitNoiseDepth = 0.3f;

	// Token: 0x0400258F RID: 9615
	public float activeNoiseFrequency = 1f;

	// Token: 0x04002590 RID: 9616
	public float activeNoiseDepth = 0.1f;

	// Token: 0x02000496 RID: 1174
	[Serializable]
	public class SoundLayer
	{
		// Token: 0x04002591 RID: 9617
		public global::SoundDefinition loopDef;

		// Token: 0x04002592 RID: 9618
		public AnimationCurve gainCurve;

		// Token: 0x04002593 RID: 9619
		public AnimationCurve pitchCurve;

		// Token: 0x04002594 RID: 9620
		public global::Sound loop;

		// Token: 0x04002595 RID: 9621
		public global::SoundModulation.Modulator gainMod;

		// Token: 0x04002596 RID: 9622
		public global::SoundModulation.Modulator pitchMod;
	}
}
