using System;
using Facepunch;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A7 RID: 6311
	public class Trans_Triggerable_HitInfo : Trans_Triggerable
	{
		// Token: 0x0600919C RID: 37276 RVA: 0x0033DA04 File Offset: 0x0033BC04
		public virtual void Trigger(global::HitInfo hitInfo)
		{
			if (this.HitInfo != null)
			{
				Pool.Free<global::HitInfo>(ref this.HitInfo);
			}
			this.HitInfo = Pool.Get<global::HitInfo>();
			this.HitInfo.CopyFrom(hitInfo);
			base.Trigger();
		}

		// Token: 0x0600919D RID: 37277 RVA: 0x0033DA38 File Offset: 0x0033BC38
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			if (base.Triggered)
			{
				IParametrized<global::HitInfo> parametrized = to as IParametrized<global::HitInfo>;
				if (parametrized != null)
				{
					parametrized.SetParameter(this.HitInfo);
				}
			}
			if (this.HitInfo != null)
			{
				Pool.Free<global::HitInfo>(ref this.HitInfo);
			}
		}

		// Token: 0x04008B95 RID: 35733
		private global::HitInfo HitInfo;
	}
}
