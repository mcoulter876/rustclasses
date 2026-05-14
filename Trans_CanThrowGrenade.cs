using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188D RID: 6285
	[Serializable]
	public class Trans_CanThrowGrenade : FSMSlowTransitionBase
	{
		// Token: 0x0600913E RID: 37182 RVA: 0x0033A208 File Offset: 0x00338408
		protected override bool EvaluateAtInterval()
		{
			this.lastThrowVelocity = null;
			Vector3 destination;
			Vector3 vector;
			if (!State_ThrowGrenade.FindPotentialLandingPoint(base.Senses, out destination, out vector))
			{
				return false;
			}
			RaycastHit raycastHit;
			if (!State_ThrowGrenade.ValidateLandingPoint(this.Owner, base.Senses.EyePosition, destination, vector, out raycastHit, 5))
			{
				return false;
			}
			this.lastThrowVelocity = new Vector3?(vector);
			return true;
		}

		// Token: 0x0600913F RID: 37183 RVA: 0x0033A260 File Offset: 0x00338460
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			if (this.lastThrowVelocity != null)
			{
				IParametrized<Vector3> parametrized = to as IParametrized<Vector3>;
				if (parametrized != null)
				{
					parametrized.SetParameter(this.lastThrowVelocity.Value);
				}
			}
			this.lastThrowVelocity = null;
		}

		// Token: 0x04008B11 RID: 35601
		private Vector3? lastThrowVelocity;
	}
}
