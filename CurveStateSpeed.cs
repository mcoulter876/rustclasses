using System;
using UnityEngine;
using UnityEngine.Animations;

// Token: 0x0200060F RID: 1551
public class CurveStateSpeed : StateMachineBehaviour
{
	// Token: 0x06004031 RID: 16433 RVA: 0x00184EF0 File Offset: 0x001830F0
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
	{
		base.OnStateUpdate(animator, stateInfo, layerIndex, controller);
		float speed = 1f;
		if (!animator.IsInTransition(layerIndex))
		{
			speed = this.SpeedCurve.Evaluate(stateInfo.normalizedTime);
		}
		animator.speed = speed;
	}

	// Token: 0x06004032 RID: 16434 RVA: 0x00184F34 File Offset: 0x00183134
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateExit(animator, stateInfo, layerIndex);
		animator.speed = 1f;
	}

	// Token: 0x04002CAC RID: 11436
	public AnimationCurve SpeedCurve = AnimationCurve.Constant(0f, 1f, 1f);
}
