using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018CA RID: 6346
	[Serializable]
	public class State_PlayAnimationRM : State_PlayAnimationBase
	{
		// Token: 0x06009239 RID: 37433 RVA: 0x003411F0 File Offset: 0x0033F3F0
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.GetAnimation());
			return result;
		}

		// Token: 0x0600923A RID: 37434 RVA: 0x00341210 File Offset: 0x0033F410
		protected virtual global::RootMotionData GetAnimation()
		{
			return this.Animation;
		}

		// Token: 0x04008C1B RID: 35867
		[SerializeField]
		public global::RootMotionData Animation;
	}
}
