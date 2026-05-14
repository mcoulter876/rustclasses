using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B6 RID: 6326
	[Serializable]
	public class State_Hurt : State_PlayAnimationRM, IParametrized<global::HitInfo>
	{
		// Token: 0x060091CA RID: 37322 RVA: 0x0033EC24 File Offset: 0x0033CE24
		public void SetParameter(global::HitInfo parameter)
		{
			if (this.HitInfo != null)
			{
				Pool.Free<global::HitInfo>(ref this.HitInfo);
			}
			if (parameter == null)
			{
				Debug.LogWarning("No parameter set for hurt state");
			}
			this.HitInfo = Pool.Get<global::HitInfo>();
			this.HitInfo.CopyFrom(parameter);
		}

		// Token: 0x060091CB RID: 37323 RVA: 0x0033EC60 File Offset: 0x0033CE60
		public bool ShouldStagger(global::BaseEntity owner, global::HitInfo hitInfo)
		{
			float num = owner.Health() + hitInfo.damageTypes.Total();
			float num2 = owner.MaxHealth() * this.StaggerRatio;
			return num > num2 && owner.Health() < num2;
		}

		// Token: 0x060091CC RID: 37324 RVA: 0x0033EC9C File Offset: 0x0033CE9C
		public override EFSMStateStatus OnStateEnter()
		{
			if (this.HitInfo == null)
			{
				Debug.LogWarning("No hitinfo set for hurt state");
				return base.OnStateEnter();
			}
			if (this.HitInfo.damageTypes.Has(DamageType.Heat))
			{
				base.Blackboard.Add("HitByFire", 30f);
			}
			if (this.WeakHit == null || this.ShouldStagger(this.Owner, this.HitInfo))
			{
				this.Animation = ((Vector3.Dot(this.HitInfo.attackNormal, this.Owner.transform.right) > 0f) ? this.StrongHitL : this.StrongHitR);
			}
			else
			{
				this.Animation = this.WeakHit;
			}
			global::BaseCombatEntity baseCombatEntity = this.HitInfo.Initiator as global::BaseCombatEntity;
			if (baseCombatEntity != null)
			{
				bool flag = true;
				global::BaseEntity entity;
				if (base.Senses.FindTarget(out entity))
				{
					bool flag2 = this.Owner.Distance(baseCombatEntity) < 16f;
					bool flag3 = !entity.IsNonNpcPlayer() && baseCombatEntity.IsNonNpcPlayer();
					flag = (flag2 || flag3);
				}
				if (flag)
				{
					base.Senses.TrySetTarget(baseCombatEntity, true);
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x060091CD RID: 37325 RVA: 0x0033EDC0 File Offset: 0x0033CFC0
		public override void OnStateExit()
		{
			Pool.Free<global::HitInfo>(ref this.HitInfo);
			base.OnStateExit();
		}

		// Token: 0x04008BBF RID: 35775
		[SerializeField]
		private global::RootMotionData StrongHitL;

		// Token: 0x04008BC0 RID: 35776
		[SerializeField]
		private global::RootMotionData StrongHitR;

		// Token: 0x04008BC1 RID: 35777
		[SerializeField]
		private global::RootMotionData WeakHit;

		// Token: 0x04008BC2 RID: 35778
		[SerializeField]
		private float StaggerRatio = 0.5f;

		// Token: 0x04008BC3 RID: 35779
		private global::HitInfo HitInfo;
	}
}
