using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E9 RID: 6377
	[Serializable]
	public class Trans_IsInWater_Slow : FSMSlowTransitionBase
	{
		// Token: 0x060092A8 RID: 37544 RVA: 0x00342538 File Offset: 0x00340738
		protected override bool EvaluateAtInterval()
		{
			bool result;
			using (TimeWarning.New("Trans_IsInWater_Slow", 0))
			{
				if (base.Agent.canSwim)
				{
					result = base.Agent.IsSwimming;
				}
				else
				{
					result = (global::WaterLevel.GetWaterDepth(this.Owner.transform.position, false, false, null) >= 0.3f);
				}
			}
			return result;
		}
	}
}
