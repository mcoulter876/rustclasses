using System;
using UnityEngine;

// Token: 0x020003D4 RID: 980
public class AnimationFlagHandler : MonoBehaviour
{
	// Token: 0x0600364B RID: 13899 RVA: 0x00157888 File Offset: 0x00155A88
	public void SetBoolTrue(string name)
	{
		this.animator.SetBool(name, true);
		this.TryForceAnimation();
	}

	// Token: 0x0600364C RID: 13900 RVA: 0x001578A0 File Offset: 0x00155AA0
	public void SetBoolFalse(string name)
	{
		this.animator.SetBool(name, false);
		this.TryForceAnimation();
	}

	// Token: 0x0600364D RID: 13901 RVA: 0x001578B8 File Offset: 0x00155AB8
	private void TryForceAnimation()
	{
		if (!this.forceUpdateIfDisabled)
		{
			return;
		}
		if (!this.animator.isActiveAndEnabled)
		{
			this.animator.enabled = true;
			this.animator.Update(10f);
			SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(this.DisableAnimator), 2f);
		}
	}

	// Token: 0x0600364E RID: 13902 RVA: 0x00157914 File Offset: 0x00155B14
	private void DisableAnimator()
	{
		if (this.animator == null)
		{
			return;
		}
		if (true)
		{
			this.animator.enabled = false;
		}
	}

	// Token: 0x040021C5 RID: 8645
	public Animator animator;

	// Token: 0x040021C6 RID: 8646
	public bool forceUpdateIfDisabled;
}
