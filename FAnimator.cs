using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x0200168C RID: 5772
	public class FAnimator
	{
		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06008284 RID: 33412 RVA: 0x002E0864 File Offset: 0x002DEA64
		// (set) Token: 0x06008285 RID: 33413 RVA: 0x002E086C File Offset: 0x002DEA6C
		public string CurrentAnimation { get; private set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06008286 RID: 33414 RVA: 0x002E0878 File Offset: 0x002DEA78
		// (set) Token: 0x06008287 RID: 33415 RVA: 0x002E0880 File Offset: 0x002DEA80
		public string PreviousAnimation { get; private set; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06008288 RID: 33416 RVA: 0x002E088C File Offset: 0x002DEA8C
		// (set) Token: 0x06008289 RID: 33417 RVA: 0x002E0894 File Offset: 0x002DEA94
		public int Layer { get; private set; }

		// Token: 0x0600828A RID: 33418 RVA: 0x002E08A0 File Offset: 0x002DEAA0
		public FAnimator(Animator animator, int layer = 0)
		{
			this.Animator = animator;
			this.CurrentAnimation = "";
			this.PreviousAnimation = "";
			this.Layer = layer;
		}

		// Token: 0x0600828B RID: 33419 RVA: 0x002E08CC File Offset: 0x002DEACC
		public bool ContainsClip(string clipName, bool exactClipName = false)
		{
			if (!this.Animator)
			{
				Debug.LogError("No animator!");
				return false;
			}
			string a = "";
			if (!exactClipName)
			{
				if (this.Animator.StateExists(clipName, this.Layer))
				{
					a = clipName;
				}
				else if (this.Animator.StateExists(clipName.CapitalizeFirstLetter(), 0))
				{
					a = clipName.CapitalizeFirstLetter();
				}
				else if (this.Animator.StateExists(clipName.ToLower(), this.Layer))
				{
					a = clipName.ToLower();
				}
				else if (this.Animator.StateExists(clipName.ToUpper(), this.Layer))
				{
					a = clipName.ToUpper();
				}
			}
			else if (this.Animator.StateExists(clipName, this.Layer))
			{
				a = clipName;
			}
			if (a == "")
			{
				Debug.LogWarning("Clip with name " + clipName + " not exists in animator from game object " + this.Animator.gameObject.name);
				return false;
			}
			return true;
		}

		// Token: 0x0600828C RID: 33420 RVA: 0x002E09C0 File Offset: 0x002DEBC0
		public void CrossFadeInFixedTime(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			this.RefreshClipMemory(clip);
			if (startOver)
			{
				this.Animator.CrossFadeInFixedTime(clip, transitionTime, this.Layer, timeOffset);
				return;
			}
			if (!this.IsPlaying(clip))
			{
				this.Animator.CrossFadeInFixedTime(clip, transitionTime, this.Layer, timeOffset);
			}
		}

		// Token: 0x0600828D RID: 33421 RVA: 0x002E0A00 File Offset: 0x002DEC00
		public void CrossFade(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			this.RefreshClipMemory(clip);
			if (startOver)
			{
				this.Animator.CrossFade(clip, transitionTime, this.Layer, timeOffset);
				return;
			}
			if (!this.IsPlaying(clip))
			{
				this.Animator.CrossFade(clip, transitionTime, this.Layer, timeOffset);
			}
		}

		// Token: 0x0600828E RID: 33422 RVA: 0x002E0A40 File Offset: 0x002DEC40
		private void RefreshClipMemory(string name)
		{
			if (name != this.CurrentAnimation)
			{
				this.PreviousAnimation = this.CurrentAnimation;
				this.CurrentAnimation = name;
			}
		}

		// Token: 0x0600828F RID: 33423 RVA: 0x002E0A64 File Offset: 0x002DEC64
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

		// Token: 0x06008290 RID: 33424 RVA: 0x002E0AAC File Offset: 0x002DECAC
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

		// Token: 0x06008291 RID: 33425 RVA: 0x002E0AF4 File Offset: 0x002DECF4
		internal bool IsPlaying(string clip)
		{
			if (this.Animator.IsInTransition(this.Layer))
			{
				if (this.Animator.GetNextAnimatorStateInfo(this.Layer).shortNameHash == Animator.StringToHash(clip))
				{
					return true;
				}
			}
			else if (this.Animator.GetCurrentAnimatorStateInfo(this.Layer).shortNameHash == Animator.StringToHash(clip))
			{
				return true;
			}
			return false;
		}

		// Token: 0x04007C0F RID: 31759
		public readonly Animator Animator;
	}
}
