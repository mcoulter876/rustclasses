using System;
using UnityEngine;

// Token: 0x02001316 RID: 4886
public class SetParameterCurveAnimatorBehaviour : StateMachineBehaviour
{
	// Token: 0x06007149 RID: 29001 RVA: 0x0028096C File Offset: 0x0027EB6C
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateUpdate(animator, stateInfo, layerIndex);
		animator.SetFloat(this.FloatParameterName, this.ParameterCurve.Evaluate(stateInfo.normalizedTime));
	}

	// Token: 0x040069F8 RID: 27128
	public string FloatParameterName;

	// Token: 0x040069F9 RID: 27129
	public AnimationCurve ParameterCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
}
