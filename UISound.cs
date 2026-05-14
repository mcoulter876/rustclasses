using System;
using ConVar;
using UnityEngine;

// Token: 0x020011CC RID: 4556
public static class UISound
{
	// Token: 0x06006D2C RID: 27948 RVA: 0x00271300 File Offset: 0x0026F500
	private static AudioSource GetAudioSource()
	{
		if (global::UISound.source != null)
		{
			return global::UISound.source;
		}
		global::UISound.source = new GameObject("UISound").AddComponent<AudioSource>();
		global::UISound.source.spatialBlend = 0f;
		global::UISound.source.volume = 1f;
		return global::UISound.source;
	}

	// Token: 0x06006D2D RID: 27949 RVA: 0x00271358 File Offset: 0x0026F558
	public static void Play(AudioClip clip, float volume = 1f)
	{
		if (clip == null)
		{
			return;
		}
		global::UISound.GetAudioSource().volume = volume * ConVar.Audio.master * 0.4f;
		global::UISound.GetAudioSource().PlayOneShot(clip);
	}

	// Token: 0x040065C1 RID: 26049
	private static AudioSource source;
}
