using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001855 RID: 6229
	[Serializable]
	public class State_CrocTurn : State_PlayAnimationRM
	{
		// Token: 0x0600902A RID: 36906 RVA: 0x00332EB0 File Offset: 0x003310B0
		public override EFSMStateStatus OnStateEnter()
		{
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 normalized = (a - this.Owner.transform.position).normalized;
			float num = Vector3.SignedAngle(this.Owner.transform.forward, normalized, Vector3.up);
			if (Mathf.Abs(num) > 130f)
			{
				this.Animation = this.turn180;
			}
			else if (num > 0f)
			{
				this.Animation = this.turn90R;
			}
			else
			{
				this.Animation = this.turn90L;
			}
			return base.OnStateEnter();
		}

		// Token: 0x04008A47 RID: 35399
		[SerializeField]
		public global::RootMotionData turn90L;

		// Token: 0x04008A48 RID: 35400
		[SerializeField]
		public global::RootMotionData turn90R;

		// Token: 0x04008A49 RID: 35401
		[SerializeField]
		public global::RootMotionData turn180;
	}
}
