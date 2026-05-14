using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x0200088C RID: 2188
public class FlameTurret : global::StorageContainer
{
	// Token: 0x06004A30 RID: 18992 RVA: 0x001B0E38 File Offset: 0x001AF038
	public void MovementUpdate()
	{
		float num = Time.realtimeSinceStartup - this.lastMovementUpdate;
		this.lastMovementUpdate = Time.realtimeSinceStartup;
		this.aimDir += new Vector3(0f, num * this.GetSpinSpeed(), 0f) * (float)this.turnDir;
		if (this.aimDir.y >= this.arc || this.aimDir.y <= -this.arc)
		{
			this.turnDir *= -1;
			this.aimDir.y = Mathf.Clamp(this.aimDir.y, -this.arc, this.arc);
		}
		if (base.isServer)
		{
			global::FlameTurret.updateFlameTurretQueueServer.Add(this);
		}
	}

	// Token: 0x06004A31 RID: 18993 RVA: 0x001B0F04 File Offset: 0x001AF104
	public float GetSpinSpeed()
	{
		return (float)(this.IsTriggered() ? 180 : 45);
	}

	// Token: 0x06004A32 RID: 18994 RVA: 0x001B0F18 File Offset: 0x001AF118
	public bool IsTriggered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x06004A33 RID: 18995 RVA: 0x001B0F28 File Offset: 0x001AF128
	public Vector3 GetEyePosition()
	{
		return this.eyeTransform.position;
	}

	// Token: 0x06004A34 RID: 18996 RVA: 0x001B0F38 File Offset: 0x001AF138
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !this.IsTriggered() && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x06004A35 RID: 18997 RVA: 0x001B0F4C File Offset: 0x001AF14C
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.MovementUpdate), 0f, 0.1f);
	}

	// Token: 0x06004A36 RID: 18998 RVA: 0x001B0F70 File Offset: 0x001AF170
	public void ServerThink()
	{
		if (base.isClient)
		{
			return;
		}
		bool flag = this.IsTriggered();
		float delta = Time.realtimeSinceStartup - this.lastServerThink;
		this.lastServerThink = Time.realtimeSinceStartup;
		if (this.IsTriggered() && (Time.realtimeSinceStartup - this.triggeredTime > this.triggeredDuration || !this.HasFuel()))
		{
			this.SetTriggered(false);
		}
		if (!this.IsTriggered() && this.HasFuel() && this.CheckTrigger())
		{
			this.SetTriggered(true);
			global::Effect.server.Run(this.triggeredEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (flag != this.IsTriggered())
		{
			base.SendNetworkUpdateImmediate();
		}
		if (this.IsTriggered())
		{
			this.DoFlame(delta);
		}
	}

	// Token: 0x06004A37 RID: 18999 RVA: 0x001B1030 File Offset: 0x001AF230
	public void SetTriggered(bool triggered)
	{
		if (triggered && this.HasFuel())
		{
			this.triggeredTime = Time.realtimeSinceStartup;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, triggered && this.HasFuel(), false, true);
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x001B1064 File Offset: 0x001AF264
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		if (info.damageTypes.IsMeleeType())
		{
			this.SetTriggered(true);
		}
		base.OnAttacked(info);
	}

	// Token: 0x06004A39 RID: 19001 RVA: 0x001B108C File Offset: 0x001AF28C
	public bool CheckTrigger()
	{
		if (Time.realtimeSinceStartup < this.nextTriggerCheckTime)
		{
			return false;
		}
		this.nextTriggerCheckTime = Time.realtimeSinceStartup + 1f / this.triggerCheckRate;
		List<RaycastHit> list = null;
		bool result;
		try
		{
			HashSet<global::BaseEntity> entityContents = this.trigger.entityContents;
			if (entityContents == null || entityContents.Count == 0)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				bool flag2 = false;
				global::BuildingPrivlidge buildingPrivlidge = null;
				foreach (global::BaseEntity baseEntity in entityContents)
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (!(basePlayer == null) && !basePlayer.IsSleeping() && basePlayer.IsAlive() && basePlayer.transform.position.y <= this.GetEyePosition().y + 0.5f)
					{
						object obj = Interface.CallHook("CanBeTargeted", basePlayer, this);
						if (obj is bool)
						{
							if (list != null)
							{
								Pool.FreeUnmanaged<RaycastHit>(ref list);
							}
							return (bool)obj;
						}
						if (!flag2)
						{
							flag2 = true;
							buildingPrivlidge = this.GetCachedTc();
						}
						if (!(buildingPrivlidge != null) || !buildingPrivlidge.IsAuthed(basePlayer))
						{
							if (list == null)
							{
								list = Pool.Get<List<RaycastHit>>();
							}
							else
							{
								list.Clear();
							}
							global::GamePhysics.TraceAll(new Ray(basePlayer.eyes.position, (this.GetEyePosition() - basePlayer.eyes.position).normalized), 0f, list, 9f, 1218519297, QueryTriggerInteraction.UseGlobal, null);
							for (int i = 0; i < list.Count; i++)
							{
								global::BaseEntity entity = list[i].GetEntity();
								if (entity != null && (entity == this || entity.EqualNetID(this)))
								{
									flag = true;
									break;
								}
								if (!(entity != null) || entity.ShouldBlockProjectiles())
								{
									break;
								}
							}
							if (flag)
							{
								break;
							}
						}
					}
				}
				result = flag;
			}
		}
		finally
		{
			if (list != null)
			{
				Pool.FreeUnmanaged<RaycastHit>(ref list);
			}
		}
		return result;
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x001B12B8 File Offset: 0x001AF4B8
	private global::BuildingPrivlidge GetCachedTc()
	{
		if (this._cachedTc != null && this._cachedTc.IsDestroyed)
		{
			this._cachedTc = null;
		}
		if (this._cachedTc == null || Time.realtimeSinceStartup > this._cacheTimeout)
		{
			this._cachedTc = null;
			global::BuildingManager.Building building = base.GetBuilding();
			if (building != null)
			{
				this._cachedTc = building.GetDominatingBuildingPrivilege();
			}
			if (this._cachedTc == null)
			{
				return base.GetNearestBuildingPrivilege(true, 3f);
			}
			this._cacheTimeout = Time.realtimeSinceStartup + 3f;
		}
		return this._cachedTc;
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x001B1354 File Offset: 0x001AF554
	public override void OnDied(global::HitInfo info)
	{
		float num = (float)this.GetFuelAmount() / 500f;
		global::DamageUtil.RadiusDamage(this, base.LookupPrefab(), this.GetEyePosition(), 2f, 6f, this.damagePerSec, 133120, true, false, false, false, null, false, true);
		global::SeismicSensor.Notify(this.GetEyePosition(), 1);
		global::Effect.server.Run(this.explosionEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		int num2 = Mathf.CeilToInt(Mathf.Clamp(num * 8f, 1f, 8f));
		for (int i = 0; i < num2; i++)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireballPrefab.resourcePath, base.transform.position, base.transform.rotation, true);
			if (baseEntity)
			{
				Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
				baseEntity.transform.position = base.transform.position + new Vector3(0f, 1.5f, 0f) + onUnitSphere * UnityEngine.Random.Range(-1f, 1f);
				baseEntity.Spawn();
				baseEntity.SetVelocity(onUnitSphere * (float)UnityEngine.Random.Range(3, 10));
			}
		}
		base.OnDied(info);
	}

	// Token: 0x06004A3C RID: 19004 RVA: 0x001B14A0 File Offset: 0x001AF6A0
	public int GetFuelAmount()
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return 0;
		}
		return slot.amount;
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x001B14D0 File Offset: 0x001AF6D0
	public bool HasFuel()
	{
		return this.GetFuelAmount() > 0;
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x001B14DC File Offset: 0x001AF6DC
	public bool UseFuel(float seconds)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return false;
		}
		this.pendingFuel += seconds * this.fuelPerSec;
		if (this.pendingFuel >= 1f)
		{
			int num = Mathf.FloorToInt(this.pendingFuel);
			slot.UseItem(num);
			Facepunch.Rust.Analytics.Azure.AddPendingItems(this, slot.info.shortname, num, "flame_turret", true, false);
			this.pendingFuel -= (float)num;
		}
		return true;
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x001B1564 File Offset: 0x001AF764
	public void DoFlame(float delta)
	{
		if (!this.UseFuel(delta))
		{
			return;
		}
		Ray ray = new Ray(this.GetEyePosition(), base.transform.TransformDirection(Quaternion.Euler(this.aimDir) * Vector3.forward));
		Vector3 origin = ray.origin;
		RaycastHit raycastHit;
		bool flag = Physics.SphereCast(ray, 0.4f, out raycastHit, this.flameRange, 1218652417);
		if (!flag)
		{
			raycastHit.point = origin + ray.direction * this.flameRange;
		}
		float amount = this.damagePerSec[0].amount;
		this.damagePerSec[0].amount = amount * delta;
		global::DamageUtil.RadiusDamage(this, base.LookupPrefab(), raycastHit.point - ray.direction * 0.1f, this.flameRadius * 0.5f, this.flameRadius, this.damagePerSec, 2230272, true, false, false, false, null, false, true);
		global::DamageUtil.RadiusDamage(this, base.LookupPrefab(), base.transform.position + new Vector3(0f, 1.25f, 0f), 0.25f, 0.25f, this.damagePerSec, 133120, false, false, false, false, null, false, true);
		this.damagePerSec[0].amount = amount;
		if (Time.realtimeSinceStartup >= this.nextFireballTime)
		{
			this.nextFireballTime = Time.realtimeSinceStartup + UnityEngine.Random.Range(1f, 2f);
			Vector3 a = (UnityEngine.Random.Range(0, 10) <= 7 && flag) ? raycastHit.point : (ray.origin + ray.direction * (flag ? raycastHit.distance : this.flameRange) * UnityEngine.Random.Range(0.4f, 1f));
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireballPrefab.resourcePath, a - ray.direction * 0.25f, default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.creatorEntity = this;
				baseEntity.Spawn();
			}
		}
	}

	// Token: 0x040036B1 RID: 14001
	public Transform upper;

	// Token: 0x040036B2 RID: 14002
	public float arc = 45f;

	// Token: 0x040036B3 RID: 14003
	public float triggeredDuration = 5f;

	// Token: 0x040036B4 RID: 14004
	public float flameRange = 7f;

	// Token: 0x040036B5 RID: 14005
	public float flameRadius = 4f;

	// Token: 0x040036B6 RID: 14006
	public float fuelPerSec = 1f;

	// Token: 0x040036B7 RID: 14007
	public Transform eyeTransform;

	// Token: 0x040036B8 RID: 14008
	public List<Rust.DamageTypeEntry> damagePerSec;

	// Token: 0x040036B9 RID: 14009
	public global::GameObjectRef triggeredEffect;

	// Token: 0x040036BA RID: 14010
	public global::GameObjectRef fireballPrefab;

	// Token: 0x040036BB RID: 14011
	public global::GameObjectRef explosionEffect;

	// Token: 0x040036BC RID: 14012
	public global::TargetTrigger trigger;

	// Token: 0x040036BD RID: 14013
	public const global::BaseEntity.Flags Flag_Triggered = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040036BE RID: 14014
	private int turnDir = 1;

	// Token: 0x040036BF RID: 14015
	private Vector3 aimDir;

	// Token: 0x040036C0 RID: 14016
	private float lastMovementUpdate;

	// Token: 0x040036C1 RID: 14017
	private float nextFireballTime;

	// Token: 0x040036C2 RID: 14018
	private float triggeredTime;

	// Token: 0x040036C3 RID: 14019
	private float lastServerThink;

	// Token: 0x040036C4 RID: 14020
	private float triggerCheckRate = 2f;

	// Token: 0x040036C5 RID: 14021
	private float nextTriggerCheckTime;

	// Token: 0x040036C6 RID: 14022
	private global::BuildingPrivlidge _cachedTc;

	// Token: 0x040036C7 RID: 14023
	private float _cacheTimeout;

	// Token: 0x040036C8 RID: 14024
	private float pendingFuel;

	// Token: 0x040036C9 RID: 14025
	public static global::FlameTurret.UpdateFlameTurretWorkQueue updateFlameTurretQueueServer = new global::FlameTurret.UpdateFlameTurretWorkQueue();

	// Token: 0x0200088D RID: 2189
	public class UpdateFlameTurretWorkQueue : ObjectWorkQueue<global::FlameTurret>
	{
		// Token: 0x06004A42 RID: 19010 RVA: 0x001B1800 File Offset: 0x001AFA00
		protected override void RunJob(global::FlameTurret entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.ServerThink();
		}

		// Token: 0x06004A43 RID: 19011 RVA: 0x001B1814 File Offset: 0x001AFA14
		protected override bool ShouldAdd(global::FlameTurret entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
