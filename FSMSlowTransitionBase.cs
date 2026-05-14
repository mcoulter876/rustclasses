using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DD RID: 6365
	public abstract class FSMSlowTransitionBase : FSMTransitionBase
	{
		// Token: 0x06009289 RID: 37513 RVA: 0x00341EFC File Offset: 0x003400FC
		protected sealed override bool EvaluateInternal()
		{
			double timeAsDouble = Time.timeAsDouble;
			if (this.lastEvalTime == null || timeAsDouble - this.lastEvalTime.Value > this.cacheLifeTime)
			{
				this.cachedEvalResult = this.EvaluateAtInterval();
				this.lastEvalTime = new double?(timeAsDouble);
			}
			return this.cachedEvalResult;
		}

		// Token: 0x0600928A RID: 37514
		protected abstract bool EvaluateAtInterval();

		// Token: 0x04008C37 RID: 35895
		private bool cachedEvalResult;

		// Token: 0x04008C38 RID: 35896
		private double? lastEvalTime;

		// Token: 0x04008C39 RID: 35897
		private double cacheLifeTime = 1.0;
	}
}
