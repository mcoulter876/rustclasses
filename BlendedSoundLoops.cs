using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200056D RID: 1389
public class BlendedSoundLoops : MonoBehaviour, IClientComponent
{
	// Token: 0x04002953 RID: 10579
	[Range(0f, 1f)]
	public float blend;

	// Token: 0x04002954 RID: 10580
	public float blendSmoothing = 1f;

	// Token: 0x04002955 RID: 10581
	public float loopFadeOutTime = 0.5f;

	// Token: 0x04002956 RID: 10582
	public float loopFadeInTime = 0.5f;

	// Token: 0x04002957 RID: 10583
	public float gainModSmoothing = 1f;

	// Token: 0x04002958 RID: 10584
	public float pitchModSmoothing = 1f;

	// Token: 0x04002959 RID: 10585
	public bool shouldPlay = true;

	// Token: 0x0400295A RID: 10586
	public float gain = 1f;

	// Token: 0x0400295B RID: 10587
	public List<global::BlendedSoundLoops.Loop> loops = new List<global::BlendedSoundLoops.Loop>();

	// Token: 0x0400295C RID: 10588
	public float maxDistance;

	// Token: 0x0200056E RID: 1390
	[Serializable]
	public class Loop
	{
		// Token: 0x0400295D RID: 10589
		public global::SoundDefinition soundDef;

		// Token: 0x0400295E RID: 10590
		public AnimationCurve gainCurve;

		// Token: 0x0400295F RID: 10591
		public AnimationCurve pitchCurve;

		// Token: 0x04002960 RID: 10592
		[HideInInspector]
		public global::Sound sound;

		// Token: 0x04002961 RID: 10593
		[HideInInspector]
		public global::SoundModulation.Modulator gainMod;

		// Token: 0x04002962 RID: 10594
		[HideInInspector]
		public global::SoundModulation.Modulator pitchMod;
	}
}
