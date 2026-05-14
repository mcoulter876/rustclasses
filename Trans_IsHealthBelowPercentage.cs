using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E0 RID: 6368
	[Serializable]
	public class Trans_IsHealthBelowPercentage : FSMTransitionBase
	{
		// Token: 0x06009290 RID: 37520 RVA: 0x00342030 File Offset: 0x00340230
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsHealthBelowPercentage", 0))
			{
				global::BaseCombatEntity baseCombatEntity = this.Owner as global::BaseCombatEntity;
				result = (baseCombatEntity != null && baseCombatEntity.healthFraction < this.percentage);
			}
			return result;
		}

		// Token: 0x06009291 RID: 37521 RVA: 0x00342088 File Offset: 0x00340288
		public override string GetName()
		{
			return string.Format("{0} <{1}%", base.GetName(), this.percentage * 100f);
		}

		// Token: 0x04008C3A RID: 35898
		[SerializeField]
		public float percentage = 0.25f;
	}
}
