using System;
using UnityEngine;

// Token: 0x02000613 RID: 1555
public class ReliableEventSender : StateMachineBehaviour
{
	// Token: 0x04002CC9 RID: 11465
	[Header("State Enter")]
	public string StateEnter;

	// Token: 0x04002CCA RID: 11466
	[Header("Mid State")]
	public string MidStateEvent;

	// Token: 0x04002CCB RID: 11467
	[Range(0f, 1f)]
	public float TargetEventTime;
}
