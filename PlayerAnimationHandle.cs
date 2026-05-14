using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Token: 0x020008FA RID: 2298
public struct PlayerAnimationHandle : IEquatable<global::PlayerAnimationHandle>
{
	// Token: 0x06004CB0 RID: 19632 RVA: 0x001BE044 File Offset: 0x001BC244
	public bool Equals(global::PlayerAnimationHandle other)
	{
		return this.Playable.Equals(other.Playable) && this.LayerMixer.Equals(other.LayerMixer) && this.Graph.Equals(other.Graph) && this.Length.Equals(other.Length) && this.Valid == other.Valid && this.InputPort == other.InputPort;
	}

	// Token: 0x06004CB1 RID: 19633 RVA: 0x001BE0D8 File Offset: 0x001BC2D8
	public override bool Equals(object obj)
	{
		if (obj is global::PlayerAnimationHandle)
		{
			global::PlayerAnimationHandle other = (global::PlayerAnimationHandle)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06004CB2 RID: 19634 RVA: 0x001BE100 File Offset: 0x001BC300
	public override int GetHashCode()
	{
		return HashCode.Combine<AnimationClipPlayable, AnimationLayerMixerPlayable, PlayableGraph, float, bool, int>(this.Playable, this.LayerMixer, this.Graph, this.Length, this.Valid, this.InputPort);
	}

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x06004CB3 RID: 19635 RVA: 0x001BE12C File Offset: 0x001BC32C
	// (set) Token: 0x06004CB4 RID: 19636 RVA: 0x001BE134 File Offset: 0x001BC334
	public AnimationClipPlayable Playable { readonly get; private set; }

	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x06004CB5 RID: 19637 RVA: 0x001BE140 File Offset: 0x001BC340
	// (set) Token: 0x06004CB6 RID: 19638 RVA: 0x001BE148 File Offset: 0x001BC348
	public AnimationLayerMixerPlayable LayerMixer { readonly get; private set; }

	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x06004CB7 RID: 19639 RVA: 0x001BE154 File Offset: 0x001BC354
	// (set) Token: 0x06004CB8 RID: 19640 RVA: 0x001BE15C File Offset: 0x001BC35C
	public PlayableGraph Graph { readonly get; private set; }

	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x06004CB9 RID: 19641 RVA: 0x001BE168 File Offset: 0x001BC368
	// (set) Token: 0x06004CBA RID: 19642 RVA: 0x001BE170 File Offset: 0x001BC370
	public float Length { readonly get; private set; }

	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06004CBB RID: 19643 RVA: 0x001BE17C File Offset: 0x001BC37C
	// (set) Token: 0x06004CBC RID: 19644 RVA: 0x001BE184 File Offset: 0x001BC384
	public bool Valid { readonly get; private set; }

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x06004CBD RID: 19645 RVA: 0x001BE190 File Offset: 0x001BC390
	// (set) Token: 0x06004CBE RID: 19646 RVA: 0x001BE198 File Offset: 0x001BC398
	public int InputPort { readonly get; private set; }

	// Token: 0x06004CBF RID: 19647 RVA: 0x001BE1A4 File Offset: 0x001BC3A4
	public readonly void SetProgress(float progress)
	{
		if (!this.Valid || !this.Playable.IsValid<AnimationClipPlayable>() || !this.Graph.IsValid())
		{
			return;
		}
		progress = Mathf.Clamp01(progress);
		this.Playable.SetTime((double)(progress * this.Length));
	}

	// Token: 0x06004CC0 RID: 19648 RVA: 0x001BE1F4 File Offset: 0x001BC3F4
	public readonly void SetTime(float time)
	{
		if (!this.Valid)
		{
			return;
		}
		time = Mathf.Clamp(time, 0f, this.Length);
		this.Playable.SetTime((double)time);
	}

	// Token: 0x06004CC1 RID: 19649 RVA: 0x001BE220 File Offset: 0x001BC420
	public readonly void Play()
	{
		if (!this.Valid)
		{
			return;
		}
		this.Playable.Play<AnimationClipPlayable>();
	}

	// Token: 0x06004CC2 RID: 19650 RVA: 0x001BE238 File Offset: 0x001BC438
	public readonly void Pause()
	{
		if (!this.Valid)
		{
			return;
		}
		this.Playable.Pause<AnimationClipPlayable>();
	}

	// Token: 0x06004CC3 RID: 19651 RVA: 0x001BE250 File Offset: 0x001BC450
	public void Dispose()
	{
		if (!this.Valid)
		{
			return;
		}
		if (this.Graph.IsValid())
		{
			this.LayerMixer.DisconnectInput(this.InputPort);
			if (this.Playable.IsValid<AnimationClipPlayable>())
			{
				this.Graph.DestroyPlayable<AnimationClipPlayable>(this.Playable);
			}
		}
		this.Valid = false;
	}

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x001BE2B0 File Offset: 0x001BC4B0
	public static global::PlayerAnimationHandle InvalidHandle
	{
		get
		{
			return new global::PlayerAnimationHandle
			{
				Valid = false
			};
		}
	}

	// Token: 0x06004CC5 RID: 19653 RVA: 0x001BE2D0 File Offset: 0x001BC4D0
	public static global::PlayerAnimationHandle Create(AnimationClip clip, PlayableGraph playableGraph, AnimationLayerMixerPlayable layerMixer, int inputPort, AvatarMask mask, bool additive, bool useLegAnimator, bool autoPlay = true)
	{
		global::PlayerAnimationHandle result = default(global::PlayerAnimationHandle);
		layerMixer.DisconnectInput(inputPort);
		result.Length = clip.length;
		result.Graph = playableGraph;
		result.LayerMixer = layerMixer;
		result.InputPort = inputPort;
		result.Playable = AnimationClipPlayable.Create(playableGraph, clip);
		result.Valid = true;
		layerMixer.ConnectInput(inputPort, result.Playable, 0);
		layerMixer.SetInputWeight(inputPort, 1f);
		layerMixer.SetLayerMaskFromAvatarMask((uint)inputPort, mask);
		layerMixer.SetLayerAdditive((uint)inputPort, additive);
		if (!autoPlay)
		{
			result.Playable.Pause<AnimationClipPlayable>();
		}
		else
		{
			result.Playable.Play<AnimationClipPlayable>();
		}
		return result;
	}
}
