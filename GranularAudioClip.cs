using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000577 RID: 1399
public class GranularAudioClip : MonoBehaviour
{
	// Token: 0x06003E61 RID: 15969 RVA: 0x0017B01C File Offset: 0x0017921C
	private void Update()
	{
		if (!this.inited && this.sourceClip.loadState == AudioDataLoadState.Loaded)
		{
			this.sampleRate = this.sourceClip.frequency;
			this.sourceAudioData = new float[this.sourceClip.samples * this.sourceClip.channels];
			this.sourceClip.GetData(this.sourceAudioData, 0);
			this.InitAudioClip();
			AudioSource component = base.GetComponent<AudioSource>();
			component.clip = this.granularClip;
			component.loop = true;
			component.Play();
			this.inited = true;
		}
		this.RefreshCachedData();
	}

	// Token: 0x06003E62 RID: 15970 RVA: 0x0017B0B8 File Offset: 0x001792B8
	private void RefreshCachedData()
	{
		this.grainAttackSamples = Mathf.FloorToInt(this.grainAttack * (float)this.sampleRate * (float)this.sourceChannels);
		this.grainSustainSamples = Mathf.FloorToInt(this.grainSustain * (float)this.sampleRate * (float)this.sourceChannels);
		this.grainReleaseSamples = Mathf.FloorToInt(this.grainRelease * (float)this.sampleRate * (float)this.sourceChannels);
		this.grainFrequencySamples = Mathf.FloorToInt(this.grainFrequency * (float)this.sampleRate * (float)this.sourceChannels);
	}

	// Token: 0x06003E63 RID: 15971 RVA: 0x0017B14C File Offset: 0x0017934C
	private void InitAudioClip()
	{
		int lengthSamples = 1;
		int num = 1;
		UnityEngine.AudioSettings.GetDSPBufferSize(out lengthSamples, out num);
		this.granularClip = AudioClip.Create(this.sourceClip.name + " (granular)", lengthSamples, this.sourceClip.channels, this.sampleRate, true, new AudioClip.PCMReaderCallback(this.OnAudioRead));
		this.sourceChannels = this.sourceClip.channels;
	}

	// Token: 0x06003E64 RID: 15972 RVA: 0x0017B1B8 File Offset: 0x001793B8
	private void OnAudioRead(float[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			if (this.samplesUntilNextGrain <= 0)
			{
				this.SpawnGrain();
			}
			float num = 0f;
			for (int j = 0; j < this.grains.Count; j++)
			{
				num += this.grains[j].GetSample();
			}
			data[i] = num;
			this.samplesUntilNextGrain--;
		}
		this.CleanupFinishedGrains();
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x0017B22C File Offset: 0x0017942C
	private void SpawnGrain()
	{
		if (this.grainFrequencySamples == 0)
		{
			return;
		}
		float num = (float)(this.random.NextDouble() * (double)this.sourceTimeVariation * 2.0) - this.sourceTimeVariation;
		int start = Mathf.FloorToInt((this.sourceTime + num) * (float)this.sampleRate / (float)this.sourceChannels);
		global::GranularAudioClip.Grain grain = Pool.Get<global::GranularAudioClip.Grain>();
		grain.Init(this.sourceAudioData, start, this.grainAttackSamples, this.grainSustainSamples, this.grainReleaseSamples);
		this.grains.Add(grain);
		this.samplesUntilNextGrain = this.grainFrequencySamples;
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x0017B2C4 File Offset: 0x001794C4
	private void CleanupFinishedGrains()
	{
		for (int i = this.grains.Count - 1; i >= 0; i--)
		{
			global::GranularAudioClip.Grain grain = this.grains[i];
			if (grain.finished)
			{
				Pool.Free<global::GranularAudioClip.Grain>(ref grain);
				this.grains.RemoveAt(i);
			}
		}
	}

	// Token: 0x0400299A RID: 10650
	public AudioClip sourceClip;

	// Token: 0x0400299B RID: 10651
	private float[] sourceAudioData;

	// Token: 0x0400299C RID: 10652
	private int sourceChannels = 1;

	// Token: 0x0400299D RID: 10653
	public AudioClip granularClip;

	// Token: 0x0400299E RID: 10654
	public int sampleRate = 44100;

	// Token: 0x0400299F RID: 10655
	public float sourceTime = 0.5f;

	// Token: 0x040029A0 RID: 10656
	public float sourceTimeVariation = 0.1f;

	// Token: 0x040029A1 RID: 10657
	public float grainAttack = 0.1f;

	// Token: 0x040029A2 RID: 10658
	public float grainSustain = 0.1f;

	// Token: 0x040029A3 RID: 10659
	public float grainRelease = 0.1f;

	// Token: 0x040029A4 RID: 10660
	public float grainFrequency = 0.1f;

	// Token: 0x040029A5 RID: 10661
	public int grainAttackSamples;

	// Token: 0x040029A6 RID: 10662
	public int grainSustainSamples;

	// Token: 0x040029A7 RID: 10663
	public int grainReleaseSamples;

	// Token: 0x040029A8 RID: 10664
	public int grainFrequencySamples;

	// Token: 0x040029A9 RID: 10665
	public int samplesUntilNextGrain;

	// Token: 0x040029AA RID: 10666
	public List<global::GranularAudioClip.Grain> grains = new List<global::GranularAudioClip.Grain>();

	// Token: 0x040029AB RID: 10667
	private System.Random random = new System.Random();

	// Token: 0x040029AC RID: 10668
	private bool inited;

	// Token: 0x02000578 RID: 1400
	public class Grain : Pool.IPooled
	{
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x0017B394 File Offset: 0x00179594
		public bool finished
		{
			get
			{
				return this.currentSample >= this.endSample;
			}
		}

		// Token: 0x06003E69 RID: 15977 RVA: 0x0017B3A8 File Offset: 0x001795A8
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x0017B3AC File Offset: 0x001795AC
		void Pool.IPooled.EnterPool()
		{
			this.sourceData = null;
			this.sourceDataLength = 0;
			this.startSample = 0;
			this.currentSample = 0;
			this.attackTimeSamples = 0;
			this.sustainTimeSamples = 0;
			this.releaseTimeSamples = 0;
			this.gain = 0f;
			this.gainPerSampleAttack = 0f;
			this.gainPerSampleRelease = 0f;
			this.attackEndSample = 0;
			this.releaseStartSample = 0;
			this.endSample = 0;
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x0017B420 File Offset: 0x00179620
		public void Init(float[] source, int start, int attack, int sustain, int release)
		{
			this.sourceData = source;
			this.sourceDataLength = this.sourceData.Length;
			this.startSample = start;
			this.currentSample = start;
			this.attackTimeSamples = attack;
			this.sustainTimeSamples = sustain;
			this.releaseTimeSamples = release;
			this.gainPerSampleAttack = 1f / (float)this.attackTimeSamples;
			this.gainPerSampleRelease = -1f / (float)this.releaseTimeSamples;
			this.attackEndSample = this.startSample + this.attackTimeSamples;
			this.releaseStartSample = this.attackEndSample + this.sustainTimeSamples;
			this.endSample = this.releaseStartSample + this.releaseTimeSamples;
			this.gain = 0f;
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x0017B4D4 File Offset: 0x001796D4
		public float GetSample()
		{
			int num = this.currentSample % this.sourceDataLength;
			if (num < 0)
			{
				num += this.sourceDataLength;
			}
			float num2 = this.sourceData[num];
			if (this.currentSample <= this.attackEndSample)
			{
				this.gain += this.gainPerSampleAttack;
			}
			else if (this.currentSample >= this.releaseStartSample)
			{
				this.gain += this.gainPerSampleRelease;
			}
			this.currentSample++;
			return num2 * this.gain;
		}

		// Token: 0x040029AD RID: 10669
		private float[] sourceData;

		// Token: 0x040029AE RID: 10670
		private int sourceDataLength;

		// Token: 0x040029AF RID: 10671
		private int startSample;

		// Token: 0x040029B0 RID: 10672
		private int currentSample;

		// Token: 0x040029B1 RID: 10673
		private int attackTimeSamples;

		// Token: 0x040029B2 RID: 10674
		private int sustainTimeSamples;

		// Token: 0x040029B3 RID: 10675
		private int releaseTimeSamples;

		// Token: 0x040029B4 RID: 10676
		private float gain;

		// Token: 0x040029B5 RID: 10677
		private float gainPerSampleAttack;

		// Token: 0x040029B6 RID: 10678
		private float gainPerSampleRelease;

		// Token: 0x040029B7 RID: 10679
		private int attackEndSample;

		// Token: 0x040029B8 RID: 10680
		private int releaseStartSample;

		// Token: 0x040029B9 RID: 10681
		private int endSample;
	}
}
