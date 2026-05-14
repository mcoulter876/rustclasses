using System;
using ConVar;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000618 RID: 1560
public class AudioSettings : MonoBehaviour
{
	// Token: 0x06004041 RID: 16449 RVA: 0x001851A4 File Offset: 0x001833A4
	private void Update()
	{
		if (this.mixer == null)
		{
			return;
		}
		this.mixer.SetFloat("MasterVol", this.LinearToDecibel(ConVar.Audio.master * global::AudioSettings.duckingFactor));
		float a;
		this.mixer.GetFloat("MusicVol", out a);
		if (!global::LevelManager.isLoaded || !global::MainCamera.isValid)
		{
			this.mixer.SetFloat("MusicVol", Mathf.Lerp(a, this.LinearToDecibel(ConVar.Audio.musicvolumemenu), UnityEngine.Time.deltaTime));
		}
		else
		{
			this.mixer.SetFloat("MusicVol", Mathf.Lerp(a, this.LinearToDecibel(ConVar.Audio.musicvolume), UnityEngine.Time.deltaTime));
		}
		float num = 1f - ((SingletonComponent<global::MixerSnapshotManager>.Instance == null) ? 0f : SingletonComponent<global::MixerSnapshotManager>.Instance.deafness);
		this.mixer.SetFloat("WorldVol", this.LinearToDecibel(ConVar.Audio.game * num));
		this.mixer.SetFloat("UIVol", this.LinearToDecibel(ConVar.Audio.ui * num));
		this.mixer.SetFloat("WorldVolFlashbang", this.LinearToDecibel(ConVar.Audio.game));
		this.mixer.SetFloat("VoiceVol", this.LinearToDecibel(ConVar.Audio.voices * num));
		this.mixer.SetFloat("InstrumentVol", this.LinearToDecibel(ConVar.Audio.instruments * num));
		float num2 = this.LinearToDecibel(ConVar.Audio.voiceProps * num) - 28.7f;
		this.mixer.SetFloat("VoicePropsVol", num2 * num);
		this.mixer.SetFloat("SeasonalEventsVol", this.LinearToDecibel(ConVar.Audio.eventAudio * num));
	}

	// Token: 0x06004042 RID: 16450 RVA: 0x00185354 File Offset: 0x00183554
	private float LinearToDecibel(float linear)
	{
		float result;
		if (linear > 0f)
		{
			result = 20f * Mathf.Log10(linear);
		}
		else
		{
			result = -144f;
		}
		return result;
	}

	// Token: 0x04002CCE RID: 11470
	public static float duckingFactor = 1f;

	// Token: 0x04002CCF RID: 11471
	public AudioMixer mixer;
}
