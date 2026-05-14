using System;
using UnityEngine;

// Token: 0x02000559 RID: 1369
public class WeightedAnimationRandomiser : StateMachineBehaviour
{
	// Token: 0x040028F1 RID: 10481
	public int LoopRangeMin = 3;

	// Token: 0x040028F2 RID: 10482
	public int LoopRangeMax = 5;

	// Token: 0x040028F3 RID: 10483
	public float NormalizedTransitionDuration;

	// Token: 0x040028F4 RID: 10484
	public global::WeightedAnimationRandomiser.IdleChance[] IdleTransitions = new global::WeightedAnimationRandomiser.IdleChance[0];

	// Token: 0x040028F5 RID: 10485
	public bool AllowRepeats;

	// Token: 0x0200055A RID: 1370
	[Serializable]
	public struct IdleChance
	{
		// Token: 0x040028F6 RID: 10486
		public string StateName;

		// Token: 0x040028F7 RID: 10487
		[Range(0f, 100f)]
		public int Chance;
	}
}
