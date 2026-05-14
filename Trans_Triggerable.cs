using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D5 RID: 6357
	public class Trans_Triggerable : FSMTransitionBase
	{
		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600926E RID: 37486 RVA: 0x003419F8 File Offset: 0x0033FBF8
		// (set) Token: 0x0600926F RID: 37487 RVA: 0x00341A00 File Offset: 0x0033FC00
		private protected bool Triggered { protected get; private set; }

		// Token: 0x06009270 RID: 37488 RVA: 0x00341A0C File Offset: 0x0033FC0C
		public void Trigger()
		{
			this.Triggered = true;
		}

		// Token: 0x06009271 RID: 37489 RVA: 0x00341A18 File Offset: 0x0033FC18
		public override void OnStateEnter()
		{
			this.Triggered = false;
		}

		// Token: 0x06009272 RID: 37490 RVA: 0x00341A24 File Offset: 0x0033FC24
		public override void OnStateExit()
		{
			this.Triggered = false;
		}

		// Token: 0x06009273 RID: 37491 RVA: 0x00341A30 File Offset: 0x0033FC30
		protected override bool EvaluateInternal()
		{
			bool triggered;
			using (TimeWarning.New("Trans_Triggerable", 0))
			{
				triggered = this.Triggered;
			}
			return triggered;
		}
	}
}
