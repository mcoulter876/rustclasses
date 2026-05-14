using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000592 RID: 1426
public class SoundDefinition : ScriptableObject
{
	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06003EBE RID: 16062 RVA: 0x0017C4A4 File Offset: 0x0017A6A4
	public float maxDistance
	{
		get
		{
			if (this.template == null)
			{
				return 0f;
			}
			AudioSource component = this.template.Get().GetComponent<AudioSource>();
			if (component == null)
			{
				return 0f;
			}
			return component.maxDistance;
		}
	}

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06003EBF RID: 16063 RVA: 0x0017C4E8 File Offset: 0x0017A6E8
	public float maxDistanceSqr
	{
		get
		{
			float maxDistance = this.maxDistance;
			return maxDistance * maxDistance;
		}
	}

	// Token: 0x06003EC0 RID: 16064 RVA: 0x0017C4F4 File Offset: 0x0017A6F4
	public float GetLength()
	{
		float num = 0f;
		for (int i = 0; i < this.weightedAudioClips.Count; i++)
		{
			AudioClip audioClip = this.weightedAudioClips[i].audioClip;
			if (audioClip)
			{
				num = Mathf.Max(audioClip.length, num);
			}
		}
		for (int j = 0; j < this.distanceAudioClips.Count; j++)
		{
			List<global::WeightedAudioClip> audioClips = this.distanceAudioClips[j].audioClips;
			for (int k = 0; k < audioClips.Count; k++)
			{
				AudioClip audioClip2 = audioClips[k].audioClip;
				if (audioClip2)
				{
					num = Mathf.Max(audioClip2.length, num);
				}
			}
		}
		float num2 = 1f / (this.pitch - this.pitchVariation);
		return num * num2;
	}

	// Token: 0x06003EC1 RID: 16065 RVA: 0x0017C5C8 File Offset: 0x0017A7C8
	public global::Sound Play()
	{
		return null;
	}

	// Token: 0x06003EC2 RID: 16066 RVA: 0x0017C5CC File Offset: 0x0017A7CC
	public global::Sound Play(GameObject forGameObject)
	{
		return null;
	}

	// Token: 0x04002A6C RID: 10860
	public global::GameObjectRef template;

	// Token: 0x04002A6D RID: 10861
	[Horizontal(2, -1)]
	public List<global::WeightedAudioClip> weightedAudioClips = new List<global::WeightedAudioClip>
	{
		new global::WeightedAudioClip()
	};

	// Token: 0x04002A6E RID: 10862
	public List<global::SoundDefinition.DistanceAudioClipList> distanceAudioClips;

	// Token: 0x04002A6F RID: 10863
	public global::SoundClass soundClass;

	// Token: 0x04002A70 RID: 10864
	public bool defaultToFirstPerson;

	// Token: 0x04002A71 RID: 10865
	public bool loop;

	// Token: 0x04002A72 RID: 10866
	public bool randomizeStartPosition;

	// Token: 0x04002A73 RID: 10867
	public bool useHighQualityFades;

	// Token: 0x04002A74 RID: 10868
	[Range(0f, 1f)]
	public float volume = 1f;

	// Token: 0x04002A75 RID: 10869
	[Range(0f, 1f)]
	public float volumeVariation;

	// Token: 0x04002A76 RID: 10870
	[Range(-3f, 3f)]
	public float pitch = 1f;

	// Token: 0x04002A77 RID: 10871
	[Range(0f, 1f)]
	public float pitchVariation;

	// Token: 0x04002A78 RID: 10872
	[Header("Voice limiting")]
	public bool dontVoiceLimit;

	// Token: 0x04002A79 RID: 10873
	public int globalVoiceMaxCount = 100;

	// Token: 0x04002A7A RID: 10874
	public int localVoiceMaxCount = 100;

	// Token: 0x04002A7B RID: 10875
	public float localVoiceRange = 10f;

	// Token: 0x04002A7C RID: 10876
	public float voiceLimitFadeOutTime = 0.05f;

	// Token: 0x04002A7D RID: 10877
	public float localVoiceDebounceTime = 0.1f;

	// Token: 0x04002A7E RID: 10878
	[Header("Occlusion Settings")]
	public bool forceOccludedPlayback;

	// Token: 0x04002A7F RID: 10879
	[Header("Doppler")]
	public bool enableDoppler;

	// Token: 0x04002A80 RID: 10880
	public float dopplerAmount = 0.18f;

	// Token: 0x04002A81 RID: 10881
	public float dopplerScale = 1f;

	// Token: 0x04002A82 RID: 10882
	public float dopplerAdjustmentRate = 1f;

	// Token: 0x04002A83 RID: 10883
	[Header("Custom curves")]
	public AnimationCurve falloffCurve;

	// Token: 0x04002A84 RID: 10884
	public bool useCustomFalloffCurve;

	// Token: 0x04002A85 RID: 10885
	public AnimationCurve spatialBlendCurve;

	// Token: 0x04002A86 RID: 10886
	public bool useCustomSpatialBlendCurve;

	// Token: 0x04002A87 RID: 10887
	public AnimationCurve spreadCurve;

	// Token: 0x04002A88 RID: 10888
	public bool useCustomSpreadCurve;

	// Token: 0x02000593 RID: 1427
	[Serializable]
	public class DistanceAudioClipList
	{
		// Token: 0x04002A89 RID: 10889
		public int distance;

		// Token: 0x04002A8A RID: 10890
		[Horizontal(2, -1)]
		public List<global::WeightedAudioClip> audioClips;
	}
}
