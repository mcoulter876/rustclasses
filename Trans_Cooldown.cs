using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D4 RID: 6356
	[Serializable]
	public class Trans_Cooldown : FSMTransitionBase
	{
		// Token: 0x0600926A RID: 37482 RVA: 0x00341944 File Offset: 0x0033FB44
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			base.OnTransitionTaken(from, to);
			this.lastTakenTime = new double?(Time.timeAsDouble);
		}

		// Token: 0x0600926B RID: 37483 RVA: 0x00341960 File Offset: 0x0033FB60
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_Cooldown", 0))
			{
				result = (this.lastTakenTime == null || Time.timeAsDouble - this.lastTakenTime.Value >= (double)this.cooldown);
			}
			return result;
		}

		// Token: 0x0600926C RID: 37484 RVA: 0x003419C4 File Offset: 0x0033FBC4
		public override string GetName()
		{
			return string.Format("{0} {1}s", base.GetName(), this.cooldown);
		}

		// Token: 0x04008C2B RID: 35883
		[SerializeField]
		public float cooldown = 20f;

		// Token: 0x04008C2C RID: 35884
		private double? lastTakenTime;
	}
}
