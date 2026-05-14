using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D2 RID: 6354
	public class Trans_Lambda : FSMTransitionBase
	{
		// Token: 0x06009264 RID: 37476 RVA: 0x00341860 File Offset: 0x0033FA60
		public Trans_Lambda(Func<global::BaseEntity, bool> evaluateFunc)
		{
			this.EvaluateFunc = evaluateFunc;
		}

		// Token: 0x06009265 RID: 37477 RVA: 0x00341870 File Offset: 0x0033FA70
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_Lambda", 0))
			{
				if (this.Owner == null)
				{
					result = false;
				}
				else
				{
					result = this.EvaluateFunc(this.Owner);
				}
			}
			return result;
		}

		// Token: 0x04008C28 RID: 35880
		private Func<global::BaseEntity, bool> EvaluateFunc;
	}
}
