using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185D RID: 6237
	[Serializable]
	internal class Trans_TooFarFromWater : FSMTransitionBase
	{
		// Token: 0x06009053 RID: 36947 RVA: 0x0033402C File Offset: 0x0033222C
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TooFarFromWater", 0))
			{
				result = (global::TerrainTexturing.Instance.GetCoarseDistanceToShore(this.Owner.transform.position) < -this.maxDistance);
			}
			return result;
		}

		// Token: 0x04008A65 RID: 35429
		public float maxDistance = 20f;
	}
}
