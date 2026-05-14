using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A1 RID: 6305
	[Serializable]
	public class Trans_IsInTargetViewCone : FSMTransitionBase
	{
		// Token: 0x0600918B RID: 37259 RVA: 0x0033CA80 File Offset: 0x0033AC80
		protected override bool EvaluateInternal()
		{
			return Trans_IsInTargetViewCone.IsInTargetViewCone(base.Senses, this.angle);
		}

		// Token: 0x0600918C RID: 37260 RVA: 0x0033CA94 File Offset: 0x0033AC94
		public static bool IsInTargetViewCone(SenseComponent senses, float testAngle)
		{
			global::BaseEntity baseEntity;
			if (!senses.FindTarget(out baseEntity))
			{
				return false;
			}
			Vector3 normalized = (senses.GetBaseEntity().transform.position - baseEntity.transform.position).normalized;
			global::BasePlayer basePlayer;
			return Vector3.Dot((baseEntity.ToNonNpcPlayer(out basePlayer) ? basePlayer.eyes.BodyForward() : baseEntity.transform.forward).normalized, normalized) > Mathf.Cos(testAngle * 0.017453292f);
		}

		// Token: 0x0600918D RID: 37261 RVA: 0x0033CB14 File Offset: 0x0033AD14
		public override string ToString()
		{
			if (!this.Inverted)
			{
				return string.Format("We are in target view cone of {0} degrees", this.angle);
			}
			return string.Format("We are not in target view cone of {0} degrees", this.angle);
		}

		// Token: 0x04008B6F RID: 35695
		public float angle = 90f;
	}
}
