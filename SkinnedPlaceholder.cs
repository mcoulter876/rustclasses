using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B09 RID: 2825
public class SkinnedPlaceholder : FacepunchBehaviour
{
	// Token: 0x0400441D RID: 17437
	public List<GameObject> SkinnedObjects;

	// Token: 0x0400441E RID: 17438
	public List<GameObject> UnskinnedObjects;

	// Token: 0x0400441F RID: 17439
	public Animator Animator;

	// Token: 0x04004420 RID: 17440
	public string AnimatorInactiveState;

	// Token: 0x04004421 RID: 17441
	public string AnimatorActiveParameter;

	// Token: 0x04004422 RID: 17442
	public float UpdateInterval = 5f;

	// Token: 0x04004423 RID: 17443
	private bool showSkinnedRenderer;

	// Token: 0x04004424 RID: 17444
	private int inactiveStateHash;
}
