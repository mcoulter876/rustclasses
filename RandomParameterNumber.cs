using System;
using UnityEngine;

// Token: 0x0200130E RID: 4878
public class RandomParameterNumber : StateMachineBehaviour
{
	// Token: 0x0600713E RID: 28990 RVA: 0x00280784 File Offset: 0x0027E984
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		int num = UnityEngine.Random.Range(this.min, this.max);
		int num2 = 0;
		while (this.last == num && this.preventRepetition && num2 < 100)
		{
			num = UnityEngine.Random.Range(this.min, this.max);
			num2++;
		}
		if (this.isFloat)
		{
			animator.SetFloat(this.parameterName, (float)num);
		}
		else
		{
			animator.SetInteger(this.parameterName, num);
		}
		this.last = num;
	}

	// Token: 0x040069D1 RID: 27089
	public string parameterName;

	// Token: 0x040069D2 RID: 27090
	public int min;

	// Token: 0x040069D3 RID: 27091
	public int max;

	// Token: 0x040069D4 RID: 27092
	public bool preventRepetition;

	// Token: 0x040069D5 RID: 27093
	public bool isFloat;

	// Token: 0x040069D6 RID: 27094
	private int last;
}
