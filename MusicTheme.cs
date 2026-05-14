using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000583 RID: 1411
[CreateAssetMenu(menuName = "Rust/MusicTheme")]
public class MusicTheme : ScriptableObject
{
	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06003E86 RID: 16006 RVA: 0x0017B9B0 File Offset: 0x00179BB0
	public int layerCount
	{
		get
		{
			return this.layers.Count;
		}
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06003E87 RID: 16007 RVA: 0x0017B9C0 File Offset: 0x00179BC0
	public int samplesPerBar
	{
		get
		{
			return global::MusicUtil.BarsToSamples(this.tempo, 1f, 44100);
		}
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x0017B9D8 File Offset: 0x00179BD8
	private void OnValidate()
	{
		this.audioClipDict.Clear();
		this.activeClips.Clear();
		this.UpdateLengthInBars();
		for (int i = 0; i < this.clips.Count; i++)
		{
			global::MusicTheme.PositionedClip positionedClip = this.clips[i];
			int num = this.ActiveClipCollectionID(positionedClip.startingBar - 8);
			int num2 = this.ActiveClipCollectionID(positionedClip.endingBar);
			for (int j = num; j <= num2; j++)
			{
				if (!this.activeClips.ContainsKey(j))
				{
					this.activeClips.Add(j, new List<global::MusicTheme.PositionedClip>());
				}
				if (!this.activeClips[j].Contains(positionedClip))
				{
					this.activeClips[j].Add(positionedClip);
				}
			}
			if (positionedClip.musicClip != null)
			{
				AudioClip audioClip = positionedClip.musicClip.audioClip;
				if (!this.audioClipDict.ContainsKey(audioClip))
				{
					this.audioClipDict.Add(audioClip, true);
				}
				if (positionedClip.startingBar < 8 && !this.firstAudioClips.Contains(audioClip))
				{
					this.firstAudioClips.Add(audioClip);
				}
				positionedClip.musicClip.lengthInBarsWithTail = Mathf.CeilToInt(global::MusicUtil.SecondsToBars(this.tempo, (double)positionedClip.musicClip.audioClip.length));
			}
		}
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x0017BB20 File Offset: 0x00179D20
	public List<global::MusicTheme.PositionedClip> GetActiveClipsForBar(int bar)
	{
		int key = this.ActiveClipCollectionID(bar);
		if (!this.activeClips.ContainsKey(key))
		{
			return null;
		}
		return this.activeClips[key];
	}

	// Token: 0x06003E8A RID: 16010 RVA: 0x0017BB54 File Offset: 0x00179D54
	private int ActiveClipCollectionID(int bar)
	{
		return Mathf.FloorToInt(Mathf.Max((float)(bar / 4), 0f));
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x0017BB6C File Offset: 0x00179D6C
	public global::MusicTheme.Layer LayerById(int id)
	{
		if (this.layers.Count <= id)
		{
			return null;
		}
		return this.layers[id];
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x0017BB8C File Offset: 0x00179D8C
	public void AddLayer()
	{
		global::MusicTheme.Layer layer = new global::MusicTheme.Layer();
		layer.name = "layer " + this.layers.Count.ToString();
		this.layers.Add(layer);
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x0017BBD0 File Offset: 0x00179DD0
	private void UpdateLengthInBars()
	{
		int num = 0;
		for (int i = 0; i < this.clips.Count; i++)
		{
			global::MusicTheme.PositionedClip positionedClip = this.clips[i];
			if (!(positionedClip.musicClip == null))
			{
				int num2 = positionedClip.startingBar + positionedClip.musicClip.lengthInBars;
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		this.lengthInBars = num;
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x0017BC30 File Offset: 0x00179E30
	public bool CanPlayInEnvironment(int currentBiome, int currentTopology, float currentRain, float currentSnow, float currentWind)
	{
		return (!TOD_Sky.Instance || this.time.Evaluate(TOD_Sky.Instance.Cycle.Hour) >= 0f) && (this.biomes == (TerrainBiome.Enum)(-1) || (this.biomes & (TerrainBiome.Enum)currentBiome) != (TerrainBiome.Enum)0) && (this.topologies == (TerrainTopology.Enum)(-1) || (this.topologies & (TerrainTopology.Enum)currentTopology) == (TerrainTopology.Enum)0) && ((this.rain.min <= 0f && this.rain.max >= 1f) || currentRain >= this.rain.min) && currentRain <= this.rain.max && ((this.snow.min <= 0f && this.snow.max >= 1f) || currentSnow >= this.snow.min) && currentSnow <= this.snow.max && ((this.wind.min <= 0f && this.wind.max >= 1f) || currentWind >= this.wind.min) && currentWind <= this.wind.max;
	}

	// Token: 0x06003E8F RID: 16015 RVA: 0x0017BD64 File Offset: 0x00179F64
	public bool FirstClipsLoaded()
	{
		for (int i = 0; i < this.firstAudioClips.Count; i++)
		{
			if (this.firstAudioClips[i].loadState != AudioDataLoadState.Loaded)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x0017BDA0 File Offset: 0x00179FA0
	public bool ContainsAudioClip(AudioClip clip)
	{
		return this.audioClipDict.ContainsKey(clip);
	}

	// Token: 0x04002A00 RID: 10752
	[Header("Basic info")]
	public float tempo = 80f;

	// Token: 0x04002A01 RID: 10753
	public int intensityHoldBars = 4;

	// Token: 0x04002A02 RID: 10754
	public int lengthInBars;

	// Token: 0x04002A03 RID: 10755
	[Header("Playback restrictions")]
	public bool canPlayInMenus = true;

	// Token: 0x04002A04 RID: 10756
	[Horizontal(2, -1)]
	public global::MusicTheme.ValueRange rain = new global::MusicTheme.ValueRange(0f, 1f);

	// Token: 0x04002A05 RID: 10757
	[Horizontal(2, -1)]
	public global::MusicTheme.ValueRange wind = new global::MusicTheme.ValueRange(0f, 1f);

	// Token: 0x04002A06 RID: 10758
	[Horizontal(2, -1)]
	public global::MusicTheme.ValueRange snow = new global::MusicTheme.ValueRange(0f, 1f);

	// Token: 0x04002A07 RID: 10759
	[InspectorFlags]
	public TerrainBiome.Enum biomes = (TerrainBiome.Enum)(-1);

	// Token: 0x04002A08 RID: 10760
	[InspectorFlags]
	public TerrainTopology.Enum topologies = (TerrainTopology.Enum)(-1);

	// Token: 0x04002A09 RID: 10761
	public AnimationCurve time = AnimationCurve.Linear(0f, 0f, 24f, 0f);

	// Token: 0x04002A0A RID: 10762
	[Header("Clip data")]
	public List<global::MusicTheme.PositionedClip> clips = new List<global::MusicTheme.PositionedClip>();

	// Token: 0x04002A0B RID: 10763
	public List<global::MusicTheme.Layer> layers = new List<global::MusicTheme.Layer>();

	// Token: 0x04002A0C RID: 10764
	private Dictionary<int, List<global::MusicTheme.PositionedClip>> activeClips = new Dictionary<int, List<global::MusicTheme.PositionedClip>>();

	// Token: 0x04002A0D RID: 10765
	private List<AudioClip> firstAudioClips = new List<AudioClip>();

	// Token: 0x04002A0E RID: 10766
	private Dictionary<AudioClip, bool> audioClipDict = new Dictionary<AudioClip, bool>();

	// Token: 0x02000584 RID: 1412
	[Serializable]
	public class Layer
	{
		// Token: 0x04002A0F RID: 10767
		public string name = "layer";
	}

	// Token: 0x02000585 RID: 1413
	[Serializable]
	public class PositionedClip
	{
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x0017BE94 File Offset: 0x0017A094
		public int endingBar
		{
			get
			{
				if (!(this.musicClip == null))
				{
					return this.startingBar + this.musicClip.lengthInBarsWithTail;
				}
				return this.startingBar;
			}
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x0017BEC0 File Offset: 0x0017A0C0
		public bool CanPlay(float intensity)
		{
			return (intensity > this.minIntensity || (this.minIntensity == 0f && intensity == 0f)) && intensity <= this.maxIntensity;
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x0017BEF0 File Offset: 0x0017A0F0
		public bool isControlClip
		{
			get
			{
				return this.musicClip == null;
			}
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x0017BF00 File Offset: 0x0017A100
		public void CopySettingsFrom(global::MusicTheme.PositionedClip otherClip)
		{
			if (this.isControlClip != otherClip.isControlClip)
			{
				return;
			}
			if (otherClip == this)
			{
				return;
			}
			this.allowFadeIn = otherClip.allowFadeIn;
			this.fadeInTime = otherClip.fadeInTime;
			this.allowFadeOut = otherClip.allowFadeOut;
			this.fadeOutTime = otherClip.fadeOutTime;
			this.maxIntensity = otherClip.maxIntensity;
			this.minIntensity = otherClip.minIntensity;
			this.intensityReduction = otherClip.intensityReduction;
		}

		// Token: 0x04002A10 RID: 10768
		public global::MusicTheme theme;

		// Token: 0x04002A11 RID: 10769
		public global::MusicClip musicClip;

		// Token: 0x04002A12 RID: 10770
		public int startingBar;

		// Token: 0x04002A13 RID: 10771
		public int layerId;

		// Token: 0x04002A14 RID: 10772
		public float minIntensity;

		// Token: 0x04002A15 RID: 10773
		public float maxIntensity = 1f;

		// Token: 0x04002A16 RID: 10774
		public bool allowFadeIn = true;

		// Token: 0x04002A17 RID: 10775
		public bool allowFadeOut = true;

		// Token: 0x04002A18 RID: 10776
		public float fadeInTime = 1f;

		// Token: 0x04002A19 RID: 10777
		public float fadeOutTime = 0.5f;

		// Token: 0x04002A1A RID: 10778
		public float intensityReduction;

		// Token: 0x04002A1B RID: 10779
		public int jumpBarCount;

		// Token: 0x04002A1C RID: 10780
		public float jumpMinimumIntensity = 0.5f;

		// Token: 0x04002A1D RID: 10781
		public float jumpMaximumIntensity = 0.5f;
	}

	// Token: 0x02000586 RID: 1414
	[Serializable]
	public class ValueRange
	{
		// Token: 0x06003E98 RID: 16024 RVA: 0x0017BFD0 File Offset: 0x0017A1D0
		public ValueRange(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04002A1E RID: 10782
		public float min;

		// Token: 0x04002A1F RID: 10783
		public float max;
	}
}
