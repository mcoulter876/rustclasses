using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001898 RID: 6296
	[Serializable]
	public class State_DeadlyAttack : State_Attack
	{
		// Token: 0x0600916F RID: 37231 RVA: 0x0033B9D0 File Offset: 0x00339BD0
		protected override void DoDamage()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindTarget(out baseEntity))
			{
				return;
			}
			global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return;
			}
			float amount = this.Damage;
			if (baseEntity.IsNonNpcPlayer())
			{
				float num = baseCombatEntity.baseProtection.Get(this.DamageType);
				float num2 = (1f - num) * 1.2f;
				float num3 = this.Damage * num2;
				if (num == 0f && baseCombatEntity.health >= 30f && num3 > baseCombatEntity.health)
				{
					amount = (baseCombatEntity.health - 1f) * (1f / num2);
				}
			}
			baseCombatEntity.OnAttacked(amount, this.DamageType, this.Owner, false);
			this.Owner.ClientRPC(global::RpcTarget.NetworkGroup("RPC_PlayNPCAttackImpactSound"));
			global::BasePlayer basePlayer;
			if (baseCombatEntity.ToNonNpcPlayer(out basePlayer))
			{
				Vector3 a = (Vector3.Dot(this.Owner.transform.right, (basePlayer.transform.position - this.Owner.transform.position).NormalizeXZ()) > 0f) ? this.Owner.transform.right : (-this.Owner.transform.right);
				basePlayer.DoPush(this.Owner.transform.forward * State_DeadlyAttack.force.z + a * State_DeadlyAttack.force.x + Vector3.up * State_DeadlyAttack.force.y, false);
			}
		}

		// Token: 0x04008B48 RID: 35656
		public float range = 4f;

		// Token: 0x04008B49 RID: 35657
		public global::SoundDefinition impactSound;

		// Token: 0x04008B4A RID: 35658
		private static readonly Vector3 force = new Vector3(15f, 3f, 15f);
	}
}
