using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001858 RID: 6232
	[Serializable]
	public class State_BringFoodBackToWater : State_GoBackToWater
	{
		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06009039 RID: 36921 RVA: 0x003334E4 File Offset: 0x003316E4
		private Action UpdateCorpsePositionAction
		{
			get
			{
				Action result;
				if ((result = this._updateCorpsePositionAction) == null)
				{
					result = (this._updateCorpsePositionAction = new Action(this.OnStateFixedUpdate));
				}
				return result;
			}
		}

		// Token: 0x0600903A RID: 36922 RVA: 0x00333510 File Offset: 0x00331710
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindFood(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			global::BaseCorpse baseCorpse = baseEntity as global::BaseCorpse;
			if (baseCorpse == null)
			{
				return EFSMStateStatus.Failure;
			}
			if (!SingletonComponent<global::NpcFoodManager>.Instance.Remove(baseCorpse))
			{
				return EFSMStateStatus.Failure;
			}
			this.Owner.transform.forward = (baseCorpse.transform.position - this.Owner.transform.position).NormalizeXZ();
			this.corpse = baseCorpse;
			this.corpse.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			this.Owner.InvokeRepeatingFixedTime(this.UpdateCorpsePositionAction);
			return base.OnStateEnter();
		}

		// Token: 0x0600903B RID: 36923 RVA: 0x003335B0 File Offset: 0x003317B0
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!this.corpse.IsValid() || this.corpse.IsDead())
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x0600903C RID: 36924 RVA: 0x003335D8 File Offset: 0x003317D8
		private void OnStateFixedUpdate()
		{
			if (!this.corpse.IsValid() || this.corpse.IsDead())
			{
				return;
			}
			Rigidbody component = this.corpse.GetComponent<Rigidbody>();
			if (component == null)
			{
				return;
			}
			component.MovePosition(this.Owner.transform.position + this.Owner.transform.forward * 1.6f + this.Owner.transform.up * 0.6f);
			component.velocity = Vector3.zero;
			component.angularVelocity = Vector3.zero;
		}

		// Token: 0x0600903D RID: 36925 RVA: 0x0033367C File Offset: 0x0033187C
		public override void OnStateExit()
		{
			base.OnStateExit();
			if (this.corpse.IsValid())
			{
				this.corpse.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
			}
			this.Owner.CancelInvokeFixedTime(this.UpdateCorpsePositionAction);
			this.corpse = null;
		}

		// Token: 0x04008A51 RID: 35409
		private global::BaseCorpse corpse;

		// Token: 0x04008A52 RID: 35410
		private Action _updateCorpsePositionAction;
	}
}
