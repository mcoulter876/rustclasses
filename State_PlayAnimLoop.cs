using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018CC RID: 6348
	[Serializable]
	public class State_PlayAnimLoop : State_PlayAnimationBase
	{
		// Token: 0x0600923E RID: 37438 RVA: 0x0034124C File Offset: 0x0033F44C
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			this.duration = UnityEngine.Random.Range(this.MinDuration, this.MaxDuration);
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Start);
			return result;
		}

		// Token: 0x0600923F RID: 37439 RVA: 0x00341284 File Offset: 0x0033F484
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (this.duration > 0f)
			{
				this.duration -= deltaTime;
				if (this.duration <= 0f)
				{
					base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, false);
					this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Stop);
				}
				else if (!this.animState.isPlaying)
				{
					base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, false);
					this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Loop);
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x04008C1D RID: 35869
		[SerializeField]
		public AnimationClip Start;

		// Token: 0x04008C1E RID: 35870
		[SerializeField]
		public AnimationClip Loop;

		// Token: 0x04008C1F RID: 35871
		[SerializeField]
		public AnimationClip Stop;

		// Token: 0x04008C20 RID: 35872
		[SerializeField]
		public float MinDuration = 7f;

		// Token: 0x04008C21 RID: 35873
		[SerializeField]
		public float MaxDuration = 14f;

		// Token: 0x04008C22 RID: 35874
		private float duration;
	}
}
