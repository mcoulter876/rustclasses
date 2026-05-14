using System;
using Rust;
using UnityEngine;

// Token: 0x020007E0 RID: 2016
public class AnimatedBuildingBlock : global::StabilityEntity
{
	// Token: 0x060047A6 RID: 18342 RVA: 0x001A75A0 File Offset: 0x001A57A0
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.UpdateAnimationParameters(true);
		}
	}

	// Token: 0x060047A7 RID: 18343 RVA: 0x001A75B8 File Offset: 0x001A57B8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.UpdateAnimationParameters(true);
	}

	// Token: 0x060047A8 RID: 18344 RVA: 0x001A75C8 File Offset: 0x001A57C8
	public override bool ShouldAlwaysBlockNoClipChecks()
	{
		return true;
	}

	// Token: 0x060047A9 RID: 18345 RVA: 0x001A75CC File Offset: 0x001A57CC
	public override bool ShouldUseCastNoClipChecks()
	{
		return this.isAnimating || Time.time - this.lastAnimationStateChange <= 10f;
	}

	// Token: 0x060047AA RID: 18346 RVA: 0x001A75F0 File Offset: 0x001A57F0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		this.UpdateAnimationParameters(false);
	}

	// Token: 0x060047AB RID: 18347 RVA: 0x001A7604 File Offset: 0x001A5804
	protected virtual void ApplySubAnimationParameters(bool init, Animator toAnimator)
	{
	}

	// Token: 0x060047AC RID: 18348 RVA: 0x001A7608 File Offset: 0x001A5808
	protected void UpdateAnimationParameters(bool init)
	{
		if (!this.model)
		{
			return;
		}
		if (!this.model.animator)
		{
			return;
		}
		if (!this.model.animator.isInitialized)
		{
			return;
		}
		bool flag = this.animatorNeedsInitializing || this.animatorIsOpen != base.IsOpen() || (init && this.isAnimating);
		bool flag2 = this.animatorNeedsInitializing || init;
		this.lastAnimationStateChange = this.GetNetworkTime();
		if (flag)
		{
			this.isAnimating = true;
			this.model.animator.enabled = true;
			this.model.animator.SetBool(global::AnimatedBuildingBlock.Open, this.animatorIsOpen = base.IsOpen());
			this.ApplySubAnimationParameters(init, this.model.animator);
			if (flag2)
			{
				this.model.animator.fireEvents = false;
				if (this.model.animator.isActiveAndEnabled)
				{
					this.model.animator.Update(0f);
					this.model.animator.Update(20f);
				}
				this.PutAnimatorToSleep();
				this.isAnimating = false;
			}
			else
			{
				this.model.animator.fireEvents = base.isClient;
				if (base.isServer)
				{
					base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
				}
			}
		}
		else if (flag2)
		{
			this.PutAnimatorToSleep();
		}
		this.animatorNeedsInitializing = false;
	}

	// Token: 0x060047AD RID: 18349 RVA: 0x001A7774 File Offset: 0x001A5974
	protected virtual void OnAnimatorFinished()
	{
		if (!this.isAnimating)
		{
			this.PutAnimatorToSleep();
		}
		this.isAnimating = false;
	}

	// Token: 0x060047AE RID: 18350 RVA: 0x001A778C File Offset: 0x001A598C
	private void PutAnimatorToSleep()
	{
		if (!this.model || !this.model.animator)
		{
			Debug.LogWarning(base.transform.GetRecursiveName("") + " has missing model/animator", base.gameObject);
			return;
		}
		this.model.animator.enabled = false;
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		}
		this.OnAnimatorDisabled();
	}

	// Token: 0x060047AF RID: 18351 RVA: 0x001A780C File Offset: 0x001A5A0C
	protected virtual void OnAnimatorDisabled()
	{
	}

	// Token: 0x0400341B RID: 13339
	private bool animatorNeedsInitializing = true;

	// Token: 0x0400341C RID: 13340
	private bool animatorIsOpen = true;

	// Token: 0x0400341D RID: 13341
	[HideInInspector]
	public bool isAnimating;

	// Token: 0x0400341E RID: 13342
	[HideInInspector]
	public float lastAnimationStateChange;

	// Token: 0x0400341F RID: 13343
	private static readonly int Open = Animator.StringToHash("open");
}
