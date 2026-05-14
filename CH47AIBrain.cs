using System;
using UnityEngine;

// Token: 0x02000977 RID: 2423
public class CH47AIBrain : global::BaseAIBrain
{
	// Token: 0x06004F2E RID: 20270 RVA: 0x001CB974 File Offset: 0x001C9B74
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::CH47AIBrain.IdleState());
		base.AddState(new global::CH47AIBrain.PatrolState());
		base.AddState(new global::CH47AIBrain.OrbitState());
		base.AddState(new global::CH47AIBrain.EgressState());
		base.AddState(new global::CH47AIBrain.DropCrate());
		base.AddState(new global::CH47AIBrain.LandState());
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x001CB9CC File Offset: 0x001C9BCC
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.FixedUpdate;
		base.PathFinder = new global::CH47PathFinder();
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x001CB9E8 File Offset: 0x001C9BE8
	public void FixedUpdate()
	{
		if (base.baseEntity == null || base.baseEntity.isClient)
		{
			return;
		}
		this.Think(Time.fixedDeltaTime);
	}

	// Token: 0x02000978 RID: 2424
	public class DropCrate : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06004F32 RID: 20274 RVA: 0x001CBA1C File Offset: 0x001C9C1C
		public DropCrate() : base(global::AIState.DropCrate)
		{
		}

		// Token: 0x06004F33 RID: 20275 RVA: 0x001CBA28 File Offset: 0x001C9C28
		public override bool CanInterrupt()
		{
			return base.CanInterrupt() && !this.CanDrop();
		}

		// Token: 0x06004F34 RID: 20276 RVA: 0x001CBA40 File Offset: 0x001C9C40
		public bool CanDrop()
		{
			return Time.time > this.nextDropTime && (this.brain.GetBrainBaseEntity() as global::CH47HelicopterAIController).CanDropCrate();
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x001CBA68 File Offset: 0x001C9C68
		public override float GetWeight()
		{
			if (!this.CanDrop())
			{
				return 0f;
			}
			if (base.IsInState())
			{
				return 10000f;
			}
			if (this.brain.CurrentState != null && this.brain.CurrentState.StateType == global::AIState.Orbit && this.brain.CurrentState.TimeInState > 60f)
			{
				global::CH47DropZone closest = global::CH47DropZone.GetClosest(this.brain.mainInterestPoint);
				if (closest && Vector3Ex.Distance2D(closest.transform.position, this.brain.mainInterestPoint) < 200f)
				{
					global::CH47AIBrain component = this.brain.GetComponent<global::CH47AIBrain>();
					if (component != null)
					{
						float num = Mathf.InverseLerp(300f, 600f, component.Age);
						return 1000f * num;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06004F36 RID: 20278 RVA: 0x001CBB44 File Offset: 0x001C9D44
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.SetDropDoorOpen(true);
			ch47HelicopterAIController.EnableFacingOverride(false);
			global::CH47DropZone closest = global::CH47DropZone.GetClosest(ch47HelicopterAIController.transform.position);
			if (closest == null)
			{
				this.nextDropTime = Time.time + 60f;
			}
			brain.mainInterestPoint = closest.transform.position;
			ch47HelicopterAIController.SetMoveTarget(brain.mainInterestPoint);
			base.StateEnter(brain, entity);
		}

		// Token: 0x06004F37 RID: 20279 RVA: 0x001CBBB4 File Offset: 0x001C9DB4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			if (this.CanDrop() && Vector3Ex.Distance2D(brain.mainInterestPoint, ch47HelicopterAIController.transform.position) < 5f && ch47HelicopterAIController.rigidBody.velocity.magnitude < 5f)
			{
				ch47HelicopterAIController.DropCrate();
				this.nextDropTime = Time.time + 120f;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x001CBC2C File Offset: 0x001C9E2C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			(entity as global::CH47HelicopterAIController).SetDropDoorOpen(false);
			this.nextDropTime = Time.time + 60f;
			base.StateLeave(brain, entity);
		}

		// Token: 0x04003D0E RID: 15630
		private float nextDropTime;
	}

	// Token: 0x02000979 RID: 2425
	public class EgressState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06004F39 RID: 20281 RVA: 0x001CBC54 File Offset: 0x001C9E54
		public EgressState() : base(global::AIState.Egress)
		{
		}

		// Token: 0x06004F3A RID: 20282 RVA: 0x001CBC60 File Offset: 0x001C9E60
		public override bool CanInterrupt()
		{
			return false;
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x001CBC64 File Offset: 0x001C9E64
		public override float GetWeight()
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = this.brain.GetBrainBaseEntity() as global::CH47HelicopterAIController;
			if (ch47HelicopterAIController.OutOfCrates() && !ch47HelicopterAIController.ShouldLand())
			{
				return 10000f;
			}
			global::CH47AIBrain component = this.brain.GetComponent<global::CH47AIBrain>();
			if (!(component != null))
			{
				return 0f;
			}
			if (component.Age <= 1800f)
			{
				return 0f;
			}
			return 10000f;
		}

		// Token: 0x06004F3C RID: 20284 RVA: 0x001CBCCC File Offset: 0x001C9ECC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.EnableFacingOverride(false);
			Transform transform = ch47HelicopterAIController.transform;
			Rigidbody rigidBody = ch47HelicopterAIController.rigidBody;
			Vector3 rhs = (rigidBody.velocity.magnitude < 0.1f) ? transform.forward : rigidBody.velocity.normalized;
			Vector3 vector = Vector3.Cross(Vector3.Cross(transform.up, rhs), Vector3.up);
			if (vector.x <= 0f)
			{
				vector.x = -vector.x;
				vector = new Vector3(vector.x, 0f, vector.z).normalized;
			}
			brain.mainInterestPoint = transform.position + vector * 8000f;
			brain.mainInterestPoint.y = 100f;
			ch47HelicopterAIController.SetMoveTarget(brain.mainInterestPoint);
			base.StateEnter(brain, entity);
		}

		// Token: 0x06004F3D RID: 20285 RVA: 0x001CBDB4 File Offset: 0x001C9FB4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (this.killing)
			{
				return global::StateStatus.Running;
			}
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			Vector3 position = ch47HelicopterAIController.transform.position;
			if (position.y < 85f && !this.egressAltitueAchieved)
			{
				global::CH47LandingZone closest = global::CH47LandingZone.GetClosest(position);
				if (closest != null && Vector3Ex.Distance2D(closest.transform.position, position) < 20f)
				{
					float num = global::WaterLevel.GetWaterOrTerrainSurface(position, false, false, null);
					num += 100f;
					Vector3 moveTarget = position;
					moveTarget.y = num;
					ch47HelicopterAIController.SetMoveTarget(moveTarget);
					return global::StateStatus.Running;
				}
			}
			this.egressAltitueAchieved = true;
			ch47HelicopterAIController.SetMoveTarget(brain.mainInterestPoint);
			if (base.TimeInState > 300f)
			{
				SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(ch47HelicopterAIController.DelayedKill), 2f);
				this.killing = true;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x04003D0F RID: 15631
		private bool killing;

		// Token: 0x04003D10 RID: 15632
		private bool egressAltitueAchieved;
	}

	// Token: 0x0200097A RID: 2426
	public class IdleState : global::BaseAIBrain.BaseIdleState
	{
		// Token: 0x06004F3E RID: 20286 RVA: 0x001CBE90 File Offset: 0x001CA090
		public override float GetWeight()
		{
			return 0.1f;
		}

		// Token: 0x06004F3F RID: 20287 RVA: 0x001CBE98 File Offset: 0x001CA098
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.SetMoveTarget(ch47HelicopterAIController.GetPosition() + ch47HelicopterAIController.rigidBody.velocity.normalized * 10f);
			base.StateEnter(brain, entity);
		}
	}

	// Token: 0x0200097B RID: 2427
	public class LandState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06004F41 RID: 20289 RVA: 0x001CBEEC File Offset: 0x001CA0EC
		public LandState() : base(global::AIState.Land)
		{
		}

		// Token: 0x06004F42 RID: 20290 RVA: 0x001CBF04 File Offset: 0x001CA104
		public override float GetWeight()
		{
			if (!(this.brain.GetBrainBaseEntity() as global::CH47HelicopterAIController).ShouldLand())
			{
				return 0f;
			}
			float num = Time.time - this.lastLandtime;
			if (base.IsInState() && this.landedForSeconds < 12f)
			{
				return 1000f;
			}
			if (!base.IsInState() && num > 10f)
			{
				return 9000f;
			}
			return 0f;
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x001CBF74 File Offset: 0x001CA174
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			Vector3 position = ch47HelicopterAIController.transform.position;
			Vector3 forward = ch47HelicopterAIController.transform.forward;
			global::CH47LandingZone closest = global::CH47LandingZone.GetClosest(ch47HelicopterAIController.landingTarget);
			if (!closest)
			{
				return global::StateStatus.Error;
			}
			float magnitude = ch47HelicopterAIController.rigidBody.velocity.magnitude;
			float num = Vector3Ex.Distance2D(closest.transform.position, position);
			bool enabled = num < 40f;
			bool altitudeProtection = num > 15f && position.y < closest.transform.position.y + 10f;
			ch47HelicopterAIController.EnableFacingOverride(enabled);
			ch47HelicopterAIController.SetAltitudeProtection(altitudeProtection);
			bool flag = Mathf.Abs(closest.transform.position.y - position.y) < 3f && num <= 5f && magnitude < 1f;
			if (flag)
			{
				this.landedForSeconds += delta;
				if (this.lastLandtime == 0f)
				{
					this.lastLandtime = Time.time;
				}
			}
			float num2 = 1f - Mathf.InverseLerp(0f, 7f, num);
			this.landingHeight -= 4f * num2 * Time.deltaTime;
			if (this.landingHeight < -5f)
			{
				this.landingHeight = -5f;
			}
			ch47HelicopterAIController.SetAimDirection(closest.transform.forward);
			Vector3 moveTarget = brain.mainInterestPoint + new Vector3(0f, this.landingHeight, 0f);
			if (num < 100f && num > 15f)
			{
				Vector3 vector = Vector3Ex.Direction2D(closest.transform.position, position);
				RaycastHit raycastHit;
				if (Physics.SphereCast(position, 15f, vector, out raycastHit, num, 1218511105))
				{
					Vector3 a = Vector3.Cross(vector, Vector3.up);
					moveTarget = raycastHit.point + a * 50f;
				}
			}
			ch47HelicopterAIController.SetMoveTarget(moveTarget);
			if (flag)
			{
				if (this.landedForSeconds > 1f && Time.time > this.nextDismountTime && ch47HelicopterAIController.TryDismountOne())
				{
					this.nextDismountTime = Time.time + 0.5f;
				}
				if (this.landedForSeconds > 8f)
				{
					brain.GetComponent<global::CH47AIBrain>().ForceSetAge(float.PositiveInfinity);
				}
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06004F44 RID: 20292 RVA: 0x001CC1D0 File Offset: 0x001CA3D0
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			brain.mainInterestPoint = (entity as global::CH47HelicopterAIController).landingTarget;
			this.landingHeight = 15f;
			base.StateEnter(brain, entity);
		}

		// Token: 0x06004F45 RID: 20293 RVA: 0x001CC1F8 File Offset: 0x001CA3F8
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.EnableFacingOverride(false);
			ch47HelicopterAIController.SetAltitudeProtection(true);
			ch47HelicopterAIController.SetMinHoverHeight(30f);
			this.landedForSeconds = 0f;
			base.StateLeave(brain, entity);
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x001CC22C File Offset: 0x001CA42C
		public override bool CanInterrupt()
		{
			return true;
		}

		// Token: 0x04003D11 RID: 15633
		private float landedForSeconds;

		// Token: 0x04003D12 RID: 15634
		private float lastLandtime;

		// Token: 0x04003D13 RID: 15635
		private float landingHeight = 20f;

		// Token: 0x04003D14 RID: 15636
		private float nextDismountTime;
	}

	// Token: 0x0200097C RID: 2428
	public class OrbitState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06004F47 RID: 20295 RVA: 0x001CC230 File Offset: 0x001CA430
		public OrbitState() : base(global::AIState.Orbit)
		{
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x001CC23C File Offset: 0x001CA43C
		public Vector3 GetOrbitCenter()
		{
			return this.brain.mainInterestPoint;
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x001CC24C File Offset: 0x001CA44C
		public override float GetWeight()
		{
			if (base.IsInState())
			{
				float num = 1f - Mathf.InverseLerp(120f, 180f, base.TimeInState);
				return 5f * num;
			}
			if (this.brain.CurrentState != null && this.brain.CurrentState.StateType == global::AIState.Patrol)
			{
				global::CH47AIBrain.PatrolState patrolState = this.brain.CurrentState as global::CH47AIBrain.PatrolState;
				if (patrolState != null && patrolState.AtPatrolDestination())
				{
					return 5f;
				}
			}
			return 0f;
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x001CC2CC File Offset: 0x001CA4CC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.EnableFacingOverride(true);
			ch47HelicopterAIController.InitiateAnger();
			base.StateEnter(brain, entity);
		}

		// Token: 0x06004F4B RID: 20299 RVA: 0x001CC2E8 File Offset: 0x001CA4E8
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			Vector3 orbitCenter = this.GetOrbitCenter();
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			Vector3 position = ch47HelicopterAIController.GetPosition();
			Vector3 vector = Vector3Ex.Direction2D(orbitCenter, position);
			Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
			float d = (Vector3.Dot(Vector3.Cross(ch47HelicopterAIController.transform.right, Vector3.up), vector2) < 0f) ? -1f : 1f;
			float d2 = 75f;
			Vector3 normalized = (-vector + vector2 * d * 0.6f).normalized;
			Vector3 vector3 = orbitCenter + normalized * d2;
			ch47HelicopterAIController.SetMoveTarget(vector3);
			ch47HelicopterAIController.SetAimDirection(Vector3Ex.Direction2D(vector3, position));
			base.StateThink(delta, brain, entity);
			return global::StateStatus.Running;
		}

		// Token: 0x06004F4C RID: 20300 RVA: 0x001CC3B0 File Offset: 0x001CA5B0
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			global::CH47HelicopterAIController ch47HelicopterAIController = entity as global::CH47HelicopterAIController;
			ch47HelicopterAIController.EnableFacingOverride(false);
			ch47HelicopterAIController.CancelAnger();
			base.StateLeave(brain, entity);
		}
	}

	// Token: 0x0200097D RID: 2429
	public class PatrolState : global::BaseAIBrain.BasePatrolState
	{
		// Token: 0x06004F4D RID: 20301 RVA: 0x001CC3CC File Offset: 0x001CA5CC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			brain.mainInterestPoint = brain.PathFinder.GetRandomPatrolPoint();
		}

		// Token: 0x06004F4E RID: 20302 RVA: 0x001CC3E8 File Offset: 0x001CA5E8
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			(entity as global::CH47HelicopterAIController).SetMoveTarget(brain.mainInterestPoint);
			return global::StateStatus.Running;
		}

		// Token: 0x06004F4F RID: 20303 RVA: 0x001CC408 File Offset: 0x001CA608
		public bool AtPatrolDestination()
		{
			return Vector3Ex.Distance2D(this.GetDestination(), this.brain.transform.position) < this.patrolApproachDist;
		}

		// Token: 0x06004F50 RID: 20304 RVA: 0x001CC430 File Offset: 0x001CA630
		public Vector3 GetDestination()
		{
			return this.brain.mainInterestPoint;
		}

		// Token: 0x06004F51 RID: 20305 RVA: 0x001CC440 File Offset: 0x001CA640
		public override bool CanInterrupt()
		{
			return base.CanInterrupt() && this.AtPatrolDestination();
		}

		// Token: 0x06004F52 RID: 20306 RVA: 0x001CC454 File Offset: 0x001CA654
		public override float GetWeight()
		{
			if (!base.IsInState())
			{
				float num = Mathf.InverseLerp(70f, 120f, base.TimeSinceState()) * 5f;
				return 1f + num;
			}
			if (this.AtPatrolDestination() && base.TimeInState > 2f)
			{
				return 0f;
			}
			return 3f;
		}

		// Token: 0x04003D15 RID: 15637
		protected float patrolApproachDist = 75f;
	}
}
