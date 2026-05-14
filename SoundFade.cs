using System;
using UnityEngine;

// Token: 0x02000594 RID: 1428
public class SoundFade : MonoBehaviour, IClientComponent
{
	// Token: 0x04002A8B RID: 10891
	public global::SoundFadeHQAudioFilter hqFadeFilter;

	// Token: 0x04002A8C RID: 10892
	public float currentGain = 1f;

	// Token: 0x04002A8D RID: 10893
	public float startingGain;

	// Token: 0x04002A8E RID: 10894
	public float finalGain = 1f;

	// Token: 0x04002A8F RID: 10895
	public int sampleRate = 44100;

	// Token: 0x04002A90 RID: 10896
	public bool highQualityFadeCompleted;

	// Token: 0x04002A91 RID: 10897
	public float length;

	// Token: 0x04002A92 RID: 10898
	public global::SoundFade.Direction currentDirection;

	// Token: 0x02000595 RID: 1429
	public enum Direction
	{
		// Token: 0x04002A94 RID: 10900
		In,
		// Token: 0x04002A95 RID: 10901
		Out
	}
}
