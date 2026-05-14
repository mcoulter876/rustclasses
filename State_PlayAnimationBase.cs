using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C8 RID: 6344
	public abstract class State_PlayAnimationBase : FSMStateBase
	{
		// Token: 0x06009232 RID: 37426 RVA: 0x0034111C File Offset: 0x0033F31C
		public override EFSMStateStatus OnStateEnter()
		{
			Vector3 a;
			if (this.FaceTarget && base.Senses.FindTargetPosition(out a))
			{
				Vector3 forward = a - this.Owner.transform.position;
				forward.y = 0f;
				if (forward.magnitude > 0.001f)
				{
					this.Owner.transform.rotation = Quaternion.LookRotation(forward);
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009233 RID: 37427 RVA: 0x00341190 File Offset: 0x0033F390
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!this.animState.isPlaying)
			{
				return EFSMStateStatus.Success;
			}
			return EFSMStateStatus.None;
		}

		// Token: 0x06009234 RID: 37428 RVA: 0x003411A4 File Offset: 0x0033F3A4
		public override void OnStateExit()
		{
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
		}

		// Token: 0x04008C18 RID: 35864
		[SerializeField]
		public bool FaceTarget;

		// Token: 0x04008C19 RID: 35865
		protected RootMotionPlayer.PlayServerState animState;
	}
}
