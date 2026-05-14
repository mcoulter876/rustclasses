using System;
using UnityEngine;

// Token: 0x02000695 RID: 1685
public class TriggerMovement : global::TriggerBase, IClientComponent
{
	// Token: 0x04002ED4 RID: 11988
	[Tooltip("If set, the entering object must have line of sight to this transform to be added, note this is only checked on entry")]
	public Transform losEyes;

	// Token: 0x04002ED5 RID: 11989
	public global::BaseEntity.MovementModify movementModify;
}
