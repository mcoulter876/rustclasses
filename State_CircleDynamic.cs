using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018BB RID: 6331
	[Serializable]
	public class State_CircleDynamic : FSMStateBase, IParametrized<global::BaseEntity>
	{
		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060091DF RID: 37343 RVA: 0x0033F23C File Offset: 0x0033D43C
		private Action UpdateBurstAction
		{
			get
			{
				Action result;
				if ((result = this._updateBurstAction) == null)
				{
					result = (this._updateBurstAction = new Action(this.UpdateBurst));
				}
				return result;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x060091E0 RID: 37344 RVA: 0x0033F268 File Offset: 0x0033D468
		private Action EndBurstAction
		{
			get
			{
				Action result;
				if ((result = this._endBurstAction) == null)
				{
					result = (this._endBurstAction = new Action(this.EndBurst));
				}
				return result;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060091E1 RID: 37345 RVA: 0x0033F294 File Offset: 0x0033D494
		private Action UpdateAngleAction
		{
			get
			{
				Action result;
				if ((result = this._updateAngleAction) == null)
				{
					result = (this._updateAngleAction = new Action(this.UpdateAngle));
				}
				return result;
			}
		}

		// Token: 0x060091E2 RID: 37346 RVA: 0x0033F2C0 File Offset: 0x0033D4C0
		public void SetParameter(global::BaseEntity target)
		{
			base.Senses.TrySetTarget(target, true);
		}

		// Token: 0x060091E3 RID: 37347 RVA: 0x0033F2D0 File Offset: 0x0033D4D0
		public override EFSMStateStatus OnStateEnter()
		{
			this.clockWise = (UnityEngine.Random.value > 0.5f);
			this.EndBurst();
			this.UpdateAngle();
			return base.OnStateEnter();
		}

		// Token: 0x060091E4 RID: 37348 RVA: 0x0033F2F8 File Offset: 0x0033D4F8
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			this.Owner.CancelInvoke(this.UpdateBurstAction);
			this.Owner.CancelInvoke(this.EndBurstAction);
			this.Owner.CancelInvoke(this.UpdateAngleAction);
			base.OnStateExit();
		}

		// Token: 0x060091E5 RID: 37349 RVA: 0x0033F34C File Offset: 0x0033D54C
		private void UpdateAngle()
		{
			this.randomAngle = UnityEngine.Random.Range(this.angleRange.x, this.angleRange.y) * (float)(this.clockWise ? 1 : -1);
			this.Owner.Invoke(this.UpdateAngleAction, UnityEngine.Random.Range(this.angleDurationRange.x, this.angleDurationRange.y));
		}

		// Token: 0x060091E6 RID: 37350 RVA: 0x0033F3B4 File Offset: 0x0033D5B4
		private void UpdateBurst()
		{
			this.burstSpeedIndexOffset = 2;
			this.clockWise = (UnityEngine.Random.value > 0.5f);
			float time = UnityEngine.Random.Range(this.burstDurationRange.x, this.burstDurationRange.y);
			this.Owner.Invoke(this.EndBurstAction, time);
		}

		// Token: 0x060091E7 RID: 37351 RVA: 0x0033F408 File Offset: 0x0033D608
		private void EndBurst()
		{
			this.burstSpeedIndexOffset = 0;
			float time = UnityEngine.Random.Range(this.burstCooldownRange.x, this.burstCooldownRange.y);
			this.Owner.Invoke(this.UpdateBurstAction, time);
		}

		// Token: 0x060091E8 RID: 37352 RVA: 0x0033F44C File Offset: 0x0033D64C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindTarget(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 position = baseEntity.transform.position;
			float num = Vector3.Distance(this.Owner.transform.position, position);
			float normalizedDist = Mathf.InverseLerp(this.distanceSpeedRange.x, this.distanceSpeedRange.y, num);
			this.SetSpeed(baseEntity, num, normalizedDist);
			float currentDeviation = Mathx.RemapValClamped(num, this.distanceSpeedRange.x, this.distanceSpeedRange.y, this.randomAngle, 0f);
			base.Agent.currentDeviation = currentDeviation;
			Vector3 newDestination = position;
			if (!base.Agent.SetDestination(newDestination, false))
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060091E9 RID: 37353 RVA: 0x0033F508 File Offset: 0x0033D708
		protected virtual void SetSpeed(global::BaseEntity target, float distToTarget, float normalizedDist)
		{
			base.Agent.SetSpeedRatio(normalizedDist, this.minSpeed, this.maxSpeed, this.burstSpeedIndexOffset);
		}

		// Token: 0x04008BCC RID: 35788
		[SerializeField]
		private LimitedTurnNavAgent.Speeds minSpeed;

		// Token: 0x04008BCD RID: 35789
		[SerializeField]
		private LimitedTurnNavAgent.Speeds maxSpeed = LimitedTurnNavAgent.Speeds.Sprint;

		// Token: 0x04008BCE RID: 35790
		[SerializeField]
		protected Vector2 distanceSpeedRange = new Vector2(10f, 50f);

		// Token: 0x04008BCF RID: 35791
		[SerializeField]
		private Vector2 angleRange = new Vector3(20f, 80f);

		// Token: 0x04008BD0 RID: 35792
		[SerializeField]
		private Vector2 angleDurationRange = new Vector2(1f, 3f);

		// Token: 0x04008BD1 RID: 35793
		[SerializeField]
		private Vector2 burstDurationRange = new Vector2(1f, 3f);

		// Token: 0x04008BD2 RID: 35794
		[SerializeField]
		private Vector2 burstCooldownRange = new Vector2(1f, 10f);

		// Token: 0x04008BD3 RID: 35795
		private Action _updateBurstAction;

		// Token: 0x04008BD4 RID: 35796
		private Action _endBurstAction;

		// Token: 0x04008BD5 RID: 35797
		private Action _updateAngleAction;

		// Token: 0x04008BD6 RID: 35798
		private bool clockWise = true;

		// Token: 0x04008BD7 RID: 35799
		private int burstSpeedIndexOffset;

		// Token: 0x04008BD8 RID: 35800
		private float randomAngle;
	}
}
