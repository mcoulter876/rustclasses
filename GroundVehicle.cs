using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x0200096F RID: 2415
public abstract class GroundVehicle : global::BaseVehicle, global::IEngineControllerUser, IEntity, global::TriggerHurtNotChild.IHurtTriggerUser
{
	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x06004EDD RID: 20189 RVA: 0x001CA60C File Offset: 0x001C880C
	// (set) Token: 0x06004EDE RID: 20190 RVA: 0x001CA614 File Offset: 0x001C8814
	public Vector3 Velocity { get; protected set; }

	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x06004EDF RID: 20191
	public abstract float DriveWheelVelocity { get; }

	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x06004EE0 RID: 20192 RVA: 0x001CA620 File Offset: 0x001C8820
	public bool LightsAreOn
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
	}

	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x06004EE1 RID: 20193 RVA: 0x001CA630 File Offset: 0x001C8830
	public global::VehicleEngineController<global::GroundVehicle>.EngineState CurEngineState
	{
		get
		{
			return this.engineController.CurEngineState;
		}
	}

	// Token: 0x06004EE2 RID: 20194 RVA: 0x001CA640 File Offset: 0x001C8840
	public override void InitShared()
	{
		base.InitShared();
		this.CreateEngineController();
	}

	// Token: 0x06004EE3 RID: 20195 RVA: 0x001CA650 File Offset: 0x001C8850
	protected virtual void CreateEngineController()
	{
		this.engineController = new global::VehicleEngineController<global::GroundVehicle>(this, this.CreateFuelSystem(), base.isServer, this.engineStartupTime, this.waterloggedPoint, global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06004EE4 RID: 20196 RVA: 0x001CA67C File Offset: 0x001C887C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old == next)
		{
			return;
		}
		if (base.isServer)
		{
			this.ServerFlagsChanged(old, next);
		}
	}

	// Token: 0x06004EE5 RID: 20197 RVA: 0x001CA69C File Offset: 0x001C889C
	public override float GetSpeed()
	{
		if (base.IsStationary())
		{
			return 0f;
		}
		return Vector3.Dot(this.Velocity, base.transform.forward);
	}

	// Token: 0x06004EE6 RID: 20198
	public abstract float GetMaxForwardSpeed();

	// Token: 0x06004EE7 RID: 20199
	public abstract float GetThrottleInput();

	// Token: 0x06004EE8 RID: 20200
	public abstract float GetBrakeInput();

	// Token: 0x06004EE9 RID: 20201 RVA: 0x001CA6C4 File Offset: 0x001C88C4
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && !pusher.isMounted && !pusher.IsSwimming() && !pusher.IsStandingOnEntity(this, 8192);
	}

	// Token: 0x06004EEA RID: 20202 RVA: 0x001CA6F4 File Offset: 0x001C88F4
	protected virtual global::IFuelSystem CreateFuelSystem()
	{
		return new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
	}

	// Token: 0x06004EEB RID: 20203 RVA: 0x001CA710 File Offset: 0x001C8910
	public override void ServerInit()
	{
		base.ServerInit();
		this.timeSinceDragModSet = default(TimeSince);
		this.timeSinceDragModSet = float.MaxValue;
	}

	// Token: 0x06004EEC RID: 20204
	public abstract void OnEngineStartFailed();

	// Token: 0x06004EED RID: 20205
	public abstract bool MeetsEngineRequirements();

	// Token: 0x06004EEE RID: 20206 RVA: 0x001CA734 File Offset: 0x001C8934
	protected virtual void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
	}

	// Token: 0x06004EEF RID: 20207 RVA: 0x001CA738 File Offset: 0x001C8938
	protected void OnCollisionEnter(Collision collision)
	{
		if (base.isServer)
		{
			this.ProcessCollision(collision, this.rigidBody);
		}
	}

	// Token: 0x06004EF0 RID: 20208 RVA: 0x001CA750 File Offset: 0x001C8950
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("GroundVehicle.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (base.IsMovingOrOn)
			{
				this.Velocity = base.GetLocalVelocity();
			}
			else
			{
				this.Velocity = Vector3.zero;
			}
			if (this.LightsAreOn && !this.AnyMounted())
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
			}
			if (Time.time >= this.nextCollisionDamageTime)
			{
				this.nextCollisionDamageTime = Time.time + 0.33f;
				foreach (KeyValuePair<global::BaseEntity, float> keyValuePair in this.damageSinceLastTick)
				{
					this.DoCollisionDamage(keyValuePair.Key, keyValuePair.Value);
				}
				this.damageSinceLastTick.Clear();
			}
		}
	}

	// Token: 0x06004EF1 RID: 20209 RVA: 0x001CA844 File Offset: 0x001C8A44
	public override void LightToggle(global::BasePlayer player)
	{
		if (!base.IsDriver(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !this.LightsAreOn, false, true);
	}

	// Token: 0x06004EF2 RID: 20210 RVA: 0x001CA868 File Offset: 0x001C8A68
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return Mathf.Abs(this.GetSpeed()) * 1f;
	}

	// Token: 0x06004EF3 RID: 20211 RVA: 0x001CA87C File Offset: 0x001C8A7C
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
		if (base.isClient)
		{
			return;
		}
		if (hurtEntity.IsDestroyed)
		{
			return;
		}
		Vector3 a = hurtEntity.GetLocalVelocity() - this.Velocity;
		Vector3 position = base.ClosestPoint(hurtEntity.transform.position);
		Vector3 a2 = Mathf.Min(hurtEntity.RealisticMass, this.RealisticMass) * a;
		this.rigidBody.AddForceAtPosition(a2 * 1.25f, position, ForceMode.Impulse);
		if (this.secondaryRigidbody != null)
		{
			this.secondaryRigidbody.AddForceAtPosition(a2 * 1.25f, position, ForceMode.Impulse);
		}
		this.QueueCollisionDamage(this, a2.magnitude * 0.1f / Time.deltaTime);
		this.SetTempDrag(2.25f, 1f);
	}

	// Token: 0x06004EF4 RID: 20212 RVA: 0x001CA940 File Offset: 0x001C8B40
	private float QueueCollisionDamage(global::BaseEntity hitEntity, float forceMagnitude)
	{
		float num = Mathf.InverseLerp(this.minCollisionDamageForce, this.maxCollisionDamageForce, forceMagnitude);
		if (num > 0f)
		{
			float num2 = Mathf.Lerp(1f, 200f, num) * this.collisionDamageMultiplier;
			float num3;
			if (this.damageSinceLastTick.TryGetValue(hitEntity, out num3))
			{
				if (num3 < num2)
				{
					this.damageSinceLastTick[hitEntity] = num2;
				}
			}
			else
			{
				this.damageSinceLastTick[hitEntity] = num2;
			}
		}
		return num;
	}

	// Token: 0x06004EF5 RID: 20213 RVA: 0x001CA9B4 File Offset: 0x001C8BB4
	protected virtual void DoCollisionDamage(global::BaseEntity hitEntity, float damage)
	{
		base.Hurt(damage, Rust.DamageType.Collision, this, false);
	}

	// Token: 0x06004EF6 RID: 20214 RVA: 0x001CA9C4 File Offset: 0x001C8BC4
	protected virtual void ProcessCollision(Collision collision, Rigidbody ourRigidbody)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		ContactPoint contact = collision.GetContact(0);
		global::BaseEntity baseEntity = null;
		if (contact.otherCollider.attachedRigidbody == ourRigidbody)
		{
			baseEntity = contact.otherCollider.ToBaseEntity(false);
		}
		else if (contact.thisCollider.attachedRigidbody == ourRigidbody)
		{
			baseEntity = contact.thisCollider.ToBaseEntity(false);
		}
		if (baseEntity != null)
		{
			Vector3 impulse = collision.impulse;
			impulse.y *= 0.5f;
			float num = impulse.magnitude / Time.fixedDeltaTime;
			if (collision.gameObject.ToBaseEntity(false) is global::RidableHorse)
			{
				num *= 0.5f;
			}
			if (this.QueueCollisionDamage(baseEntity, num) > 0f)
			{
				base.TryShowCollisionFX(collision);
			}
		}
	}

	// Token: 0x06004EF7 RID: 20215 RVA: 0x001CAAA8 File Offset: 0x001C8CA8
	public override global::GameObjectRef GetCollisionFX()
	{
		return this.collisionEffect;
	}

	// Token: 0x06004EF8 RID: 20216 RVA: 0x001CAAB0 File Offset: 0x001C8CB0
	public virtual float GetModifiedDrag()
	{
		return (1f - Mathf.InverseLerp(0f, this.dragModDuration, this.timeSinceDragModSet)) * this.dragMod;
	}

	// Token: 0x06004EF9 RID: 20217 RVA: 0x001CAADC File Offset: 0x001C8CDC
	public override global::IFuelSystem GetFuelSystem()
	{
		global::VehicleEngineController<global::GroundVehicle> vehicleEngineController = this.engineController;
		if (vehicleEngineController == null)
		{
			return null;
		}
		return vehicleEngineController.FuelSystem;
	}

	// Token: 0x06004EFA RID: 20218 RVA: 0x001CAAF0 File Offset: 0x001C8CF0
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned)
		{
			global::IFuelSystem fuelSystem = this.GetFuelSystem();
			if (fuelSystem == null)
			{
				return;
			}
			fuelSystem.CheckNewChild(child);
		}
	}

	// Token: 0x06004EFB RID: 20219 RVA: 0x001CAB1C File Offset: 0x001C8D1C
	private void SetTempDrag(float drag, float duration)
	{
		this.dragMod = Mathf.Clamp(drag, 0f, 1000f);
		this.timeSinceDragModSet = 0f;
		this.dragModDuration = duration;
	}

	// Token: 0x06004EFD RID: 20221 RVA: 0x001CAB8C File Offset: 0x001C8D8C
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06004EFE RID: 20222 RVA: 0x001CAB98 File Offset: 0x001C8D98
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x04003CAD RID: 15533
	[Header("GroundVehicle")]
	[SerializeField]
	public global::GroundVehicleAudio gvAudio;

	// Token: 0x04003CAE RID: 15534
	[SerializeField]
	private global::GameObjectRef fuelStoragePrefab;

	// Token: 0x04003CAF RID: 15535
	[SerializeField]
	public Transform waterloggedPoint;

	// Token: 0x04003CB0 RID: 15536
	[SerializeField]
	public global::GameObjectRef collisionEffect;

	// Token: 0x04003CB1 RID: 15537
	[SerializeField]
	public float engineStartupTime = 0.5f;

	// Token: 0x04003CB2 RID: 15538
	[SerializeField]
	private float minCollisionDamageForce = 20000f;

	// Token: 0x04003CB3 RID: 15539
	[SerializeField]
	private float maxCollisionDamageForce = 2500000f;

	// Token: 0x04003CB4 RID: 15540
	[SerializeField]
	private float collisionDamageMultiplier = 1f;

	// Token: 0x04003CB5 RID: 15541
	[SerializeField]
	private Rigidbody secondaryRigidbody;

	// Token: 0x04003CB7 RID: 15543
	public global::VehicleEngineController<global::GroundVehicle> engineController;

	// Token: 0x04003CB8 RID: 15544
	private Dictionary<global::BaseEntity, float> damageSinceLastTick = new Dictionary<global::BaseEntity, float>();

	// Token: 0x04003CB9 RID: 15545
	private float nextCollisionDamageTime;

	// Token: 0x04003CBA RID: 15546
	private float dragMod;

	// Token: 0x04003CBB RID: 15547
	private float dragModDuration;

	// Token: 0x04003CBC RID: 15548
	private TimeSince timeSinceDragModSet;
}
