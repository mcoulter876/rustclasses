using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200189D RID: 6301
	[Serializable]
	public class State_DragCorpse : FSMStateBase
	{
		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600917E RID: 37246 RVA: 0x0033C5EC File Offset: 0x0033A7EC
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

		// Token: 0x0600917F RID: 37247 RVA: 0x0033C618 File Offset: 0x0033A818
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
			global::BaseEntity baseEntity2;
			if (!base.Senses.FindTarget(out baseEntity2))
			{
				return EFSMStateStatus.Failure;
			}
			if (!SingletonComponent<global::NpcFoodManager>.Instance.Remove(baseCorpse))
			{
				return EFSMStateStatus.Failure;
			}
			this.corpse = baseCorpse;
			this.corpse.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			this.Owner.InvokeRepeatingFixedTime(this.UpdateCorpsePositionAction);
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
			return base.OnStateEnter();
		}

		// Token: 0x06009180 RID: 37248 RVA: 0x0033C6AC File Offset: 0x0033A8AC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!this.corpse.IsValid() || this.corpse.IsDead())
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Failure;
			}
			if (this.animState != null)
			{
				Quaternion to = Quaternion.LookRotation((a - this.Owner.transform.position).WithY(0f));
				this.animState.initialRotation = Quaternion.RotateTowards(this.animState.initialRotation, to, Time.deltaTime * 60f);
				this.Owner.transform.rotation = this.animState.initialRotation;
			}
			if (!this.animState.isPlaying)
			{
				this.currentLoop++;
				if (this.currentLoop >= 6)
				{
					return EFSMStateStatus.Success;
				}
				base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, false);
				this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009181 RID: 37249 RVA: 0x0033C7AC File Offset: 0x0033A9AC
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

		// Token: 0x06009182 RID: 37250 RVA: 0x0033C850 File Offset: 0x0033AA50
		public override void OnStateExit()
		{
			base.OnStateExit();
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
			this.currentLoop = 0;
			if (this.corpse.IsValid())
			{
				SingletonComponent<global::NpcFoodManager>.Instance.Add(this.corpse);
				this.corpse.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
			}
			this.corpse = null;
			this.Owner.CancelInvokeFixedTime(this.UpdateCorpsePositionAction);
		}

		// Token: 0x04008B66 RID: 35686
		[SerializeField]
		protected global::RootMotionData Animation;

		// Token: 0x04008B67 RID: 35687
		private const int numLoops = 6;

		// Token: 0x04008B68 RID: 35688
		private int currentLoop;

		// Token: 0x04008B69 RID: 35689
		private global::BaseCorpse corpse;

		// Token: 0x04008B6A RID: 35690
		private RootMotionPlayer.PlayServerState animState;

		// Token: 0x04008B6B RID: 35691
		private Action _updateCorpsePositionAction;
	}
}
