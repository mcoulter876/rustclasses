using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001878 RID: 6264
	public class Trans_TargetIsLowHealth : FSMTransitionBase
	{
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060090D8 RID: 37080 RVA: 0x00337274 File Offset: 0x00335474
		private global::WeaponlessShootingComponent WeaponlessShooting
		{
			get
			{
				global::WeaponlessShootingComponent result;
				if ((result = this._weaponlessShooting) == null)
				{
					result = (this._weaponlessShooting = this.Owner.GetComponent<global::WeaponlessShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x060090D9 RID: 37081 RVA: 0x003372A0 File Offset: 0x003354A0
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetIsLowHealth", 0))
			{
				global::BaseEntity baseEntity;
				global::BaseCombatEntity baseCombatEntity;
				if (!base.Senses.FindTarget(out baseEntity))
				{
					result = false;
				}
				else if (!baseEntity.Is(out baseCombatEntity))
				{
					result = false;
				}
				else if (this.requireDamagedByUs)
				{
					bool flag;
					if (baseCombatEntity.healthFraction <= this.maxHealthFraction && this.WeaponlessShooting.LastDamagedEntity.IsValid() && this.WeaponlessShooting.LastDamagedEntity == baseEntity && this.WeaponlessShooting.LastDamagedTime != null)
					{
						double timeAsDouble = Time.timeAsDouble;
						double? num = this.WeaponlessShooting.LastDamagedTime + (double)this.maxTimeSinceDamagedByUs;
						flag = (timeAsDouble <= num.GetValueOrDefault() & num != null);
					}
					else
					{
						flag = false;
					}
					result = flag;
				}
				else
				{
					result = (baseCombatEntity.healthFraction <= this.maxHealthFraction);
				}
			}
			return result;
		}

		// Token: 0x04008AC3 RID: 35523
		public float maxHealthFraction = 0.5f;

		// Token: 0x04008AC4 RID: 35524
		public bool requireDamagedByUs = true;

		// Token: 0x04008AC5 RID: 35525
		public float maxTimeSinceDamagedByUs = 5f;

		// Token: 0x04008AC6 RID: 35526
		private global::WeaponlessShootingComponent _weaponlessShooting;
	}
}
