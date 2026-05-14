using System;
using ConVar;
using UnityEngine;
using UnityEngine.Assertions;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B8 RID: 6328
	[Serializable]
	public class State_Attack : State_PlayAnimationRM
	{
		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060091D1 RID: 37329 RVA: 0x0033EE94 File Offset: 0x0033D094
		protected Action DoDamageAction
		{
			get
			{
				Action result;
				if ((result = this._doDamageAction) == null)
				{
					result = (this._doDamageAction = new Action(this.DoDamage));
				}
				return result;
			}
		}

		// Token: 0x060091D2 RID: 37330 RVA: 0x0033EEC4 File Offset: 0x0033D0C4
		public override EFSMStateStatus OnStateEnter()
		{
			Assert.IsTrue(this.Delay < this.Animation.inPlaceAnimation.length);
			Vector3 vector;
			if (!base.Senses.FindTargetPosition(out vector))
			{
				return EFSMStateStatus.Failure;
			}
			if (!this.FaceTarget)
			{
				Vector3 rhs = (this.Owner.transform.position - vector).NormalizeXZ();
				Vector3 a = Vector3.Cross(Vector3.up, rhs);
				vector += ((UnityEngine.Random.value > 0.5f) ? 1f : -1f) * a;
				Vector3 forward = (vector - this.Owner.transform.position).NormalizeXZ();
				this.Owner.transform.rotation = Quaternion.LookRotation(forward);
			}
			this.Owner.Invoke(this.DoDamageAction, this.Delay + ConVar.AI.defaultInterpolationDelay);
			return base.OnStateEnter();
		}

		// Token: 0x060091D3 RID: 37331 RVA: 0x0033EFAC File Offset: 0x0033D1AC
		public override void OnStateExit()
		{
			this.Owner.CancelInvoke(this.DoDamageAction);
			base.OnStateExit();
		}

		// Token: 0x060091D4 RID: 37332 RVA: 0x0033EFC8 File Offset: 0x0033D1C8
		protected virtual void DoDamage()
		{
			global::BaseEntity baseEntity;
			if (base.Senses.FindTarget(out baseEntity))
			{
				global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					baseCombatEntity.OnAttacked(this.Damage, this.DamageType, this.Owner, false);
				}
			}
		}

		// Token: 0x04008BC4 RID: 35780
		[SerializeField]
		public float Damage = 30f;

		// Token: 0x04008BC5 RID: 35781
		[SerializeField]
		public float Delay = 0.5f;

		// Token: 0x04008BC6 RID: 35782
		[SerializeField]
		public DamageType DamageType = DamageType.Bite;

		// Token: 0x04008BC7 RID: 35783
		private Action _doDamageAction;
	}
}
