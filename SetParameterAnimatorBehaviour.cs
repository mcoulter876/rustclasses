using System;
using UnityEngine;
using UnityEngine.Animations;

// Token: 0x02001313 RID: 4883
public class SetParameterAnimatorBehaviour : StateMachineBehaviour
{
	// Token: 0x06007144 RID: 28996 RVA: 0x0028086C File Offset: 0x0027EA6C
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		if (this.SetParameterTiming != global::SetParameterAnimatorBehaviour.Timing.OnStateEnter)
		{
			return;
		}
		this.SetParameter(animator);
	}

	// Token: 0x06007145 RID: 28997 RVA: 0x00280888 File Offset: 0x0027EA88
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
	{
		base.OnStateExit(animator, stateInfo, layerIndex, controller);
		if (this.SetParameterTiming != global::SetParameterAnimatorBehaviour.Timing.OnStateExit)
		{
			return;
		}
		this.SetParameter(animator);
	}

	// Token: 0x06007146 RID: 28998 RVA: 0x002808A8 File Offset: 0x0027EAA8
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateUpdate(animator, stateInfo, layerIndex);
		if (this.SetParameterTiming != global::SetParameterAnimatorBehaviour.Timing.PassThreshold)
		{
			return;
		}
		if (stateInfo.normalizedTime > this.ThresholdTiming && this.lastNormalisedTime < this.ThresholdTiming)
		{
			this.SetParameter(animator);
		}
		this.lastNormalisedTime = stateInfo.normalizedTime;
	}

	// Token: 0x06007147 RID: 28999 RVA: 0x002808FC File Offset: 0x0027EAFC
	private void SetParameter(Animator animator)
	{
		switch (this.ParameterType)
		{
		case global::SetParameterAnimatorBehaviour.ParamType.Float:
			animator.SetFloat(this.ParameterName, this.FloatValue);
			return;
		case global::SetParameterAnimatorBehaviour.ParamType.Bool:
			animator.SetBool(this.ParameterName, this.BoolValue);
			return;
		case global::SetParameterAnimatorBehaviour.ParamType.Int:
			animator.SetInteger(this.ParameterName, this.IntValue);
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x040069E8 RID: 27112
	public string ParameterName;

	// Token: 0x040069E9 RID: 27113
	public global::SetParameterAnimatorBehaviour.ParamType ParameterType;

	// Token: 0x040069EA RID: 27114
	public float FloatValue;

	// Token: 0x040069EB RID: 27115
	public bool BoolValue;

	// Token: 0x040069EC RID: 27116
	public int IntValue;

	// Token: 0x040069ED RID: 27117
	public global::SetParameterAnimatorBehaviour.Timing SetParameterTiming;

	// Token: 0x040069EE RID: 27118
	[Tooltip("Normalised time of animation")]
	[Range(0f, 1f)]
	public float ThresholdTiming;

	// Token: 0x040069EF RID: 27119
	private float lastNormalisedTime;

	// Token: 0x02001314 RID: 4884
	public enum ParamType
	{
		// Token: 0x040069F1 RID: 27121
		Float,
		// Token: 0x040069F2 RID: 27122
		Bool,
		// Token: 0x040069F3 RID: 27123
		Int
	}

	// Token: 0x02001315 RID: 4885
	public enum Timing
	{
		// Token: 0x040069F5 RID: 27125
		OnStateEnter,
		// Token: 0x040069F6 RID: 27126
		OnStateExit,
		// Token: 0x040069F7 RID: 27127
		PassThreshold
	}
}
