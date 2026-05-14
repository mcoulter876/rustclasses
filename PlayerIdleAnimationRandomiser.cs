using System;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class PlayerIdleAnimationRandomiser : StateMachineBehaviour
{
	// Token: 0x04000152 RID: 338
	public int MaxValue = 3;

	// Token: 0x04000153 RID: 339
	public static int Param_Random = Animator.StringToHash("Random Idle");

	// Token: 0x04000154 RID: 340
	private TimeSince lastRandomisation;
}
