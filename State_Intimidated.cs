using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B5 RID: 6325
	[Serializable]
	public class State_Intimidated : State_PlayAnimationRM
	{
		// Token: 0x060091C7 RID: 37319 RVA: 0x0033EBA0 File Offset: 0x0033CDA0
		public override EFSMStateStatus OnStateEnter()
		{
			this.FaceTarget = true;
			Vector3 b;
			if (base.Senses.FindTargetPosition(out b) && Vector3.Dot(this.Owner.transform.forward, (this.Owner.transform.position - b).normalized) > State_Intimidated.facingAwayDotThreshold)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateEnter();
		}

		// Token: 0x04008BBE RID: 35774
		private static readonly float facingAwayDotThreshold = Mathf.Cos(1.5707964f);
	}
}
