using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D9 RID: 6361
	[Serializable]
	public class Trans_TargetInRange : FSMTransitionBase
	{
		// Token: 0x0600927E RID: 37502 RVA: 0x00341BA8 File Offset: 0x0033FDA8
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetInRange", 0))
			{
				global::BaseEntity baseEntity;
				if (!base.Senses.FindTarget(out baseEntity))
				{
					result = false;
				}
				else
				{
					Vector3 a = baseEntity.transform.position;
					global::BasePlayer basePlayer;
					if (this.TimeToPredict > 0f && baseEntity.ToNonNpcPlayer(out basePlayer))
					{
						Vector3 vector = basePlayer.inferedVelocity;
						vector = Vector3.ProjectOnPlane(vector, this.Owner.transform.right);
						a += vector * this.TimeToPredict;
					}
					result = (Vector3.Distance(a, this.Owner.transform.position) <= this.Range);
				}
			}
			return result;
		}

		// Token: 0x0600927F RID: 37503 RVA: 0x00341C74 File Offset: 0x0033FE74
		public override string GetName()
		{
			return string.Format("{0} {1}{2}m", base.GetName(), this.Inverted ? ">=" : "<", this.Range);
		}

		// Token: 0x04008C33 RID: 35891
		[SerializeField]
		public float Range = 4f;

		// Token: 0x04008C34 RID: 35892
		[SerializeField]
		public float TimeToPredict;
	}
}
