using System;
using UnityEngine;

// Token: 0x020012F2 RID: 4850
public class AlternateAttack : StateMachineBehaviour
{
	// Token: 0x0600710A RID: 28938 RVA: 0x0027FC40 File Offset: 0x0027DE40
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.random)
		{
			string stateName = this.targetTransitions[UnityEngine.Random.Range(0, this.targetTransitions.Length)];
			animator.Play(stateName, layerIndex, 0f);
			return;
		}
		int integer = animator.GetInteger("lastAttack");
		string stateName2 = this.targetTransitions[integer % this.targetTransitions.Length];
		animator.Play(stateName2, layerIndex, 0f);
		if (!this.dontIncrement)
		{
			animator.SetInteger("lastAttack", integer + 1);
		}
	}

	// Token: 0x04006959 RID: 26969
	public bool random;

	// Token: 0x0400695A RID: 26970
	public bool dontIncrement;

	// Token: 0x0400695B RID: 26971
	public string[] targetTransitions;
}
