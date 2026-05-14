using System;
using UnityEngine;

// Token: 0x02000610 RID: 1552
public class GameObjectToggleState : StateMachineBehaviour
{
	// Token: 0x06004034 RID: 16436 RVA: 0x00184F70 File Offset: 0x00183170
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateUpdate(animator, stateInfo, layerIndex);
		bool flag = this.UseCurve ? (this.CurveRange.Evaluate(stateInfo.normalizedTime) > 0f) : (stateInfo.normalizedTime > this.ValidNormalisedRange.x && stateInfo.normalizedTime < this.ValidNormalisedRange.y);
		global::Model model = animator.gameObject.GetComponent<global::Model>();
		if (model == null)
		{
			model = animator.gameObject.GetComponentInParent<global::Model>();
		}
		if (model != null)
		{
			Transform transform = model.FindBone(this.GameObjectName);
			if (transform != null)
			{
				transform.gameObject.SetActive(flag ? this.TargetState : (!this.TargetState));
			}
		}
	}

	// Token: 0x04002CAD RID: 11437
	public bool UseCurve;

	// Token: 0x04002CAE RID: 11438
	[global::MinMax(0f, 1f)]
	[Tooltip("The normalised range in the animation in which to apply the TargetState")]
	public Vector2 ValidNormalisedRange;

	// Token: 0x04002CAF RID: 11439
	public AnimationCurve CurveRange = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x04002CB0 RID: 11440
	[Tooltip("What state to set the target object to, true = enabled, false = disabled")]
	public bool TargetState;

	// Token: 0x04002CB1 RID: 11441
	[Tooltip("What gameObject to toggle (ensure it's a unique name in the hierarchy)")]
	public string GameObjectName;
}
