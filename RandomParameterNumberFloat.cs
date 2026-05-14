using System;
using UnityEngine;

// Token: 0x0200130F RID: 4879
public class RandomParameterNumberFloat : StateMachineBehaviour
{
	// Token: 0x06007140 RID: 28992 RVA: 0x00280808 File Offset: 0x0027EA08
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (string.IsNullOrEmpty(this.parameterName))
		{
			return;
		}
		animator.SetFloat(this.parameterName, Mathf.Floor(UnityEngine.Random.Range((float)this.min, (float)this.max + 0.5f)));
	}

	// Token: 0x040069D7 RID: 27095
	public string parameterName;

	// Token: 0x040069D8 RID: 27096
	public int min;

	// Token: 0x040069D9 RID: 27097
	public int max;
}
