using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185E RID: 6238
	[Serializable]
	internal class Trans_IsTargetTooFarFromWater : FSMTransitionBase
	{
		// Token: 0x06009055 RID: 36949 RVA: 0x0033409C File Offset: 0x0033229C
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetTooFarFromWater", 0))
			{
				Vector3 pos;
				if (!base.Senses.FindTargetPosition(out pos))
				{
					result = false;
				}
				else
				{
					result = (global::TerrainTexturing.Instance.GetCoarseDistanceToShore(pos) < -this.maxDistance);
				}
			}
			return result;
		}

		// Token: 0x04008A66 RID: 35430
		public float maxDistance = 30f;
	}
}
