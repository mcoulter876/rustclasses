using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188E RID: 6286
	[Serializable]
	public class State_ThrowGrenade : FSMStateBase, IParametrized<Vector3>
	{
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06009141 RID: 37185 RVA: 0x0033A2AC File Offset: 0x003384AC
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06009142 RID: 37186 RVA: 0x0033A2D8 File Offset: 0x003384D8
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = this.Owner.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009143 RID: 37187 RVA: 0x0033A304 File Offset: 0x00338504
		public static bool FindPotentialLandingPoint(SenseComponent Senses, out Vector3 landingPoint, out Vector3 throwVelocity)
		{
			landingPoint = Vector3.zero;
			throwVelocity = Vector3.zero;
			Vector3 a;
			if (!Senses.FindTargetLKP(out a, false, false, true))
			{
				return false;
			}
			Vector3 eyePosition = Senses.EyePosition;
			Vector3 vector = (a - eyePosition).NormalizeXZ();
			landingPoint = a + vector * 1f;
			Vector3 normalized = Vector3.Cross(Vector3.up, vector).normalized;
			Vector3 vector2 = vector + Quaternion.AngleAxis(10f, normalized) * Vector3.up;
			float num = global::ThrownWeapon.GetThrowVelocity(eyePosition, landingPoint, vector2);
			if (float.IsNaN(num))
			{
				vector2 = vector + Quaternion.AngleAxis(20f, normalized) * Vector3.up;
				num = global::ThrownWeapon.GetThrowVelocity(eyePosition, landingPoint, vector2);
				if (float.IsNaN(num))
				{
					return false;
				}
			}
			throwVelocity = vector2 * num;
			return true;
		}

		// Token: 0x06009144 RID: 37188 RVA: 0x0033A3F4 File Offset: 0x003385F4
		public static bool ValidateLandingPoint(global::BaseEntity querier, Vector3 origin, Vector3 destination, Vector3 initialVelocity, out RaycastHit hitInfo, int maxSegments = 5)
		{
			hitInfo = default(RaycastHit);
			float magnitude = initialVelocity.WithY(0f).magnitude;
			if (magnitude < 0.001f)
			{
				return false;
			}
			float num = (destination - origin).WithY(0f).magnitude / magnitude + 0.01f;
			Vector3 vector = origin;
			Vector3 a = initialVelocity;
			float num2 = Mathf.Abs(Physics.gravity.y);
			float num3 = num / (float)maxSegments;
			int num4 = Mathf.CeilToInt(num / num3);
			num3 = num / (float)num4;
			float num5 = 0f;
			int num6 = 0;
			while (num6 < num4 && num5 < num)
			{
				float num7 = Mathf.Min(num3, num - num5);
				Vector3 a2 = new Vector3(0f, -num2, 0f);
				Vector3 vector2 = vector + a * num7 + 0.5f * a2 * num7 * num7;
				Vector3 vector3 = a + a2 * num7;
				Vector3 vector4 = vector2 - vector;
				float magnitude2 = vector4.magnitude;
				if (magnitude2 > 0.001f && global::GamePhysics.Trace(new Ray(vector, vector4.normalized), 0.2f, out hitInfo, magnitude2, 1218519297, QueryTriggerInteraction.UseGlobal, querier))
				{
					return Vector3.Distance(hitInfo.point, origin) > 6f && Vector3.Distance(hitInfo.point, destination) <= 6f;
				}
				vector = vector2;
				a = vector3;
				num5 += num7;
				num6++;
			}
			return false;
		}

		// Token: 0x06009145 RID: 37189 RVA: 0x0033A57C File Offset: 0x0033877C
		void IParametrized<Vector3>.SetParameter(Vector3 parameter)
		{
			this.throwVelocity = new Vector3?(parameter);
		}

		// Token: 0x06009146 RID: 37190 RVA: 0x0033A58C File Offset: 0x0033878C
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.deployedGrenadePrefab.resourcePath, base.Senses.EyePosition, Quaternion.LookRotation(this.throwVelocity.Value), true);
			if (baseEntity == null)
			{
				return EFSMStateStatus.Failure;
			}
			baseEntity.SetCreatorEntity(this.Owner);
			baseEntity.SetVelocity(this.throwVelocity.Value);
			baseEntity.Spawn();
			this.remainingDuration = 1f;
			this.Shooting.AllowShooting = false;
			base.Blackboard.Add("ThrownGrenadeRecently", this.cooldown);
			using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
			{
				base.Senses.GetPerceivedAllies(pooledList);
				foreach (global::BaseEntity baseEntity2 in pooledList)
				{
					baseEntity2.GetComponent<BlackboardComponent>().Add("ThrownGrenadeRecently", this.cooldown);
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009147 RID: 37191 RVA: 0x0033A6A4 File Offset: 0x003388A4
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			this.remainingDuration -= deltaTime;
			if (this.remainingDuration <= 0f)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009148 RID: 37192 RVA: 0x0033A6CC File Offset: 0x003388CC
		public override void OnStateExit()
		{
			this.Shooting.AllowShooting = true;
			this.throwVelocity = null;
			base.OnStateExit();
		}

		// Token: 0x04008B12 RID: 35602
		public global::GameObjectRef deployedGrenadePrefab;

		// Token: 0x04008B13 RID: 35603
		public float cooldown = 60f;

		// Token: 0x04008B14 RID: 35604
		public const float grenadeRadius = 0.2f;

		// Token: 0x04008B15 RID: 35605
		public const float explosionRadius = 6f;

		// Token: 0x04008B16 RID: 35606
		public const string thrownGrenadeKey = "ThrownGrenadeRecently";

		// Token: 0x04008B17 RID: 35607
		private const float duration = 1f;

		// Token: 0x04008B18 RID: 35608
		private const float overshoot = 0.01f;

		// Token: 0x04008B19 RID: 35609
		private NpcShootingComponent _shooting;

		// Token: 0x04008B1A RID: 35610
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008B1B RID: 35611
		private float remainingDuration;

		// Token: 0x04008B1C RID: 35612
		private Vector3? throwVelocity;
	}
}
