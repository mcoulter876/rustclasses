using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001879 RID: 6265
	public class Trans_TargetLkpInRange : FSMTransitionBase
	{
		// Token: 0x060090DB RID: 37083 RVA: 0x003373EC File Offset: 0x003355EC
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetLkpInRange", 0))
			{
				Vector3 b;
				if (!base.Senses.FindTargetLKP(out b, false, this.Predict, true))
				{
					result = false;
				}
				else
				{
					result = (Vector3.Distance(this.Owner.transform.position, b) <= this.Range);
				}
			}
			return result;
		}

		// Token: 0x04008AC7 RID: 35527
		public float Range = 10f;

		// Token: 0x04008AC8 RID: 35528
		public bool Predict;
	}
}
