using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000974 RID: 2420
public abstract class BaseHelicopter : global::BaseVehicle, global::SeekerTarget.ISeekerTargetOwner
{
	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x06004F0B RID: 20235 RVA: 0x001CAD28 File Offset: 0x001C8F28
	// (set) Token: 0x06004F0C RID: 20236 RVA: 0x001CAD30 File Offset: 0x001C8F30
	public bool autoHover { get; set; }

	// Token: 0x06004F0D RID: 20237 RVA: 0x001CAD3C File Offset: 0x001C8F3C
	public virtual float GetServiceCeiling()
	{
		return 1000f;
	}

	// Token: 0x06004F0E RID: 20238 RVA: 0x001CAD44 File Offset: 0x001C8F44
	public virtual float GetMinimumAltitudeTerrain()
	{
		return 0f;
	}

	// Token: 0x06004F0F RID: 20239 RVA: 0x001CAD4C File Offset: 0x001C8F4C
	public override float AntiHackVelocity()
	{
		return 50f;
	}

	// Token: 0x06004F10 RID: 20240 RVA: 0x001CAD54 File Offset: 0x001C8F54
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.centerOfMass = this.com.localPosition;
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
	}

	// Token: 0x06004F11 RID: 20241 RVA: 0x001CAD80 File Offset: 0x001C8F80
	internal override void DoServerDestroy()
	{
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		base.DoServerDestroy();
	}

	// Token: 0x06004F12 RID: 20242 RVA: 0x001CAD90 File Offset: 0x001C8F90
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		if (base.IsDriver(player))
		{
			if (!this.autoHover)
			{
				this.PilotInput(inputState, player);
				return;
			}
		}
		else
		{
			this.PassengerInput(inputState, player);
		}
	}

	// Token: 0x06004F13 RID: 20243 RVA: 0x001CADB4 File Offset: 0x001C8FB4
	public bool ToggleAutoHover(global::BasePlayer player)
	{
		this.autoHover = !this.autoHover;
		if (this.autoHover && !this.IsEngineOn())
		{
			this.TryStartEngine(player);
		}
		return this.autoHover;
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x001CADE4 File Offset: 0x001C8FE4
	public virtual void PilotInput(global::InputState inputState, global::BasePlayer player)
	{
		this.currentInputState.Reset();
		this.currentInputState.throttle = (inputState.IsDown(global::BUTTON.FORWARD) ? 1f : 0f);
		this.currentInputState.throttle -= ((inputState.IsDown(global::BUTTON.BACKWARD) || inputState.IsDown(global::BUTTON.DUCK)) ? 1f : 0f);
		this.currentInputState.pitch = inputState.current.mouseDelta.y;
		this.currentInputState.roll = -inputState.current.mouseDelta.x;
		this.currentInputState.yaw = (inputState.IsDown(global::BUTTON.RIGHT) ? 1f : 0f);
		this.currentInputState.yaw -= (inputState.IsDown(global::BUTTON.LEFT) ? 1f : 0f);
		this.currentInputState.pitch = global::BaseHelicopter.<PilotInput>g__MouseToBinary|32_0(this.currentInputState.pitch);
		this.currentInputState.roll = global::BaseHelicopter.<PilotInput>g__MouseToBinary|32_0(this.currentInputState.roll);
		this.lastPlayerInputTime = Time.time;
	}

	// Token: 0x06004F15 RID: 20245 RVA: 0x001CAF10 File Offset: 0x001C9110
	public virtual void PassengerInput(global::InputState inputState, global::BasePlayer player)
	{
	}

	// Token: 0x06004F16 RID: 20246 RVA: 0x001CAF14 File Offset: 0x001C9114
	public virtual void SetDefaultInputState()
	{
		this.currentInputState.Reset();
		if (base.HasDriver())
		{
			float num = Vector3.Dot(Vector3.up, base.transform.right);
			float num2 = Vector3.Dot(Vector3.up, base.transform.forward);
			this.currentInputState.roll = ((num < 0f) ? 1f : 0f);
			this.currentInputState.roll -= ((num > 0f) ? 1f : 0f);
			if (num2 < --0f)
			{
				this.currentInputState.pitch = -1f;
				return;
			}
			if (num2 > 0f)
			{
				this.currentInputState.pitch = 1f;
				return;
			}
		}
		else
		{
			this.currentInputState.throttle = -1f;
		}
	}

	// Token: 0x06004F17 RID: 20247 RVA: 0x001CAFEC File Offset: 0x001C91EC
	public virtual bool IsEnginePowered()
	{
		return true;
	}

	// Token: 0x06004F18 RID: 20248 RVA: 0x001CAFF0 File Offset: 0x001C91F0
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseHelicopter.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (Time.time > this.lastPlayerInputTime + 0.5f)
			{
				this.SetDefaultInputState();
			}
			base.EnableGlobalBroadcast(this.IsEngineOn());
			if (this.IsEngineOn() || this.ForceMovementHandling)
			{
				this.MovementUpdate();
			}
			else if (!base.HasDriver() && this.timeSinceLastPush > 2f)
			{
				this.ApplyHandbrake();
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved6, TOD_Sky.Instance.IsNight, false, true);
			foreach (GameObject gameObject in this.killTriggers)
			{
				bool active = this.rigidBody.velocity.y < 0f;
				gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x001CB0D8 File Offset: 0x001C92D8
	public override void LightToggle(global::BasePlayer player)
	{
		if (base.IsDriver(player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, !base.HasFlag(global::BaseEntity.Flags.Reserved5), false, true);
		}
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x001CB100 File Offset: 0x001C9300
	public virtual bool IsEngineOn()
	{
		return true;
	}

	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x06004F1B RID: 20251 RVA: 0x001CB104 File Offset: 0x001C9304
	public virtual bool ForceMovementHandling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004F1C RID: 20252 RVA: 0x001CB108 File Offset: 0x001C9308
	protected virtual void TryStartEngine(global::BasePlayer player)
	{
	}

	// Token: 0x06004F1D RID: 20253
	protected abstract void ApplyHandbrake();

	// Token: 0x06004F1E RID: 20254 RVA: 0x001CB10C File Offset: 0x001C930C
	public void ClearDamageTorque()
	{
		this.SetDamageTorque(Vector3.zero);
	}

	// Token: 0x06004F1F RID: 20255 RVA: 0x001CB11C File Offset: 0x001C931C
	public void SetDamageTorque(Vector3 newTorque)
	{
		this.damageTorque = newTorque;
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x001CB128 File Offset: 0x001C9328
	public void AddDamageTorque(Vector3 torqueToAdd)
	{
		this.damageTorque += torqueToAdd;
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x001CB13C File Offset: 0x001C933C
	public virtual void MovementUpdate()
	{
		global::BaseHelicopter.HelicopterInputState helicopterInputState = this.currentInputState;
		if (this.autoHover)
		{
			float num = 50f - base.transform.position.y;
			helicopterInputState.throttle = Mathf.Clamp(num * 0.01f, -1f, 1f);
			helicopterInputState.pitch = 0f;
			helicopterInputState.roll = 0f;
			helicopterInputState.yaw = 0f;
		}
		if (helicopterInputState.groundControl)
		{
			this.currentThrottle = -0.75f;
		}
		else
		{
			this.currentThrottle = Mathf.Lerp(this.currentThrottle, helicopterInputState.throttle, 2f * Time.fixedDeltaTime);
			this.currentThrottle = Mathf.Clamp(this.currentThrottle, -0.8f, 1f);
			if (helicopterInputState.pitch != 0f || helicopterInputState.roll != 0f || helicopterInputState.yaw != 0f)
			{
				this.rigidBody.AddRelativeTorque(new Vector3(helicopterInputState.pitch * this.torqueScale.x, helicopterInputState.yaw * this.torqueScale.y, helicopterInputState.roll * this.torqueScale.z), ForceMode.Force);
			}
		}
		if (this.damageTorque != Vector3.zero)
		{
			this.rigidBody.AddRelativeTorque(new Vector3(this.damageTorque.x, this.damageTorque.y, this.damageTorque.z), ForceMode.Force);
		}
		this.avgThrust = Mathf.Lerp(this.avgThrust, this.engineThrustMax * this.currentThrottle, Time.fixedDeltaTime * this.thrustLerpSpeed);
		float value = Mathf.Clamp01(Vector3.Dot(base.transform.up, Vector3.up));
		float num2 = Mathf.InverseLerp(this.liftDotMax, 1f, value);
		float serviceCeiling = this.GetServiceCeiling();
		float b = Mathf.Max(this.GetMinimumAltitudeTerrain(), global::TerrainMeta.HeightMap.GetHeight(base.transform.position));
		this.avgTerrainHeight = Mathf.Lerp(this.avgTerrainHeight, b, Time.deltaTime);
		float num3 = 1f - Mathf.InverseLerp(this.avgTerrainHeight + serviceCeiling - 20f, this.avgTerrainHeight + serviceCeiling, base.transform.position.y);
		num2 *= num3;
		float d = 1f - Mathf.InverseLerp(this.altForceDotMin, 1f, value);
		Vector3 force = Vector3.up * this.engineThrustMax * this.liftFraction * this.currentThrottle * num2;
		Vector3 force2 = (base.transform.up - Vector3.up).normalized * this.engineThrustMax * this.currentThrottle * d;
		float d2 = this.rigidBody.mass * -Physics.gravity.y;
		this.rigidBody.AddForce(base.transform.up * d2 * num2 * this.hoverForceScale, ForceMode.Force);
		this.rigidBody.AddForce(force, ForceMode.Force);
		this.rigidBody.AddForce(force2, ForceMode.Force);
	}

	// Token: 0x06004F22 RID: 20258 RVA: 0x001CB470 File Offset: 0x001C9670
	public void DelayedImpactDamage()
	{
		float explosionForceMultiplier = this.explosionForceMultiplier;
		this.explosionForceMultiplier = 0f;
		base.Hurt(this.pendingImpactDamage * this.MaxHealth(), Rust.DamageType.Explosion, this, false);
		this.pendingImpactDamage = 0f;
		this.explosionForceMultiplier = explosionForceMultiplier;
	}

	// Token: 0x06004F23 RID: 20259 RVA: 0x001CB4B8 File Offset: 0x001C96B8
	public virtual bool CollisionDamageEnabled()
	{
		return true;
	}

	// Token: 0x06004F24 RID: 20260 RVA: 0x001CB4BC File Offset: 0x001C96BC
	public void ProcessCollision(Collision collision)
	{
		if (base.isClient)
		{
			return;
		}
		if (!this.CollisionDamageEnabled())
		{
			return;
		}
		if (Time.time < this.nextDamageTime)
		{
			return;
		}
		float magnitude = collision.relativeVelocity.magnitude;
		if (collision.gameObject)
		{
			if ((1 << collision.collider.gameObject.layer & 1218543873) <= 0)
			{
				return;
			}
			global::BaseEntity entity = collision.GetEntity();
			if (entity != null && (entity is global::Parachute || entity is global::RidableHorse || entity is global::MagnetCrane))
			{
				return;
			}
		}
		float num = Mathf.InverseLerp(7f, 30f, magnitude);
		if (num > 0f)
		{
			this.pendingImpactDamage += Mathf.Max(num, 0.05f);
			if (Vector3.Dot(base.transform.up, Vector3.up) < 0.5f)
			{
				this.pendingImpactDamage *= 5f;
			}
			if (Time.time > this.nextEffectTime)
			{
				this.nextEffectTime = Time.time + 0.25f;
				if (this.crashEffect.isValid)
				{
					Vector3 point = collision.GetContact(0).point;
					base.TryShowCollisionFX(point);
				}
			}
			this.rigidBody.AddForceAtPosition(collision.GetContact(0).normal * (1f + 3f * num), collision.GetContact(0).point, ForceMode.VelocityChange);
			this.nextDamageTime = Time.time + 0.333f;
			base.Invoke(new Action(this.DelayedImpactDamage), 0.015f);
		}
	}

	// Token: 0x06004F25 RID: 20261 RVA: 0x001CB65C File Offset: 0x001C985C
	public override global::GameObjectRef GetCollisionFX()
	{
		return this.crashEffect;
	}

	// Token: 0x06004F26 RID: 20262 RVA: 0x001CB664 File Offset: 0x001C9864
	public void OnCollisionEnter(Collision collision)
	{
		this.ProcessCollision(collision);
	}

	// Token: 0x06004F27 RID: 20263 RVA: 0x001CB670 File Offset: 0x001C9870
	public override void OnDied(global::HitInfo info)
	{
		if (base.isClient)
		{
			base.OnDied(info);
			return;
		}
		if (this.explosionEffect.isValid)
		{
			global::Effect.server.Run(this.explosionEffect.resourcePath, base.transform.position, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
		Vector3 vector = this.rigidBody.velocity * 0.25f;
		List<global::ServerGib> list = null;
		if (this.serverGibs.isValid)
		{
			GameObject gibSource = this.serverGibs.Get().GetComponent<global::ServerGib>()._gibSource;
			list = global::ServerGib.CreateGibs(this.serverGibs.resourcePath, base.gameObject, gibSource, vector, 3f);
		}
		Vector3 vector2 = base.CenterPoint();
		if (this.fireBall.isValid && !this.InSafeZone())
		{
			for (int i = 0; i < 12; i++)
			{
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireBall.resourcePath, vector2, base.transform.rotation, true);
				if (baseEntity)
				{
					float minInclusive = 3f;
					float maxInclusive = 10f;
					Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
					onUnitSphere.Normalize();
					float num = UnityEngine.Random.Range(0.5f, 4f);
					RaycastHit raycastHit;
					bool flag = Physics.Raycast(vector2, onUnitSphere, out raycastHit, num, 1218652417);
					Vector3 vector3 = raycastHit.point;
					if (!flag)
					{
						vector3 = vector2 + onUnitSphere * num;
					}
					vector3 -= onUnitSphere * 0.5f;
					baseEntity.transform.position = vector3;
					Collider component = baseEntity.GetComponent<Collider>();
					baseEntity.Spawn();
					baseEntity.SetVelocity(vector + onUnitSphere * UnityEngine.Random.Range(minInclusive, maxInclusive));
					if (list != null)
					{
						foreach (global::ServerGib serverGib in list)
						{
							Physics.IgnoreCollision(component, serverGib.GetCollider(), true);
						}
					}
				}
			}
		}
		global::SeismicSensor.Notify(base.transform.position, 1);
		base.OnDied(info);
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x001CB894 File Offset: 0x001C9A94
	public virtual bool IsValidHomingTarget()
	{
		object obj = Interface.CallHook("CanBeHomingTargeted", this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x001CB918 File Offset: 0x001C9B18
	[CompilerGenerated]
	internal static float <PilotInput>g__MouseToBinary|32_0(float amount)
	{
		return Mathf.Clamp(amount, -1f, 1f);
	}

	// Token: 0x04003CEE RID: 15598
	[Header("Helicopter")]
	[SerializeField]
	public float engineThrustMax;

	// Token: 0x04003CEF RID: 15599
	[SerializeField]
	public Vector3 torqueScale;

	// Token: 0x04003CF0 RID: 15600
	[SerializeField]
	protected Transform com;

	// Token: 0x04003CF1 RID: 15601
	[SerializeField]
	public GameObject[] killTriggers;

	// Token: 0x04003CF2 RID: 15602
	[SerializeField]
	protected global::BaseHelicopter.GroundEffect[] groundEffects;

	// Token: 0x04003CF3 RID: 15603
	[SerializeField]
	public global::GameObjectRef serverGibs;

	// Token: 0x04003CF4 RID: 15604
	[SerializeField]
	public global::GameObjectRef explosionEffect;

	// Token: 0x04003CF5 RID: 15605
	[SerializeField]
	public global::GameObjectRef fireBall;

	// Token: 0x04003CF6 RID: 15606
	[SerializeField]
	public global::GameObjectRef crashEffect;

	// Token: 0x04003CF7 RID: 15607
	[Tooltip("Lower values mean more lift is produced at high angles.")]
	[SerializeField]
	[Range(0.1f, 0.95f)]
	public float liftDotMax = 0.75f;

	// Token: 0x04003CF8 RID: 15608
	[Range(0.1f, 0.95f)]
	[SerializeField]
	public float altForceDotMin = 0.85f;

	// Token: 0x04003CF9 RID: 15609
	[Range(0.1f, 0.95f)]
	[SerializeField]
	public float liftFraction = 0.25f;

	// Token: 0x04003CFA RID: 15610
	[SerializeField]
	public float thrustLerpSpeed = 1f;

	// Token: 0x04003CFB RID: 15611
	public const global::BaseEntity.Flags Flag_InternalLights = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04003CFC RID: 15612
	public float currentThrottle;

	// Token: 0x04003CFD RID: 15613
	public float avgThrust;

	// Token: 0x04003CFE RID: 15614
	public float avgTerrainHeight;

	// Token: 0x04003D00 RID: 15616
	public global::BaseHelicopter.HelicopterInputState currentInputState = new global::BaseHelicopter.HelicopterInputState();

	// Token: 0x04003D01 RID: 15617
	public float lastPlayerInputTime;

	// Token: 0x04003D02 RID: 15618
	public float hoverForceScale = 0.99f;

	// Token: 0x04003D03 RID: 15619
	public Vector3 damageTorque;

	// Token: 0x04003D04 RID: 15620
	public float nextDamageTime;

	// Token: 0x04003D05 RID: 15621
	public float nextEffectTime;

	// Token: 0x04003D06 RID: 15622
	public float pendingImpactDamage;

	// Token: 0x02000975 RID: 2421
	[Serializable]
	protected class GroundEffect
	{
		// Token: 0x04003D07 RID: 15623
		public ParticleSystem effect;

		// Token: 0x04003D08 RID: 15624
		public Transform groundPoint;
	}

	// Token: 0x02000976 RID: 2422
	public class HelicopterInputState
	{
		// Token: 0x06004F2C RID: 20268 RVA: 0x001CB934 File Offset: 0x001C9B34
		public void Reset()
		{
			this.throttle = 0f;
			this.roll = 0f;
			this.yaw = 0f;
			this.pitch = 0f;
			this.groundControl = false;
		}

		// Token: 0x04003D09 RID: 15625
		public float throttle;

		// Token: 0x04003D0A RID: 15626
		public float roll;

		// Token: 0x04003D0B RID: 15627
		public float yaw;

		// Token: 0x04003D0C RID: 15628
		public float pitch;

		// Token: 0x04003D0D RID: 15629
		public bool groundControl;
	}
}
