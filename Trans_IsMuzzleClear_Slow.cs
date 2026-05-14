using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001880 RID: 6272
	public class Trans_IsMuzzleClear_Slow : FSMSlowTransitionBase
	{
		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060090EC RID: 37100 RVA: 0x00337788 File Offset: 0x00335988
		private NpcShootingComponent ShootingComponent
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shootingComponent) == null)
				{
					result = (this._shootingComponent = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x060090ED RID: 37101 RVA: 0x003377B4 File Offset: 0x003359B4
		protected override bool EvaluateAtInterval()
		{
			bool result;
			using (TimeWarning.New("Trans_IsMuzzleClear_Slow", 0))
			{
				global::BaseEntity entity;
				Vector3 vector;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!base.Senses.FindLKP(entity, out vector, false, false, true))
				{
					result = false;
				}
				else
				{
					Vector3 muzzleEstimatedPositionOnServer = this.ShootingComponent.GetMuzzleEstimatedPositionOnServer(vector, false);
					Vector3 entityPointToShootAt = NpcShootingComponent.GetEntityPointToShootAt(entity, vector);
					result = this.ShootingComponent.CanShootFromAt(muzzleEstimatedPositionOnServer, entityPointToShootAt, "muzzle clear");
				}
			}
			return result;
		}

		// Token: 0x04008ACD RID: 35533
		private NpcShootingComponent _shootingComponent;
	}
}
