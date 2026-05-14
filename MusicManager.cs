using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000581 RID: 1409
public class MusicManager : SingletonComponent<global::MusicManager>, IClientComponent
{
	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06003E7E RID: 15998 RVA: 0x0017B8C8 File Offset: 0x00179AC8
	public double currentThemeTime
	{
		get
		{
			return UnityEngine.AudioSettings.dspTime - this.themeStartTime;
		}
	}

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06003E7F RID: 15999 RVA: 0x0017B8D8 File Offset: 0x00179AD8
	public int themeBar
	{
		get
		{
			return this.currentBar + this.barOffset;
		}
	}

	// Token: 0x06003E80 RID: 16000 RVA: 0x0017B8E8 File Offset: 0x00179AE8
	public static void RaiseIntensityTo(float amount, int holdLengthBars = 0)
	{
	}

	// Token: 0x06003E81 RID: 16001 RVA: 0x0017B8EC File Offset: 0x00179AEC
	public void StopMusic()
	{
	}

	// Token: 0x040029DF RID: 10719
	public AudioMixerGroup mixerGroup;

	// Token: 0x040029E0 RID: 10720
	public List<global::MusicTheme> themes;

	// Token: 0x040029E1 RID: 10721
	public global::MusicTheme currentTheme;

	// Token: 0x040029E2 RID: 10722
	public List<AudioSource> sources = new List<AudioSource>();

	// Token: 0x040029E3 RID: 10723
	public double nextMusic;

	// Token: 0x040029E4 RID: 10724
	public double nextMusicFromIntensityRaise;

	// Token: 0x040029E5 RID: 10725
	[Range(0f, 1f)]
	public float intensity;

	// Token: 0x040029E6 RID: 10726
	public Dictionary<global::MusicTheme.PositionedClip, global::MusicManager.ClipPlaybackData> clipPlaybackData = new Dictionary<global::MusicTheme.PositionedClip, global::MusicManager.ClipPlaybackData>();

	// Token: 0x040029E7 RID: 10727
	public int holdIntensityUntilBar;

	// Token: 0x040029E8 RID: 10728
	public bool musicPlaying;

	// Token: 0x040029E9 RID: 10729
	public bool loadingFirstClips;

	// Token: 0x040029EA RID: 10730
	public global::MusicTheme nextTheme;

	// Token: 0x040029EB RID: 10731
	public double lastClipUpdate;

	// Token: 0x040029EC RID: 10732
	public float clipUpdateInterval = 0.1f;

	// Token: 0x040029ED RID: 10733
	public double themeStartTime;

	// Token: 0x040029EE RID: 10734
	public int lastActiveClipRefresh = -10;

	// Token: 0x040029EF RID: 10735
	public int activeClipRefreshInterval = 1;

	// Token: 0x040029F0 RID: 10736
	public bool forceThemeChange;

	// Token: 0x040029F1 RID: 10737
	public float randomIntensityJumpChance;

	// Token: 0x040029F2 RID: 10738
	public int clipScheduleBarsEarly = 1;

	// Token: 0x040029F3 RID: 10739
	public List<global::MusicTheme.PositionedClip> activeClips = new List<global::MusicTheme.PositionedClip>();

	// Token: 0x040029F4 RID: 10740
	public List<global::MusicTheme.PositionedClip> activeMusicClips = new List<global::MusicTheme.PositionedClip>();

	// Token: 0x040029F5 RID: 10741
	public List<global::MusicTheme.PositionedClip> activeControlClips = new List<global::MusicTheme.PositionedClip>();

	// Token: 0x040029F6 RID: 10742
	public List<global::MusicZone> currentMusicZones = new List<global::MusicZone>();

	// Token: 0x040029F7 RID: 10743
	public int currentBar;

	// Token: 0x040029F8 RID: 10744
	public int barOffset;

	// Token: 0x02000582 RID: 1410
	[Serializable]
	public class ClipPlaybackData : Pool.IPooled
	{
		// Token: 0x06003E83 RID: 16003 RVA: 0x0017B968 File Offset: 0x00179B68
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x0017B96C File Offset: 0x00179B6C
		void Pool.IPooled.EnterPool()
		{
			this.source = null;
			this.positionedClip = null;
			this.isActive = false;
			this.fadingIn = false;
			this.fadingOut = false;
			this.fadeStarted = 0.0;
			this.needsSync = false;
		}

		// Token: 0x040029F9 RID: 10745
		public AudioSource source;

		// Token: 0x040029FA RID: 10746
		public global::MusicTheme.PositionedClip positionedClip;

		// Token: 0x040029FB RID: 10747
		public bool isActive;

		// Token: 0x040029FC RID: 10748
		public bool fadingIn;

		// Token: 0x040029FD RID: 10749
		public bool fadingOut;

		// Token: 0x040029FE RID: 10750
		public double fadeStarted;

		// Token: 0x040029FF RID: 10751
		public bool needsSync;
	}
}
