using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000590 RID: 1424
[CreateAssetMenu(menuName = "Rust/Sound Class")]
public class SoundClass : ScriptableObject
{
	// Token: 0x04002A61 RID: 10849
	[Header("Mixer Settings")]
	public AudioMixerGroup output;

	// Token: 0x04002A62 RID: 10850
	public AudioMixerGroup firstPersonOutput;

	// Token: 0x04002A63 RID: 10851
	[Header("Occlusion Settings")]
	public bool enableOcclusion;

	// Token: 0x04002A64 RID: 10852
	public bool playIfOccluded = true;

	// Token: 0x04002A65 RID: 10853
	public float occlusionGain = 1f;

	// Token: 0x04002A66 RID: 10854
	[Tooltip("Use this mixer group when the sound is occluded to save DSP CPU usage. Only works for non-looping sounds.")]
	public AudioMixerGroup occludedOutput;

	// Token: 0x04002A67 RID: 10855
	[Header("Voice Limiting")]
	public int globalVoiceMaxCount = 100;

	// Token: 0x04002A68 RID: 10856
	public int priority = 128;

	// Token: 0x04002A69 RID: 10857
	public List<global::SoundDefinition> definitions = new List<global::SoundDefinition>();
}
