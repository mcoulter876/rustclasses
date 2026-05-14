using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D3 RID: 6355
	[Serializable]
	public class Trans_RandomChance : FSMTransitionBase
	{
		// Token: 0x06009266 RID: 37478 RVA: 0x003418CC File Offset: 0x0033FACC
		public override void OnStateEnter()
		{
			this.Triggered = (UnityEngine.Random.value <= this.Chance);
		}

		// Token: 0x06009267 RID: 37479 RVA: 0x003418E4 File Offset: 0x0033FAE4
		public override void OnStateExit()
		{
			this.Triggered = false;
		}

		// Token: 0x06009268 RID: 37480 RVA: 0x003418F0 File Offset: 0x0033FAF0
		protected override bool EvaluateInternal()
		{
			bool triggered;
			using (TimeWarning.New("Trans_RandomChance", 0))
			{
				triggered = this.Triggered;
			}
			return triggered;
		}

		// Token: 0x04008C29 RID: 35881
		[SerializeField]
		public float Chance = 0.5f;

		// Token: 0x04008C2A RID: 35882
		private bool Triggered;
	}
}
