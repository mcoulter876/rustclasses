using System;
using UnityEngine;

// Token: 0x02000555 RID: 1365
public class HorseIdleMultiConditionCrossfade : StateMachineBehaviour
{
	// Token: 0x040028E8 RID: 10472
	public string TargetState = "breathe";

	// Token: 0x040028E9 RID: 10473
	public float NormalizedTransitionDuration = 0.1f;

	// Token: 0x02000556 RID: 1366
	[Serializable]
	public struct Condition
	{
		// Token: 0x040028EA RID: 10474
		public int FloatParameter;

		// Token: 0x040028EB RID: 10475
		public global::HorseIdleMultiConditionCrossfade.Condition.CondtionOperator Operator;

		// Token: 0x040028EC RID: 10476
		public float Value;

		// Token: 0x02000557 RID: 1367
		public enum CondtionOperator
		{
			// Token: 0x040028EE RID: 10478
			GreaterThan,
			// Token: 0x040028EF RID: 10479
			LessThan
		}
	}
}
