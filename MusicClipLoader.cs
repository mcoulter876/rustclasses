using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200057F RID: 1407
public class MusicClipLoader
{
	// Token: 0x06003E77 RID: 15991 RVA: 0x0017B660 File Offset: 0x00179860
	public void Update()
	{
		for (int i = this.clipsToLoad.Count - 1; i >= 0; i--)
		{
			AudioClip audioClip = this.clipsToLoad[i];
			if (audioClip.loadState != AudioDataLoadState.Loaded && audioClip.loadState != AudioDataLoadState.Loading)
			{
				audioClip.LoadAudioData();
				this.clipsToLoad.RemoveAt(i);
				return;
			}
		}
		for (int j = this.clipsToUnload.Count - 1; j >= 0; j--)
		{
			AudioClip audioClip2 = this.clipsToUnload[j];
			if (audioClip2.loadState == AudioDataLoadState.Loaded)
			{
				audioClip2.UnloadAudioData();
				this.clipsToUnload.RemoveAt(j);
				return;
			}
		}
	}

	// Token: 0x06003E78 RID: 15992 RVA: 0x0017B6FC File Offset: 0x001798FC
	public void Refresh()
	{
		for (int i = 0; i < SingletonComponent<global::MusicManager>.Instance.activeMusicClips.Count; i++)
		{
			global::MusicTheme.PositionedClip positionedClip = SingletonComponent<global::MusicManager>.Instance.activeMusicClips[i];
			global::MusicClipLoader.LoadedAudioClip loadedAudioClip = this.FindLoadedClip(positionedClip.musicClip.audioClip);
			if (loadedAudioClip == null)
			{
				loadedAudioClip = Pool.Get<global::MusicClipLoader.LoadedAudioClip>();
				loadedAudioClip.clip = positionedClip.musicClip.audioClip;
				loadedAudioClip.unloadTime = (float)UnityEngine.AudioSettings.dspTime + loadedAudioClip.clip.length + 1f;
				this.loadedClips.Add(loadedAudioClip);
				this.loadedClipDict.Add(loadedAudioClip.clip, loadedAudioClip);
				this.clipsToLoad.Add(loadedAudioClip.clip);
			}
			else
			{
				loadedAudioClip.unloadTime = (float)UnityEngine.AudioSettings.dspTime + loadedAudioClip.clip.length + 1f;
				this.clipsToUnload.Remove(loadedAudioClip.clip);
			}
		}
		for (int j = this.loadedClips.Count - 1; j >= 0; j--)
		{
			global::MusicClipLoader.LoadedAudioClip loadedAudioClip2 = this.loadedClips[j];
			if (UnityEngine.AudioSettings.dspTime > (double)loadedAudioClip2.unloadTime)
			{
				this.clipsToUnload.Add(loadedAudioClip2.clip);
				this.loadedClips.Remove(loadedAudioClip2);
				this.loadedClipDict.Remove(loadedAudioClip2.clip);
				Pool.Free<global::MusicClipLoader.LoadedAudioClip>(ref loadedAudioClip2);
			}
		}
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x0017B854 File Offset: 0x00179A54
	private global::MusicClipLoader.LoadedAudioClip FindLoadedClip(AudioClip clip)
	{
		if (this.loadedClipDict.ContainsKey(clip))
		{
			return this.loadedClipDict[clip];
		}
		return null;
	}

	// Token: 0x040029D9 RID: 10713
	public List<global::MusicClipLoader.LoadedAudioClip> loadedClips = new List<global::MusicClipLoader.LoadedAudioClip>();

	// Token: 0x040029DA RID: 10714
	public Dictionary<AudioClip, global::MusicClipLoader.LoadedAudioClip> loadedClipDict = new Dictionary<AudioClip, global::MusicClipLoader.LoadedAudioClip>();

	// Token: 0x040029DB RID: 10715
	public List<AudioClip> clipsToLoad = new List<AudioClip>();

	// Token: 0x040029DC RID: 10716
	public List<AudioClip> clipsToUnload = new List<AudioClip>();

	// Token: 0x02000580 RID: 1408
	public class LoadedAudioClip : Pool.IPooled
	{
		// Token: 0x06003E7B RID: 15995 RVA: 0x0017B8A8 File Offset: 0x00179AA8
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x0017B8AC File Offset: 0x00179AAC
		void Pool.IPooled.EnterPool()
		{
			this.clip = null;
			this.unloadTime = 0f;
		}

		// Token: 0x040029DD RID: 10717
		public AudioClip clip;

		// Token: 0x040029DE RID: 10718
		public float unloadTime;
	}
}
