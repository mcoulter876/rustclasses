using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018CB RID: 6347
	[Serializable]
	public class State_PlayRandomAnimation : State_PlayAnimationBase
	{
		// Token: 0x0600923C RID: 37436 RVA: 0x00341220 File Offset: 0x0033F420
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.animations.GetRandom<AnimationClip>());
			return result;
		}

		// Token: 0x04008C1C RID: 35868
		[SerializeField]
		public AnimationClip[] animations;
	}
}
