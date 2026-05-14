using System;
using Facepunch.Flexbox;
using UnityEngine;

// Token: 0x020011DE RID: 4574
public abstract class RevealTransitionBase : global::BaseMonoBehaviour
{
	// Token: 0x04006618 RID: 26136
	public global::RevealTransitionBase.Reveal[] Reveals = Array.Empty<global::RevealTransitionBase.Reveal>();

	// Token: 0x020011DF RID: 4575
	[Serializable]
	public struct Reveal
	{
		// Token: 0x04006619 RID: 26137
		public FlexTransition Transition;

		// Token: 0x0400661A RID: 26138
		[Min(0f)]
		public float Delay;
	}
}
