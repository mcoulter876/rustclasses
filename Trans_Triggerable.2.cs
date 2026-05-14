using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D6 RID: 6358
	public class Trans_Triggerable<T> : Trans_Triggerable
	{
		// Token: 0x06009275 RID: 37493 RVA: 0x00341A78 File Offset: 0x0033FC78
		public void Trigger(T parameter)
		{
			this.Parameter = parameter;
			base.Trigger();
		}

		// Token: 0x06009276 RID: 37494 RVA: 0x00341A88 File Offset: 0x0033FC88
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			if (base.Triggered)
			{
				IParametrized<T> parametrized = to as IParametrized<T>;
				if (parametrized != null)
				{
					parametrized.SetParameter(this.Parameter);
				}
			}
		}

		// Token: 0x04008C2E RID: 35886
		private T Parameter;
	}
}
