using System;
using UnityEngine;

// Token: 0x02000558 RID: 1368
public class TriggerResetter : StateMachineBehaviour
{
	// Token: 0x06003E2C RID: 15916 RVA: 0x0017A754 File Offset: 0x00178954
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		foreach (AnimatorControllerParameter animatorControllerParameter in animator.parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger && animatorControllerParameter.name == this.triggerName)
			{
				animator.ResetTrigger(animatorControllerParameter.name);
			}
		}
	}

	// Token: 0x040028F0 RID: 10480
	public string triggerName;
}
