using System;
using UnityEngine;

// Token: 0x020007FB RID: 2043
public class EntityFlag_Animator : global::EntityFlag_Toggle
{
	// Token: 0x04003463 RID: 13411
	public Animator TargetAnimator;

	// Token: 0x04003464 RID: 13412
	public string ParamName = string.Empty;

	// Token: 0x04003465 RID: 13413
	public global::EntityFlag_Animator.AnimatorMode AnimationMode;

	// Token: 0x04003466 RID: 13414
	public float FloatOnState;

	// Token: 0x04003467 RID: 13415
	public float FloatOffState;

	// Token: 0x04003468 RID: 13416
	public int IntegerOnState;

	// Token: 0x04003469 RID: 13417
	public int IntegerOffState;

	// Token: 0x020007FC RID: 2044
	public enum AnimatorMode
	{
		// Token: 0x0400346B RID: 13419
		Bool,
		// Token: 0x0400346C RID: 13420
		Float,
		// Token: 0x0400346D RID: 13421
		Trigger,
		// Token: 0x0400346E RID: 13422
		Integer
	}
}
