using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E2 RID: 6370
	[Serializable]
	public class Trans_InitialAlliesNotFighting : FSMTransitionBase
	{
		// Token: 0x06009295 RID: 37525 RVA: 0x00342114 File Offset: 0x00340314
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_InitialAlliesNotFighting", 0))
			{
				using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
				{
					base.Senses.GetInitialAllies(pooledList);
					foreach (global::BaseEntity baseEntity in pooledList)
					{
						global::BaseEntity baseEntity2;
						if (!baseEntity.GetComponent<SenseComponent>().FindTarget(out baseEntity2))
						{
							global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
							if (baseCombatEntity == null || baseCombatEntity.healthFraction >= this.MinAllyHealthFraction)
							{
								return true;
							}
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x04008C3B RID: 35899
		[SerializeField]
		public float MinAllyHealthFraction = 0.3f;
	}
}
