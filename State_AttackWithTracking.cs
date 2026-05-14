using System;
using ConVar;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001859 RID: 6233
	[Serializable]
	public class State_AttackWithTracking : State_PlayAnimationRM
	{
		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x0600903F RID: 36927 RVA: 0x003336C4 File Offset: 0x003318C4
		private Action DoDamageAction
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

		// Token: 0x06009040 RID: 36928 RVA: 0x003336F4 File Offset: 0x003318F4
		public override EFSMStateStatus OnStateEnter()
		{
			this.FaceTarget = false;
			this.startTime = UnityEngine.Time.timeAsDouble;
			this.Owner.Invoke(this.DoDamageAction, this.damageDelay + ConVar.AI.defaultInterpolationDelay);
			return base.OnStateEnter();
		}

		// Token: 0x06009041 RID: 36929 RVA: 0x0033372C File Offset: 0x0033192C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			global::BaseEntity baseEntity;
			if (this.trackingDuration > 0f && this.trackingSpeed > 0f && UnityEngine.Time.timeAsDouble - this.startTime < (double)(this.trackingDuration + ConVar.AI.defaultInterpolationDelay) && base.Senses.FindTarget(out baseEntity))
			{
				base.AnimPlayer.Track(baseEntity.transform.position, this.trackingSpeed, null);
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009042 RID: 36930 RVA: 0x003337AC File Offset: 0x003319AC
		protected virtual void DoDamage()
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
			global::BasePlayer basePlayer;
			if (baseCombatEntity.ToNonNpcPlayer(out basePlayer) && this.doesStrafeDodge && Mathf.Abs(Vector3.Dot(basePlayer.estimatedVelocity.normalized, this.Owner.transform.right)) > 0.7f)
			{
				return;
			}
			SenseComponent.VisibilityStatus visibilityStatus;
			if (base.Senses.GetVisibilityStatus(baseEntity, out visibilityStatus) && visibilityStatus.timeNotVisible < 1f && Vector3.Distance(this.Owner.transform.position, baseCombatEntity.transform.position) < this.radius)
			{
				baseCombatEntity.OnAttacked(this.damage, this.DamageType, this.Owner, false);
				if (this.forceScale > 0f && basePlayer != null)
				{
					Vector3 a = (Vector3.Dot(this.Owner.transform.right, (basePlayer.transform.position - this.Owner.transform.position).NormalizeXZ()) > 0f) ? this.Owner.transform.right : (-this.Owner.transform.right);
					basePlayer.DoPush((this.Owner.transform.forward * State_AttackWithTracking.force.z + a * State_AttackWithTracking.force.x + Vector3.up * State_AttackWithTracking.force.y) * this.forceScale, false);
				}
			}
		}

		// Token: 0x06009043 RID: 36931 RVA: 0x0033396C File Offset: 0x00331B6C
		public override void OnStateExit()
		{
			this.Owner.CancelInvoke(this.DoDamageAction);
			base.OnStateExit();
		}

		// Token: 0x04008A53 RID: 35411
		public DamageType DamageType = DamageType.Bite;

		// Token: 0x04008A54 RID: 35412
		public float damageDelay = 0.5f;

		// Token: 0x04008A55 RID: 35413
		public float damage = 30f;

		// Token: 0x04008A56 RID: 35414
		public float forceScale = 1f;

		// Token: 0x04008A57 RID: 35415
		public float trackingSpeed = 90f;

		// Token: 0x04008A58 RID: 35416
		public float trackingDuration = 9999f;

		// Token: 0x04008A59 RID: 35417
		public float radius = 4f;

		// Token: 0x04008A5A RID: 35418
		public bool doesStrafeDodge;

		// Token: 0x04008A5B RID: 35419
		private Action _doDamageAction;

		// Token: 0x04008A5C RID: 35420
		private static readonly Vector3 force = new Vector3(15f, 3f, 15f);

		// Token: 0x04008A5D RID: 35421
		private double startTime;
	}
}
