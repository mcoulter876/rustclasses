using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001856 RID: 6230
	[Serializable]
	public class State_CrocCharge : State_MoveToTarget
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x0600902C RID: 36908 RVA: 0x00332F54 File Offset: 0x00331154
		private Action ReallowChargingAction
		{
			get
			{
				Action result;
				if ((result = this._reallowChargingAction) == null)
				{
					result = (this._reallowChargingAction = new Action(this.ResetStamina));
				}
				return result;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x0600902D RID: 36909 RVA: 0x00332F80 File Offset: 0x00331180
		private Action SurpriseAction
		{
			get
			{
				Action result;
				if ((result = this._surpriseAction) == null)
				{
					result = (this._surpriseAction = new Action(this.Surprise));
				}
				return result;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x0600902E RID: 36910 RVA: 0x00332FAC File Offset: 0x003311AC
		private Action ResetSurpriseAction
		{
			get
			{
				Action result;
				if ((result = this._resetSurpriseAction) == null)
				{
					result = (this._resetSurpriseAction = new Action(this.ResetSurprise));
				}
				return result;
			}
		}

		// Token: 0x0600902F RID: 36911 RVA: 0x00332FD8 File Offset: 0x003311D8
		public override EFSMStateStatus OnStateEnter()
		{
			this.ResetStamina();
			this.ResetSurprise();
			return base.OnStateEnter();
		}

		// Token: 0x06009030 RID: 36912 RVA: 0x00332FEC File Offset: 0x003311EC
		private void ResetStamina()
		{
			this.remainingChargeDuration = 6f;
		}

		// Token: 0x06009031 RID: 36913 RVA: 0x00332FFC File Offset: 0x003311FC
		private void ResetSurprise()
		{
			float num = UnityEngine.Random.Range(3f, 6f);
			this.Owner.Invoke(this.SurpriseAction, num);
			this.Owner.Invoke(this.ResetSurpriseAction, num + UnityEngine.Random.Range(3f, 6f));
		}

		// Token: 0x06009032 RID: 36914 RVA: 0x00333050 File Offset: 0x00331250
		private void Surprise()
		{
			this.nextSurpriseTime = Time.timeAsDouble + (double)UnityEngine.Random.Range(3f, 6f);
		}

		// Token: 0x06009033 RID: 36915 RVA: 0x00333070 File Offset: 0x00331270
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			global::BaseCombatEntity baseCombatEntity = this.Owner as global::BaseCombatEntity;
			if (baseCombatEntity != null)
			{
				global::BaseEntity entity;
				if (!base.Senses.FindTarget(out entity))
				{
					return EFSMStateStatus.Success;
				}
				base.Agent.acceleration.Value = this.accelerationOverride;
				float num = Mathx.RemapValClamped(baseCombatEntity.healthFraction, 1f, 0.3f, 0f, 1f);
				bool flag = false;
				global::BasePlayer basePlayer;
				if (base.Agent.IsSwimming)
				{
					flag = true;
					base.Agent.acceleration.Value = 2.5f;
					num = 1f;
				}
				else if (baseCombatEntity.lastAttackedTime > 0f && Time.time < baseCombatEntity.lastAttackedTime + 0.5f)
				{
					flag = true;
					num = 1f;
				}
				else if (Time.timeAsDouble > this.nextSurpriseTime && Time.timeAsDouble < this.nextSurpriseTime + 0.5)
				{
					num = 1f;
				}
				else if (base.Agent.RemainingDistance < 4f)
				{
					flag = true;
					num = 1f;
				}
				else if (entity.ToNonNpcPlayer(out basePlayer) && basePlayer.modelState.sprinting && Vector3.Dot(basePlayer.estimatedVelocity.normalized, this.Owner.transform.forward) > 0.5f)
				{
					base.Agent.acceleration.Value = 2f;
					num = 1f;
				}
				if (!flag && num >= 1f)
				{
					float num2 = this.remainingChargeDuration;
					this.remainingChargeDuration -= deltaTime;
					if (num2 > 0f && this.remainingChargeDuration <= 0f)
					{
						this.Owner.Invoke(this.ReallowChargingAction, 6f);
					}
				}
				if (!flag && this.remainingChargeDuration <= 0f)
				{
					num = Mathf.Min(num, 0.3f);
				}
				base.Agent.SetSpeedRatio(num, this.speed, LimitedTurnNavAgent.Speeds.FullSprint, 0);
				SenseComponent.VisibilityStatus visibilityStatus;
				if (base.Senses.GetVisibilityStatus(entity, out visibilityStatus) && visibilityStatus.isInWaterCached)
				{
					base.Agent.desiredSwimDepth.Value = Mathf.Max(base.Agent.desiredSwimDepth.DefaultValue, visibilityStatus.lastWaterInfo.Value.currentDepth + 1f);
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009034 RID: 36916 RVA: 0x003332B4 File Offset: 0x003314B4
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			destination = default(Vector3);
			global::BaseEntity baseEntity;
			if (!base.Senses.FindTarget(out baseEntity))
			{
				return false;
			}
			SenseComponent.VisibilityStatus visibilityStatus;
			if (baseEntity.IsNonNpcPlayer() && base.Agent.canSwim && base.Senses.GetVisibilityStatus(baseEntity, out visibilityStatus) && visibilityStatus.isInWaterCached)
			{
				destination = baseEntity.transform.position.WithY(visibilityStatus.lastWaterInfo.Value.terrainHeight);
				return true;
			}
			return base.GetMoveDestination(out destination);
		}

		// Token: 0x04008A4A RID: 35402
		private const float maxChargeDuration = 6f;

		// Token: 0x04008A4B RID: 35403
		private float remainingChargeDuration;

		// Token: 0x04008A4C RID: 35404
		private Action _reallowChargingAction;

		// Token: 0x04008A4D RID: 35405
		private Action _surpriseAction;

		// Token: 0x04008A4E RID: 35406
		private Action _resetSurpriseAction;

		// Token: 0x04008A4F RID: 35407
		private double nextSurpriseTime;
	}
}
