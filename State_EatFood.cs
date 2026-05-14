using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A9 RID: 6313
	[global::SoftRequireComponent(typeof(RootMotionPlayer))]
	[Serializable]
	public class State_EatFood : FSMStateBase
	{
		// Token: 0x060091A2 RID: 37282 RVA: 0x0033DB34 File Offset: 0x0033BD34
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindFood(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 forward = baseEntity.transform.position - this.Owner.transform.position;
			forward.y = 0f;
			this.Owner.transform.rotation = Quaternion.LookRotation(forward);
			base.Senses.timeToForgetSightings.Value = 5f;
			this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
			return base.OnStateEnter();
		}

		// Token: 0x060091A3 RID: 37283 RVA: 0x0033DBC8 File Offset: 0x0033BDC8
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindFood(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			if (!this.animState.isPlaying)
			{
				global::BaseCorpse baseCorpse = baseEntity as global::BaseCorpse;
				if (baseCorpse != null)
				{
					baseCorpse.Hurt(2.5f);
					if (baseCorpse.IsDead())
					{
						base.Senses.ClearTarget(true);
						return EFSMStateStatus.Success;
					}
					base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, false);
					this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
				}
				else
				{
					global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
					if (droppedItem != null)
					{
						droppedItem.item.amount = Mathf.FloorToInt((float)droppedItem.item.amount * 0.5f);
						if (droppedItem.item.amount <= 0)
						{
							droppedItem.DestroyItem();
							droppedItem.Kill(global::BaseNetworkable.DestroyMode.None);
							base.Senses.ClearTarget(true);
							return EFSMStateStatus.Success;
						}
						droppedItem.item.MarkDirty();
						base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, false);
						this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.Animation);
					}
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060091A4 RID: 37284 RVA: 0x0033DCE0 File Offset: 0x0033BEE0
		public override void OnStateExit()
		{
			base.Senses.timeToForgetSightings.Reset();
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
		}

		// Token: 0x04008B97 RID: 35735
		[SerializeField]
		protected AnimationClip Animation;

		// Token: 0x04008B98 RID: 35736
		private const float damageToCorpsesPerLoop = 2.5f;

		// Token: 0x04008B99 RID: 35737
		private const float timeToForgetSightingWhileEating = 5f;

		// Token: 0x04008B9A RID: 35738
		private RootMotionPlayer.PlayServerState animState;
	}
}
