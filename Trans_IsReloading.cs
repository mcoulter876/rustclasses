using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187E RID: 6270
	public class Trans_IsReloading : FSMTransitionBase
	{
		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060090E5 RID: 37093 RVA: 0x00337640 File Offset: 0x00335840
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x060090E6 RID: 37094 RVA: 0x0033766C File Offset: 0x0033586C
		protected override bool EvaluateInternal()
		{
			bool isReloading;
			using (TimeWarning.New("Trans_IsReloading", 0))
			{
				isReloading = this.Shooting.IsReloading;
			}
			return isReloading;
		}

		// Token: 0x04008ACA RID: 35530
		private NpcShootingComponent _shooting;
	}
}
