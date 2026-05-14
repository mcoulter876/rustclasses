using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;

// Token: 0x02000935 RID: 2357
public class TimedExplosive : global::BaseEntity, global::ServerProjectile.IProjectileImpact
{
	// Token: 0x06004DCA RID: 19914 RVA: 0x001C31B4 File Offset: 0x001C13B4
	public List<Rust.DamageTypeEntry> GetDamageList(global::BaseEntity entity)
	{
		if (ConVar.Server.explosive_testing_mode)
		{
			return new List<Rust.DamageTypeEntry>
			{
				new Rust.DamageTypeEntry
				{
					amount = 1f,
					type = Rust.DamageType.Explosion
				}
			};
		}
		if (entity is global::BasePlayer && this.playerDamage != null && this.playerDamage.Count > 0)
		{
			return this.playerDamage;
		}
		return this.damageTypes;
	}

	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x06004DCB RID: 19915 RVA: 0x001C3218 File Offset: 0x001C1418
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x001C321C File Offset: 0x001C141C
	public void SetDamageScale(float scale)
	{
		foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
		{
			damageTypeEntry.amount *= scale;
		}
	}

	// Token: 0x06004DCD RID: 19917 RVA: 0x001C3274 File Offset: 0x001C1474
	public void SetCreator(global::BasePlayer ply)
	{
		this.creatorPlayer = ply;
	}

	// Token: 0x06004DCE RID: 19918 RVA: 0x001C3280 File Offset: 0x001C1480
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x001C3288 File Offset: 0x001C1488
	public override void ServerInit()
	{
		this.lastBounceTime = UnityEngine.Time.time;
		base.ServerInit();
		this.SetFuse(this.GetRandomTimerTime());
		if (base.transform.HasComponent<Collider>())
		{
			base.ReceiveCollisionMessages(true);
		}
		if (this.waterCausesExplosion || this.AlwaysRunWaterCheck)
		{
			base.InvokeRepeating(new Action(this.WaterCheck), 0f, 0.5f);
		}
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x06004DD0 RID: 19920 RVA: 0x001C32F4 File Offset: 0x001C14F4
	protected virtual bool AlwaysRunWaterCheck
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004DD1 RID: 19921 RVA: 0x001C32F8 File Offset: 0x001C14F8
	public virtual void WaterCheck()
	{
		if (this.waterCausesExplosion && this.WaterFactor() >= 0.5f)
		{
			this.Explode();
			Debug.Log("water explode");
		}
	}

	// Token: 0x06004DD2 RID: 19922 RVA: 0x001C3320 File Offset: 0x001C1520
	public virtual void SetFuse(float fuseLength)
	{
		if (base.isServer)
		{
			object obj = Interface.CallHook("OnExplosiveFuseSet", this, fuseLength);
			if (obj is float)
			{
				fuseLength = (float)obj;
			}
			base.Invoke(new Action(this.Explode), fuseLength);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		}
	}

	// Token: 0x06004DD3 RID: 19923 RVA: 0x001C337C File Offset: 0x001C157C
	public virtual float GetRandomTimerTime()
	{
		return UnityEngine.Random.Range(this.timerAmountMin, this.timerAmountMax);
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x001C3390 File Offset: 0x001C1590
	public virtual void ProjectileImpact(RaycastHit info, Vector3 rayOrigin)
	{
		this.hitNormal = new Vector3?(info.normal);
		this.Explode();
	}

	// Token: 0x06004DD5 RID: 19925 RVA: 0x001C33AC File Offset: 0x001C15AC
	public void ForceExplode()
	{
		global::DudTimedExplosive dudTimedExplosive = this as global::DudTimedExplosive;
		if (dudTimedExplosive != null)
		{
			dudTimedExplosive.dudChance = 0f;
		}
		global::RFTimedExplosive rftimedExplosive = this as global::RFTimedExplosive;
		if (rftimedExplosive != null)
		{
			rftimedExplosive.DisarmRF();
		}
		this.Explode();
	}

	// Token: 0x06004DD6 RID: 19926 RVA: 0x001C33E4 File Offset: 0x001C15E4
	public virtual void Explode()
	{
		this.Explode(base.PivotPoint());
	}

	// Token: 0x06004DD7 RID: 19927 RVA: 0x001C33F4 File Offset: 0x001C15F4
	private Vector3 GetExplosionNormal()
	{
		Vector3 result;
		if (this.explosionUsesForward)
		{
			result = base.transform.forward;
		}
		else if (this.explosionMatchesOrientation)
		{
			Quaternion rotation = base.transform.rotation;
			Vector3 forward = Vector3.forward;
			result = rotation * forward;
		}
		else if (this.explosionMatchesVelocity)
		{
			result = this.rbVelocityBeforeCollision.normalized;
		}
		else if (this.explosionMatchesInverseVelocity)
		{
			result = -this.rbVelocityBeforeCollision.normalized;
		}
		else
		{
			result = Vector3.up;
		}
		if (this.explosionMatchesNormal && this.hitNormal != null)
		{
			result = this.hitNormal.Value;
		}
		return result;
	}

	// Token: 0x06004DD8 RID: 19928 RVA: 0x001C3494 File Offset: 0x001C1694
	public virtual void Explode(Vector3 explosionFxPos)
	{
		Facepunch.Rust.Analytics.Azure.OnExplosion(this);
		Collider component = base.GetComponent<Collider>();
		if (component)
		{
			component.enabled = false;
		}
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(explosionFxPos - new Vector3(0f, 0.25f, 0f), true, true, null);
		if (this.underwaterExplosionEffect.isValid && waterInfo.isValid && waterInfo.currentDepth >= this.underwaterExplosionDepth)
		{
			global::Effect.server.Run(this.underwaterExplosionEffect.resourcePath, explosionFxPos, this.GetExplosionNormal(), null, true, null, 0, global::Effect.Type.Generic);
		}
		else if (this.explosionEffect.isValid)
		{
			Vector3 vector = explosionFxPos;
			if (this.explosionOffsetMode == global::TimedExplosive.ExplosionEffectOffsetMode.Local)
			{
				Vector3 b = base.transform.TransformPoint(this.explosionEffectOffset) - base.transform.position;
				vector += b;
			}
			if (this.explosionOffsetMode == global::TimedExplosive.ExplosionEffectOffsetMode.World)
			{
				vector += this.explosionEffectOffset;
			}
			global::Effect.server.Run(this.explosionEffect.resourcePath, vector, this.GetExplosionNormal(), null, true, null, 0, global::Effect.Type.Generic);
		}
		if (this.watersurfaceExplosionEffect.isValid && waterInfo.isValid && waterInfo.overallDepth >= this.watersurfaceExplosionDepth.x && waterInfo.currentDepth <= this.watersurfaceExplosionDepth.y)
		{
			global::Effect.server.Run(this.watersurfaceExplosionEffect.resourcePath, explosionFxPos.WithY(waterInfo.surfaceLevel), this.GetExplosionNormal(), null, true, null, 0, global::Effect.Type.Generic);
		}
		if (this.GetDamageList(null).Count > 0)
		{
			if (Interface.CallHook("OnTimedExplosiveExplode", this, explosionFxPos) != null)
			{
				return;
			}
			Vector3 vector2 = this.ExplosionCenter();
			if (this.onlyDamageParent)
			{
				int num = 166144;
				if (!ConVar.AntiHack.explosive_vehicle_parent_damage_deployables && this.parentEntity.Get(true) is global::BaseVehicle)
				{
					num &= -257;
				}
				global::DamageUtil.RadiusDamage(this.creatorEntity, base.LookupPrefab(), vector2, this.minExplosionRadius, this.explosionRadius, this.GetDamageList(null), num, true, this.IgnoreAI, false, false, this.playerDamage, false, false);
				global::BaseEntity parentEntity = base.GetParentEntity();
				global::BaseCombatEntity baseCombatEntity = parentEntity as global::BaseCombatEntity;
				while (baseCombatEntity == null && parentEntity != null && parentEntity.HasParent())
				{
					parentEntity = parentEntity.GetParentEntity();
					baseCombatEntity = (parentEntity as global::BaseCombatEntity);
				}
				if (parentEntity == null || !parentEntity.gameObject.IsOnLayer(Rust.Layer.Construction))
				{
					List<global::BuildingBlock> list = Facepunch.Pool.Get<List<global::BuildingBlock>>();
					global::Vis.Entities<global::BuildingBlock>(vector2, this.explosionRadius, list, 2097152, QueryTriggerInteraction.Ignore);
					global::BuildingBlock buildingBlock = null;
					float num2 = float.PositiveInfinity;
					foreach (global::BuildingBlock buildingBlock2 in list)
					{
						if (!buildingBlock2.isClient && !buildingBlock2.IsDestroyed && buildingBlock2.healthFraction > 0f)
						{
							float num3 = Vector3.Distance(buildingBlock2.ClosestPoint(vector2), vector2);
							if (num3 < num2 && buildingBlock2.IsVisible(vector2, this.explosionRadius))
							{
								buildingBlock = buildingBlock2;
								num2 = num3;
							}
						}
					}
					if (buildingBlock)
					{
						global::HitInfo hitInfo = new global::HitInfo();
						hitInfo.Initiator = this.creatorEntity;
						hitInfo.WeaponPrefab = base.LookupPrefab();
						hitInfo.damageTypes.Add(this.GetDamageList(buildingBlock));
						hitInfo.PointStart = vector2;
						hitInfo.PointEnd = buildingBlock.transform.position;
						float amount = 1f - Mathf.Clamp01((num2 - this.minExplosionRadius) / (this.explosionRadius - this.minExplosionRadius));
						hitInfo.damageTypes.ScaleAll(amount);
						buildingBlock.Hurt(hitInfo);
					}
					Facepunch.Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
				}
				if (baseCombatEntity)
				{
					global::HitInfo hitInfo2 = new global::HitInfo();
					hitInfo2.Initiator = this.creatorEntity;
					hitInfo2.WeaponPrefab = base.LookupPrefab();
					hitInfo2.damageTypes.Add(this.GetDamageList(parentEntity));
					baseCombatEntity.Hurt(hitInfo2);
				}
				else if (parentEntity != null)
				{
					global::HitInfo hitInfo3 = new global::HitInfo();
					hitInfo3.Initiator = this.creatorEntity;
					hitInfo3.WeaponPrefab = base.LookupPrefab();
					hitInfo3.damageTypes.Add(this.GetDamageList(parentEntity));
					hitInfo3.PointStart = vector2;
					hitInfo3.PointEnd = parentEntity.transform.position;
					parentEntity.OnAttacked(hitInfo3);
				}
				if (this.splashWallpaperThroughWalls)
				{
					List<global::BuildingBlock> list2 = Facepunch.Pool.Get<List<global::BuildingBlock>>();
					global::Vis.Entities<global::BuildingBlock>(vector2, 3.4f, list2, 2097152, QueryTriggerInteraction.Ignore);
					foreach (global::BuildingBlock buildingBlock3 in list2)
					{
						buildingBlock3.RemoveWallpaper(0);
						buildingBlock3.RemoveWallpaper(1);
					}
					Facepunch.Pool.FreeUnmanaged<global::BuildingBlock>(ref list2);
				}
			}
			else
			{
				global::DamageUtil.RadiusDamage(this.creatorEntity, base.LookupPrefab(), vector2, this.minExplosionRadius, this.explosionRadius, this.GetDamageList(null), 1210222849, true, this.IgnoreAI, false, false, this.playerDamage, this.splashWallpaperThroughWalls, true);
			}
			global::SeismicSensor.Notify(vector2, this.vibrationLevel);
			this.BlindAnyAI();
			SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnExplosion(this.creatorEntity, this);
		}
		if (base.IsDestroyed || base.HasFlag(global::BaseEntity.Flags.Broken))
		{
			return;
		}
		if (!ConVar.Server.explosive_testing_mode)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x06004DD9 RID: 19929 RVA: 0x001C39F0 File Offset: 0x001C1BF0
	private Vector3 ExplosionCenter()
	{
		if (this.IsStuck(false) && this.parentEntity.Get(base.isServer) is global::BaseVehicle)
		{
			OBB obb = this.WorldSpaceBounds();
			return base.CenterPoint() - obb.forward * (obb.extents.z + 0.1f);
		}
		return base.CenterPoint();
	}

	// Token: 0x06004DDA RID: 19930 RVA: 0x001C3A54 File Offset: 0x001C1C54
	private void BlindAnyAI()
	{
		if (!this.BlindAI)
		{
			return;
		}
		int brainsInSphereFast = global::BaseEntity.Query.Server.GetBrainsInSphereFast(base.transform.position, 10f, global::TimedExplosive.queryResults, null);
		for (int i = 0; i < brainsInSphereFast; i++)
		{
			global::BaseEntity baseEntity = global::TimedExplosive.queryResults[i];
			if (Vector3.Distance(base.transform.position, baseEntity.transform.position) <= this.aiBlindRange)
			{
				global::BaseAIBrain component = baseEntity.GetComponent<global::BaseAIBrain>();
				if (!(component == null))
				{
					global::BaseEntity brainBaseEntity = component.GetBrainBaseEntity();
					if (!(brainBaseEntity == null) && brainBaseEntity.IsVisible(base.CenterPoint(), float.PositiveInfinity))
					{
						float blinded = this.aiBlindDuration * component.BlindDurationMultiplier * UnityEngine.Random.Range(0.6f, 1.4f);
						component.SetBlinded(blinded);
						global::TimedExplosive.queryResults[i] = null;
					}
				}
			}
		}
	}

	// Token: 0x06004DDB RID: 19931 RVA: 0x001C3B30 File Offset: 0x001C1D30
	public void FixedUpdate()
	{
		this.CheckClippingThroughWalls();
	}

	// Token: 0x06004DDC RID: 19932 RVA: 0x001C3B38 File Offset: 0x001C1D38
	protected virtual bool ShouldBypassClippingWallCheck()
	{
		return false;
	}

	// Token: 0x06004DDD RID: 19933 RVA: 0x001C3B3C File Offset: 0x001C1D3C
	private void CheckClippingThroughWalls()
	{
		if (!this.canStick)
		{
			return;
		}
		if (this.lastPosition == default(Vector3) || !this.parentEntity.IsValid(true))
		{
			this.lastPosition = base.CenterPoint();
			return;
		}
		Vector3 vector = this.lastPosition;
		Vector3 vector2 = base.CenterPoint();
		Vector3 b = vector2 - vector;
		this.lastPosition = vector2;
		if (vector == vector2)
		{
			return;
		}
		if (!this.IsStuck(true))
		{
			return;
		}
		if (this.ShouldBypassClippingWallCheck())
		{
			return;
		}
		Ray ray = new Ray(vector, vector2 - vector);
		using (PooledList<RaycastHit> pooledList = Facepunch.Pool.Get<PooledList<RaycastHit>>())
		{
			global::GamePhysics.TraceAll(ray, 0f, pooledList, Vector3.Distance(vector2, vector), 2097152, QueryTriggerInteraction.UseGlobal, null);
			using (List<RaycastHit>.Enumerator enumerator = pooledList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetEntity() as global::BuildingBlock != null)
					{
						base.transform.position -= b;
						this.ForceExplode();
						break;
					}
				}
			}
		}
	}

	// Token: 0x06004DDE RID: 19934 RVA: 0x001C3C74 File Offset: 0x001C1E74
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (this.canStick && !this.IsStuck(false))
		{
			bool flag = true;
			if (hitEntity)
			{
				flag = this.CanStickTo(hitEntity);
				if (!flag)
				{
					Collider component = base.GetComponent<Collider>();
					if (collision.collider != null && component != null)
					{
						UnityEngine.Physics.IgnoreCollision(collision.collider, component);
					}
				}
			}
			if (flag)
			{
				this.DoCollisionStick(collision, hitEntity);
			}
		}
		if (this.explodeOnContact && !base.IsBusy())
		{
			this.hitNormal = new Vector3?(collision.contacts[0].normal);
			this.SetMotionEnabled(false);
			base.SetFlag(global::BaseEntity.Flags.Busy, true, false, false);
			base.Invoke(new Action(this.Explode), 0.015f);
			return;
		}
		this.DoBounceEffect();
	}

	// Token: 0x06004DDF RID: 19935 RVA: 0x001C3D3C File Offset: 0x001C1F3C
	public virtual bool CanStickTo(global::BaseEntity entity)
	{
		object obj = Interface.CallHook("CanExplosiveStick", this, entity);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::DecorDeployable decorDeployable;
		return !entity.TryGetComponent<global::DecorDeployable>(out decorDeployable) && !(entity is global::Drone) && !(entity is global::TravellingVendor);
	}

	// Token: 0x06004DE0 RID: 19936 RVA: 0x001C3D88 File Offset: 0x001C1F88
	private void DoBounceEffect()
	{
		if (!this.bounceEffect.isValid)
		{
			return;
		}
		if (UnityEngine.Time.time - this.lastBounceTime < 0.2f)
		{
			return;
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component && component.velocity.magnitude < 1f)
		{
			return;
		}
		if (this.bounceEffect.isValid)
		{
			global::Effect.server.Run(this.bounceEffect.resourcePath, base.transform.position, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
		this.lastBounceTime = UnityEngine.Time.time;
	}

	// Token: 0x06004DE1 RID: 19937 RVA: 0x001C3E1C File Offset: 0x001C201C
	private void DoCollisionStick(Collision collision, global::BaseEntity ent)
	{
		ContactPoint contact = collision.GetContact(0);
		this.DoStick(contact.point, contact.normal, ent, collision.collider);
	}

	// Token: 0x06004DE2 RID: 19938 RVA: 0x001C3E4C File Offset: 0x001C204C
	public virtual void SetMotionEnabled(bool wantsMotion)
	{
		Rigidbody rigidbody = base.GetComponent<Rigidbody>();
		if (wantsMotion)
		{
			if (rigidbody == null && this.hadRB)
			{
				rigidbody = base.gameObject.AddComponent<Rigidbody>();
				rigidbody.mass = this.rbMass;
				rigidbody.drag = this.rbDrag;
				rigidbody.angularDrag = this.rbAngularDrag;
				rigidbody.collisionDetectionMode = this.rbCollisionMode;
				rigidbody.useGravity = true;
				rigidbody.isKinematic = false;
				return;
			}
		}
		else if (rigidbody != null)
		{
			this.hadRB = true;
			this.rbMass = rigidbody.mass;
			this.rbDrag = rigidbody.drag;
			this.rbAngularDrag = rigidbody.angularDrag;
			this.rbCollisionMode = rigidbody.collisionDetectionMode;
			this.rbVelocityBeforeCollision = rigidbody.velocity;
			UnityEngine.Object.Destroy(rigidbody);
		}
	}

	// Token: 0x06004DE3 RID: 19939 RVA: 0x001C3F18 File Offset: 0x001C2118
	public bool IsStuck(bool bypassColliderCheck = false)
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component && !component.isKinematic)
		{
			return false;
		}
		if (!bypassColliderCheck)
		{
			Collider component2 = base.GetComponent<Collider>();
			if (component2 && component2.enabled)
			{
				return false;
			}
		}
		return this.parentEntity.IsValid(true);
	}

	// Token: 0x06004DE4 RID: 19940 RVA: 0x001C3F68 File Offset: 0x001C2168
	public void DoStick(Vector3 position, Vector3 normal, global::BaseEntity ent, Collider collider)
	{
		if (ent == null)
		{
			return;
		}
		if (ent is global::TimedExplosive)
		{
			if (!ent.HasParent())
			{
				return;
			}
			position = ent.transform.position;
			ent = ent.parentEntity.Get(true);
		}
		this.SetMotionEnabled(false);
		if (base.HasChild(ent))
		{
			return;
		}
		base.transform.position = position;
		base.transform.rotation = Quaternion.LookRotation(normal, base.transform.up);
		if (collider != null)
		{
			base.SetParent(ent, ent.FindBoneID(collider.transform), true, false);
		}
		else
		{
			base.SetParent(ent, global::StringPool.closest, true, false);
		}
		global::BaseCombatEntity baseCombatEntity = ent as global::BaseCombatEntity;
		if (baseCombatEntity != null)
		{
			baseCombatEntity.SetJustAttacked();
		}
		if (this.stickEffect.isValid)
		{
			global::Effect.server.Run(this.stickEffect.resourcePath, base.transform.position, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
		base.ReceiveCollisionMessages(false);
	}

	// Token: 0x06004DE5 RID: 19941 RVA: 0x001C4060 File Offset: 0x001C2260
	public void UnStick()
	{
		if (!base.GetParentEntity())
		{
			return;
		}
		base.SetParent(null, true, true);
		this.SetMotionEnabled(true);
		if (base.transform.HasComponent<Collider>())
		{
			base.ReceiveCollisionMessages(true);
		}
	}

	// Token: 0x06004DE6 RID: 19942 RVA: 0x001C4094 File Offset: 0x001C2294
	internal override void OnParentRemoved()
	{
		this.UnStick();
	}

	// Token: 0x06004DE7 RID: 19943 RVA: 0x001C409C File Offset: 0x001C229C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
	}

	// Token: 0x06004DE8 RID: 19944 RVA: 0x001C40A8 File Offset: 0x001C22A8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.parentEntity.IsValid(true))
		{
			this.DoStick(base.transform.position, base.transform.forward, this.parentEntity.Get(true), null);
		}
	}

	// Token: 0x06004DE9 RID: 19945 RVA: 0x001C40E8 File Offset: 0x001C22E8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.explosive != null)
		{
			this.parentEntity.uid = info.msg.explosive.parentid;
		}
	}

	// Token: 0x06004DEA RID: 19946 RVA: 0x001C411C File Offset: 0x001C231C
	public virtual void SetCollisionEnabled(bool wantsCollision)
	{
		Collider component = base.GetComponent<Collider>();
		if (component && component.enabled != wantsCollision)
		{
			component.enabled = wantsCollision;
		}
	}

	// Token: 0x04003AF7 RID: 15095
	[Header("General")]
	public float timerAmountMin = 10f;

	// Token: 0x04003AF8 RID: 15096
	public float timerAmountMax = 20f;

	// Token: 0x04003AF9 RID: 15097
	public float minExplosionRadius;

	// Token: 0x04003AFA RID: 15098
	public float explosionRadius = 10f;

	// Token: 0x04003AFB RID: 15099
	public bool explodeOnContact;

	// Token: 0x04003AFC RID: 15100
	public bool canStick;

	// Token: 0x04003AFD RID: 15101
	public bool onlyDamageParent;

	// Token: 0x04003AFE RID: 15102
	[Header("AI")]
	public bool IgnoreAI;

	// Token: 0x04003AFF RID: 15103
	public bool BlindAI;

	// Token: 0x04003B00 RID: 15104
	public float aiBlindDuration = 2.5f;

	// Token: 0x04003B01 RID: 15105
	public float aiBlindRange = 4f;

	// Token: 0x04003B02 RID: 15106
	[Header("Offsets")]
	public global::TimedExplosive.ExplosionEffectOffsetMode explosionOffsetMode;

	// Token: 0x04003B03 RID: 15107
	public Vector3 explosionEffectOffset = Vector3.zero;

	// Token: 0x04003B04 RID: 15108
	[Header("Normals")]
	public bool explosionMatchesNormal;

	// Token: 0x04003B05 RID: 15109
	public bool explosionUsesForward;

	// Token: 0x04003B06 RID: 15110
	public bool explosionMatchesOrientation;

	// Token: 0x04003B07 RID: 15111
	public bool explosionMatchesVelocity;

	// Token: 0x04003B08 RID: 15112
	public bool explosionMatchesInverseVelocity;

	// Token: 0x04003B09 RID: 15113
	[Header("Effects")]
	public global::GameObjectRef explosionEffect;

	// Token: 0x04003B0A RID: 15114
	[Tooltip("Optional: Will fall back to watersurfaceExplosionEffect or explosionEffect if not assigned.")]
	public global::GameObjectRef underwaterExplosionEffect;

	// Token: 0x04003B0B RID: 15115
	public global::GameObjectRef stickEffect;

	// Token: 0x04003B0C RID: 15116
	public global::GameObjectRef bounceEffect;

	// Token: 0x04003B0D RID: 15117
	public global::GameObjectRef watersurfaceExplosionEffect;

	// Token: 0x04003B0E RID: 15118
	[Min(0f)]
	[Header("Water")]
	public float underwaterExplosionDepth = 1f;

	// Token: 0x04003B0F RID: 15119
	[global::MinMax(0f, 100f)]
	[Tooltip("Optional: Will fall back to underwaterExplosionEffect or explosionEffect if not assigned.")]
	public global::MinMax watersurfaceExplosionDepth = new global::MinMax(0.5f, 10f);

	// Token: 0x04003B10 RID: 15120
	public bool waterCausesExplosion;

	// Token: 0x04003B11 RID: 15121
	[Header("Other")]
	public int vibrationLevel = 3;

	// Token: 0x04003B12 RID: 15122
	public List<Rust.DamageTypeEntry> damageTypes = new List<Rust.DamageTypeEntry>();

	// Token: 0x04003B13 RID: 15123
	public List<Rust.DamageTypeEntry> playerDamage = new List<Rust.DamageTypeEntry>();

	// Token: 0x04003B14 RID: 15124
	public bool splashWallpaperThroughWalls;

	// Token: 0x04003B15 RID: 15125
	[NonSerialized]
	private float lastBounceTime;

	// Token: 0x04003B16 RID: 15126
	private bool hadRB;

	// Token: 0x04003B17 RID: 15127
	private float rbMass;

	// Token: 0x04003B18 RID: 15128
	private float rbDrag;

	// Token: 0x04003B19 RID: 15129
	private float rbAngularDrag;

	// Token: 0x04003B1A RID: 15130
	private Vector3 rbVelocityBeforeCollision;

	// Token: 0x04003B1B RID: 15131
	private CollisionDetectionMode rbCollisionMode;

	// Token: 0x04003B1C RID: 15132
	[NonSerialized]
	public global::ItemOwnershipShare ItemOwnership;

	// Token: 0x04003B1D RID: 15133
	protected global::BasePlayer creatorPlayer;

	// Token: 0x04003B1E RID: 15134
	private const int parentOnlySplashDamage = 166144;

	// Token: 0x04003B1F RID: 15135
	private const int fullSplashDamage = 1210222849;

	// Token: 0x04003B20 RID: 15136
	protected Vector3? hitNormal;

	// Token: 0x04003B21 RID: 15137
	private static global::BaseEntity[] queryResults = new global::BaseEntity[64];

	// Token: 0x04003B22 RID: 15138
	private Vector3 lastPosition = Vector3.zero;

	// Token: 0x02000936 RID: 2358
	public enum ExplosionEffectOffsetMode
	{
		// Token: 0x04003B24 RID: 15140
		Local,
		// Token: 0x04003B25 RID: 15141
		World
	}
}
