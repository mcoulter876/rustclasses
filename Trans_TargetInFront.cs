using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DA RID: 6362
	[Serializable]
	public class Trans_TargetInFront : FSMTransitionBase
	{
		// Token: 0x06009281 RID: 37505 RVA: 0x00341CBC File Offset: 0x0033FEBC
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetInFront", 0))
			{
				Vector3 a;
				if (!base.Senses.FindTargetPosition(out a))
				{
					result = false;
				}
				else
				{
					Vector3 to = a - this.Owner.transform.position;
					result = (Vector3.Angle(this.Owner.transform.forward, to) < this.Angle);
				}
			}
			return result;
		}

		// Token: 0x06009282 RID: 37506 RVA: 0x00341D3C File Offset: 0x0033FF3C
		public override string GetName()
		{
			return string.Format("{0} {1}{2}°", base.GetName(), this.Inverted ? ">=" : "<", this.Angle);
		}

		// Token: 0x04008C35 RID: 35893
		[SerializeField]
		public float Angle = 90f;
	}
}
