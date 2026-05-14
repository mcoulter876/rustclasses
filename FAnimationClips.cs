using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x0200168B RID: 5771
	public class FAnimationClips : Dictionary<string, int>
	{
		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06008276 RID: 33398 RVA: 0x002E0534 File Offset: 0x002DE734
		// (set) Token: 0x06008277 RID: 33399 RVA: 0x002E053C File Offset: 0x002DE73C
		public string CurrentAnimation { get; private set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06008278 RID: 33400 RVA: 0x002E0548 File Offset: 0x002DE748
		// (set) Token: 0x06008279 RID: 33401 RVA: 0x002E0550 File Offset: 0x002DE750
		public string PreviousAnimation { get; private set; }

		// Token: 0x0600827A RID: 33402 RVA: 0x002E055C File Offset: 0x002DE75C
		public FAnimationClips(Animator animator)
		{
			this.Animator = animator;
			this.CurrentAnimation = "";
			this.PreviousAnimation = "";
		}

		// Token: 0x0600827B RID: 33403 RVA: 0x002E0584 File Offset: 0x002DE784
		public void Add(string clipName, bool exactClipName = false)
		{
			this.AddClip(clipName, exactClipName);
		}

		// Token: 0x0600827C RID: 33404 RVA: 0x002E0590 File Offset: 0x002DE790
		public void AddClip(string clipName, bool exactClipName = false)
		{
			this.AddClip(this.Animator, clipName, exactClipName);
		}

		// Token: 0x0600827D RID: 33405 RVA: 0x002E05A0 File Offset: 0x002DE7A0
		public void AddClip(Animator animator, string clipName, bool exactClipName = false)
		{
			if (!animator)
			{
				Debug.LogError("No animator!");
				return;
			}
			string text = "";
			if (!exactClipName)
			{
				if (animator.StateExists(clipName, this.Layer))
				{
					text = clipName;
				}
				else if (animator.StateExists(clipName.CapitalizeFirstLetter(), 0))
				{
					text = clipName.CapitalizeFirstLetter();
				}
				else if (animator.StateExists(clipName.ToLower(), this.Layer))
				{
					text = clipName.ToLower();
				}
				else if (animator.StateExists(clipName.ToUpper(), this.Layer))
				{
					text = clipName.ToUpper();
				}
			}
			else if (animator.StateExists(clipName, this.Layer))
			{
				text = clipName;
			}
			if (text == "")
			{
				Debug.LogWarning("Clip with name " + clipName + " not exists in animator from game object " + animator.gameObject.name);
				return;
			}
			if (!base.ContainsKey(clipName))
			{
				base.Add(clipName, Animator.StringToHash(text));
			}
		}

		// Token: 0x0600827E RID: 33406 RVA: 0x002E0684 File Offset: 0x002DE884
		public void CrossFadeInFixedTime(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			if (base.ContainsKey(clip))
			{
				this.RefreshClipMemory(clip);
				if (startOver)
				{
					this.Animator.CrossFadeInFixedTime(base[clip], transitionTime, this.Layer, timeOffset);
					return;
				}
				if (!this.IsPlaying(clip))
				{
					this.Animator.CrossFadeInFixedTime(base[clip], transitionTime, this.Layer, timeOffset);
				}
			}
		}

		// Token: 0x0600827F RID: 33407 RVA: 0x002E06E4 File Offset: 0x002DE8E4
		public void CrossFade(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			if (base.ContainsKey(clip))
			{
				this.RefreshClipMemory(clip);
				if (startOver)
				{
					this.Animator.CrossFade(base[clip], transitionTime, this.Layer, timeOffset);
					return;
				}
				if (!this.IsPlaying(clip))
				{
					this.Animator.CrossFade(base[clip], transitionTime, this.Layer, timeOffset);
				}
			}
		}

		// Token: 0x06008280 RID: 33408 RVA: 0x002E0744 File Offset: 0x002DE944
		private void RefreshClipMemory(string name)
		{
			if (name != this.CurrentAnimation)
			{
				this.PreviousAnimation = this.CurrentAnimation;
				this.CurrentAnimation = name;
			}
		}

		// Token: 0x06008281 RID: 33409 RVA: 0x002E0768 File Offset: 0x002DE968
		public void SetFloat(string parameter, float value = 0f, float deltaSpeed = 60f)
		{
			float num = this.Animator.GetFloat(parameter);
			if (deltaSpeed >= 60f)
			{
				num = value;
			}
			else
			{
				num = FLogicMethods.FLerp(num, value, Time.deltaTime * deltaSpeed, 0.01f);
			}
			this.Animator.SetFloat(parameter, num);
		}

		// Token: 0x06008282 RID: 33410 RVA: 0x002E07B0 File Offset: 0x002DE9B0
		public void SetFloatUnscaledDelta(string parameter, float value = 0f, float deltaSpeed = 60f)
		{
			float num = this.Animator.GetFloat(parameter);
			if (deltaSpeed >= 60f)
			{
				num = value;
			}
			else
			{
				num = FLogicMethods.FLerp(num, value, Time.unscaledDeltaTime * deltaSpeed, 0.01f);
			}
			this.Animator.SetFloat(parameter, num);
		}

		// Token: 0x06008283 RID: 33411 RVA: 0x002E07F8 File Offset: 0x002DE9F8
		internal bool IsPlaying(string clip)
		{
			if (this.Animator.IsInTransition(this.Layer))
			{
				if (this.Animator.GetNextAnimatorStateInfo(this.Layer).shortNameHash == base[clip])
				{
					return true;
				}
			}
			else if (this.Animator.GetCurrentAnimatorStateInfo(this.Layer).shortNameHash == base[clip])
			{
				return true;
			}
			return false;
		}

		// Token: 0x04007C0B RID: 31755
		public readonly Animator Animator;

		// Token: 0x04007C0E RID: 31758
		public int Layer;
	}
}
