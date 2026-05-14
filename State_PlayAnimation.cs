using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C9 RID: 6345
	[Serializable]
	public class State_PlayAnimation : State_PlayAnimationBase
	{
		// Token: 0x06009236 RID: 37430 RVA: 0x003411C0 File Offset: 0x0033F3C0
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
			return result;
		}

		// Token: 0x06009237 RID: 37431 RVA: 0x003411E0 File Offset: 0x0033F3E0
		protected virtual AnimationClip GetAnimation()
		{
			return this.Animation;
		}

		// Token: 0x04008C1A RID: 35866
		[SerializeField]
		public AnimationClip Animation;
	}
}
