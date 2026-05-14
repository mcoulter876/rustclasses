using System;
using System.Collections.Generic;
using Facepunch;
using JSON;
using UnityEngine;

// Token: 0x02000570 RID: 1392
public class EngineAudioClip : MonoBehaviour, IClientComponent
{
	// Token: 0x06003E52 RID: 15954 RVA: 0x0017AC40 File Offset: 0x00178E40
	private int GetBucketRPM(int RPM)
	{
		return Mathf.RoundToInt((float)(RPM / 25)) * 25;
	}

	// Token: 0x04002966 RID: 10598
	public AudioClip granularClip;

	// Token: 0x04002967 RID: 10599
	public AudioClip accelerationClip;

	// Token: 0x04002968 RID: 10600
	public TextAsset accelerationCyclesJson;

	// Token: 0x04002969 RID: 10601
	public List<global::EngineAudioClip.EngineCycle> accelerationCycles = new List<global::EngineAudioClip.EngineCycle>();

	// Token: 0x0400296A RID: 10602
	public List<global::EngineAudioClip.EngineCycleBucket> cycleBuckets = new List<global::EngineAudioClip.EngineCycleBucket>();

	// Token: 0x0400296B RID: 10603
	public Dictionary<int, global::EngineAudioClip.EngineCycleBucket> accelerationCyclesByRPM = new Dictionary<int, global::EngineAudioClip.EngineCycleBucket>();

	// Token: 0x0400296C RID: 10604
	public Dictionary<int, int> rpmBucketLookup = new Dictionary<int, int>();

	// Token: 0x0400296D RID: 10605
	public int sampleRate = 44100;

	// Token: 0x0400296E RID: 10606
	public int samplesUntilNextGrain;

	// Token: 0x0400296F RID: 10607
	public int lastCycleId;

	// Token: 0x04002970 RID: 10608
	public List<global::EngineAudioClip.Grain> grains = new List<global::EngineAudioClip.Grain>();

	// Token: 0x04002971 RID: 10609
	public int currentRPM;

	// Token: 0x04002972 RID: 10610
	public int targetRPM = 1500;

	// Token: 0x04002973 RID: 10611
	public int minRPM;

	// Token: 0x04002974 RID: 10612
	public int maxRPM;

	// Token: 0x04002975 RID: 10613
	public int cyclePadding;

	// Token: 0x04002976 RID: 10614
	[Range(0f, 1f)]
	public float RPMControl;

	// Token: 0x04002977 RID: 10615
	public AudioSource source;

	// Token: 0x04002978 RID: 10616
	public float rpmLerpSpeed = 0.025f;

	// Token: 0x04002979 RID: 10617
	public float rpmLerpSpeedDown = 0.01f;

	// Token: 0x02000571 RID: 1393
	[Serializable]
	public class EngineCycle
	{
		// Token: 0x06003E54 RID: 15956 RVA: 0x0017ACC8 File Offset: 0x00178EC8
		public EngineCycle(int RPM, int startSample, int endSample, float period, int id)
		{
			this.RPM = RPM;
			this.startSample = startSample;
			this.endSample = endSample;
			this.period = period;
			this.id = id;
		}

		// Token: 0x0400297A RID: 10618
		public int RPM;

		// Token: 0x0400297B RID: 10619
		public int startSample;

		// Token: 0x0400297C RID: 10620
		public int endSample;

		// Token: 0x0400297D RID: 10621
		public float period;

		// Token: 0x0400297E RID: 10622
		public int id;
	}

	// Token: 0x02000572 RID: 1394
	public class EngineCycleBucket
	{
		// Token: 0x06003E55 RID: 15957 RVA: 0x0017ACF8 File Offset: 0x00178EF8
		public EngineCycleBucket(int RPM)
		{
			this.RPM = RPM;
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x0017AD20 File Offset: 0x00178F20
		public global::EngineAudioClip.EngineCycle GetCycle(System.Random random, int lastCycleId)
		{
			if (this.remainingCycles.Count == 0)
			{
				this.ResetRemainingCycles(random);
			}
			int index = this.remainingCycles.Pop<int>();
			if (this.cycles[index].id == lastCycleId)
			{
				if (this.remainingCycles.Count == 0)
				{
					this.ResetRemainingCycles(random);
				}
				index = this.remainingCycles.Pop<int>();
			}
			return this.cycles[index];
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x0017AD90 File Offset: 0x00178F90
		private void ResetRemainingCycles(System.Random random)
		{
			for (int i = 0; i < this.cycles.Count; i++)
			{
				this.remainingCycles.Add(i);
			}
			this.remainingCycles.Shuffle((uint)random.Next());
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x0017ADD0 File Offset: 0x00178FD0
		public void Add(global::EngineAudioClip.EngineCycle cycle)
		{
			if (!this.cycles.Contains(cycle))
			{
				this.cycles.Add(cycle);
			}
		}

		// Token: 0x0400297F RID: 10623
		public int RPM;

		// Token: 0x04002980 RID: 10624
		public List<global::EngineAudioClip.EngineCycle> cycles = new List<global::EngineAudioClip.EngineCycle>();

		// Token: 0x04002981 RID: 10625
		public List<int> remainingCycles = new List<int>();
	}

	// Token: 0x02000573 RID: 1395
	public class Grain : Pool.IPooled
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x0017ADEC File Offset: 0x00178FEC
		public bool finished
		{
			get
			{
				return this.currentSample >= this.endSample;
			}
		}

		// Token: 0x06003E5A RID: 15962 RVA: 0x0017AE00 File Offset: 0x00179000
		public void Init(float[] source, global::EngineAudioClip.EngineCycle cycle, int cyclePadding)
		{
			this.sourceData = source;
			this.startSample = cycle.startSample - cyclePadding;
			this.currentSample = this.startSample;
			this.attackTimeSamples = cyclePadding;
			this.sustainTimeSamples = cycle.endSample - cycle.startSample;
			this.releaseTimeSamples = cyclePadding;
			this.gainPerSampleAttack = 1f / (float)this.attackTimeSamples;
			this.gainPerSampleRelease = -1f / (float)this.releaseTimeSamples;
			this.attackEndSample = this.startSample + this.attackTimeSamples;
			this.releaseStartSample = this.attackEndSample + this.sustainTimeSamples;
			this.endSample = this.releaseStartSample + this.releaseTimeSamples;
			this.gain = 0f;
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x0017AEBC File Offset: 0x001790BC
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x0017AEC0 File Offset: 0x001790C0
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

		// Token: 0x06003E5D RID: 15965 RVA: 0x0017AF30 File Offset: 0x00179130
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
				if (this.gain > 0.8f)
				{
					this.gain = 0.8f;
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

		// Token: 0x04002982 RID: 10626
		private float[] sourceData;

		// Token: 0x04002983 RID: 10627
		private int startSample;

		// Token: 0x04002984 RID: 10628
		private int currentSample;

		// Token: 0x04002985 RID: 10629
		private int attackTimeSamples;

		// Token: 0x04002986 RID: 10630
		private int sustainTimeSamples;

		// Token: 0x04002987 RID: 10631
		private int releaseTimeSamples;

		// Token: 0x04002988 RID: 10632
		private float gain;

		// Token: 0x04002989 RID: 10633
		private float gainPerSampleAttack;

		// Token: 0x0400298A RID: 10634
		private float gainPerSampleRelease;

		// Token: 0x0400298B RID: 10635
		private int attackEndSample;

		// Token: 0x0400298C RID: 10636
		private int releaseStartSample;

		// Token: 0x0400298D RID: 10637
		private int endSample;
	}
}
