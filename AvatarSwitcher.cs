using System;
using UnityEngine;

// Token: 0x0200060A RID: 1546
public class AvatarSwitcher : StateMachineBehaviour
{
	// Token: 0x0600402B RID: 16427 RVA: 0x00184DF8 File Offset: 0x00182FF8
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		if (this.ToApply != null)
		{
			animator.avatar = this.ToApply;
			animator.Play(stateInfo.shortNameHash, layerIndex);
		}
	}

	// Token: 0x04002C9B RID: 11419
	public Avatar ToApply;
}
