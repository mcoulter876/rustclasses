using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200058D RID: 1421
public class SlicedGranularAudioClip : MonoBehaviour, IClientComponent
{
	// Token: 0x04002A3C RID: 10812
	public AudioSource source;

	// Token: 0x04002A3D RID: 10813
	public AudioClip sourceClip;

	// Token: 0x04002A3E RID: 10814
	public AudioClip granularClip;

	// Token: 0x04002A3F RID: 10815
	public int sampleRate = 44100;

	// Token: 0x04002A40 RID: 10816
	public float grainAttack = 0.1f;

	// Token: 0x04002A41 RID: 10817
	public float grainSustain = 0.1f;

	// Token: 0x04002A42 RID: 10818
	public float grainRelease = 0.1f;

	// Token: 0x04002A43 RID: 10819
	public float grainFrequency = 0.1f;

	// Token: 0x04002A44 RID: 10820
	public int grainAttackSamples;

	// Token: 0x04002A45 RID: 10821
	public int grainSustainSamples;

	// Token: 0x04002A46 RID: 10822
	public int grainReleaseSamples;

	// Token: 0x04002A47 RID: 10823
	public int grainFrequencySamples;

	// Token: 0x04002A48 RID: 10824
	public int samplesUntilNextGrain;

	// Token: 0x04002A49 RID: 10825
	public List<global::SlicedGranularAudioClip.Grain> grains = new List<global::SlicedGranularAudioClip.Grain>();

	// Token: 0x04002A4A RID: 10826
	public List<int> startPositions = new List<int>();

	// Token: 0x04002A4B RID: 10827
	public int lastStartPositionIdx = int.MaxValue;

	// Token: 0x04002A4C RID: 10828
	public bool playOnAwake = true;

	// Token: 0x0200058E RID: 1422
	public class Grain : Pool.IPooled
	{
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x0017C1FC File Offset: 0x0017A3FC
		public bool finished
		{
			get
			{
				return this.currentSample >= this.endSample;
			}
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x0017C210 File Offset: 0x0017A410
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x0017C214 File Offset: 0x0017A414
		void Pool.IPooled.EnterPool()
		{
			this.sourceData = null;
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

		// Token: 0x06003EB3 RID: 16051 RVA: 0x0017C284 File Offset: 0x0017A484
		public void Init(float[] source, int start, int attack, int sustain, int release)
		{
			this.sourceData = source;
			this.startSample = start;
			this.currentSample = start;
			this.attackTimeSamples = attack;
			this.sustainTimeSamples = sustain;
			this.releaseTimeSamples = release;
			this.gainPerSampleAttack = 0.5f / (float)this.attackTimeSamples;
			this.gainPerSampleRelease = -0.5f / (float)this.releaseTimeSamples;
			this.attackEndSample = this.startSample + this.attackTimeSamples;
			this.releaseStartSample = this.attackEndSample + this.sustainTimeSamples;
			this.endSample = this.releaseStartSample + this.releaseTimeSamples;
			this.gain = 0f;
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x0017C328 File Offset: 0x0017A528
		public float GetSample()
		{
			if (this.currentSample >= this.sourceData.Length)
			{
				return 0f;
			}
			float num = this.sourceData[this.currentSample];
			if (this.currentSample <= this.attackEndSample)
			{
				this.gain += this.gainPerSampleAttack;
				if (this.gain > 0.5f)
				{
					this.gain = 0.5f;
				}
			}
			else if (this.currentSample >= this.releaseStartSample)
			{
				this.gain += this.gainPerSampleRelease;
				if (this.gain < 0f)
				{
					this.gain = 0f;
				}
			}
			this.currentSample++;
			return num * this.gain;
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x0017C3E4 File Offset: 0x0017A5E4
		public void FadeOut()
		{
			this.releaseStartSample = this.currentSample;
			this.endSample = this.releaseStartSample + this.releaseTimeSamples;
		}

		// Token: 0x04002A4D RID: 10829
		private float[] sourceData;

		// Token: 0x04002A4E RID: 10830
		private int startSample;

		// Token: 0x04002A4F RID: 10831
		private int currentSample;

		// Token: 0x04002A50 RID: 10832
		private int attackTimeSamples;

		// Token: 0x04002A51 RID: 10833
		private int sustainTimeSamples;

		// Token: 0x04002A52 RID: 10834
		private int releaseTimeSamples;

		// Token: 0x04002A53 RID: 10835
		private float gain;

		// Token: 0x04002A54 RID: 10836
		private float gainPerSampleAttack;

		// Token: 0x04002A55 RID: 10837
		private float gainPerSampleRelease;

		// Token: 0x04002A56 RID: 10838
		private int attackEndSample;

		// Token: 0x04002A57 RID: 10839
		private int releaseStartSample;

		// Token: 0x04002A58 RID: 10840
		private int endSample;
	}
}
