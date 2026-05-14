using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D7 RID: 6359
	[Serializable]
	public class Trans_ElapsedTime : FSMTransitionBase
	{
		// Token: 0x06009278 RID: 37496 RVA: 0x00341ABC File Offset: 0x0033FCBC
		public override void OnStateEnter()
		{
			this.startTime = Time.timeAsDouble;
		}

		// Token: 0x06009279 RID: 37497 RVA: 0x00341ACC File Offset: 0x0033FCCC
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_ElapsedTime", 0))
			{
				result = (Time.timeAsDouble >= this.startTime + this.Duration);
			}
			return result;
		}

		// Token: 0x0600927A RID: 37498 RVA: 0x00341B1C File Offset: 0x0033FD1C
		public override string GetName()
		{
			return string.Format("{0} {1}s", base.GetName(), this.Duration);
		}

		// Token: 0x04008C2F RID: 35887
		[SerializeField]
		public double Duration = 6.0;

		// Token: 0x04008C30 RID: 35888
		private double startTime;
	}
}
