using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x020001F2 RID: 498
public class GunTrap : global::StorageContainer
{
	// Token: 0x0600224B RID: 8779 RVA: 0x000D4944 File Offset: 0x000D2B44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("GunTrap.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000D4984 File Offset: 0x000D2B84
	public override string Categorize()
	{
		return "GunTrap";
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x000D498C File Offset: 0x000D2B8C
	public bool IsTriggered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x000D499C File Offset: 0x000D2B9C
	public Vector3 GetEyePosition()
	{
		return this.eyeTransform.position;
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x000D49AC File Offset: 0x000D2BAC
	public override void ServerInit()
	{
		base.ServerInit();
		global::GunTrap.updateGunTrapWorkQueue.Add(this);
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x000D49C0 File Offset: 0x000D2BC0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::GunTrap.updateGunTrapWorkQueue.Remove(this);
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x000D49D4 File Offset: 0x000D2BD4
	public void ServerThink()
	{
		if (this.IsTriggered() && Time.realtimeSinceStartup - this.triggeredTime > this.triggerCooldownDuration)
		{
			this.SetTriggered(false);
		}
		if (this.triggerCooldown > Time.realtimeSinceStartup)
		{
			return;
		}
		if (!this.CanFire())
		{
			return;
		}
		if (this.CheckTrigger())
		{
			this.SetTriggered(true);
			this.FireWeapon();
			this.triggerCooldown = Time.realtimeSinceStartup + this.triggerCooldownDuration;
		}
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x000D4A44 File Offset: 0x000D2C44
	public bool CheckTrigger()
	{
		List<RaycastHit> list = null;
		bool result;
		try
		{
			HashSet<global::BaseEntity> entityContents = this.trigger.entityContents;
			if (entityContents == null || entityContents.Count == 0)
			{
				result = false;
			}
			else if (!this.CanFire())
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
					if (!(basePlayer == null) && !basePlayer.IsSleeping() && basePlayer.IsAlive())
					{
						object obj = Interface.CallHook("CanBeTargeted", basePlayer, this);
						if (obj is bool)
						{
							flag = (bool)obj;
							break;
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

	// Token: 0x06002253 RID: 8787 RVA: 0x000D4C30 File Offset: 0x000D2E30
	public void FireWeapon()
	{
		if (!this.UseAmmo())
		{
			return;
		}
		global::Effect.server.Run(this.gun_fire_effect.resourcePath, this, global::StringPool.Get(this.muzzlePos.gameObject.name), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		for (int i = 0; i < this.numPellets; i++)
		{
			this.FireBullet();
		}
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x000D4C94 File Offset: 0x000D2E94
	public void FireBullet()
	{
		float damageAmount = 10f;
		Vector3 vector = this.muzzlePos.transform.position - this.muzzlePos.forward * 0.25f;
		Vector3 forward = this.muzzlePos.transform.forward;
		Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection((float)this.aimCone, forward, true);
		Vector3 arg = vector + modifiedAimConeDirection * 300f;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_FireGun"), arg);
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		int layerMask = 1220225793;
		global::GamePhysics.TraceAll(new Ray(vector, modifiedAimConeDirection), 0.1f, list, 300f, layerMask, QueryTriggerInteraction.UseGlobal, null);
		for (int i = 0; i < list.Count; i++)
		{
			RaycastHit hit = list[i];
			global::BaseEntity entity = hit.GetEntity();
			if (!(entity != null) || (!(entity == this) && !entity.EqualNetID(this)))
			{
				if (entity as global::BaseCombatEntity != null)
				{
					global::HitInfo info = new global::HitInfo(this, entity, Rust.DamageType.Bullet, damageAmount, hit.point);
					entity.OnAttacked(info);
					if (entity is global::BasePlayer || entity is global::BaseNpc)
					{
						global::Effect.server.ImpactEffect(new global::HitInfo
						{
							HitPositionWorld = hit.point,
							HitNormalWorld = -hit.normal,
							HitMaterial = global::StringPool.Get("Flesh")
						}, null);
					}
				}
				if (!(entity != null) || entity.ShouldBlockProjectiles())
				{
					arg = hit.point;
					return;
				}
			}
		}
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x000D4E28 File Offset: 0x000D3028
	public bool CanFire()
	{
		foreach (global::Item item in base.inventory.itemList)
		{
			if (item.info == this.ammoType && item.amount > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x000D4E9C File Offset: 0x000D309C
	public bool UseAmmo()
	{
		foreach (global::Item item in base.inventory.itemList)
		{
			if (item.info == this.ammoType && item.amount > 0)
			{
				item.UseItem(1);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x000D4F18 File Offset: 0x000D3118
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

	// Token: 0x06002258 RID: 8792 RVA: 0x000D4FB4 File Offset: 0x000D31B4
	public void SetTriggered(bool triggered)
	{
		if (triggered && this.CanFire())
		{
			this.triggeredTime = Time.realtimeSinceStartup;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, triggered && this.CanFire(), false, true);
	}

	// Token: 0x0400113F RID: 4415
	public global::GameObjectRef gun_fire_effect;

	// Token: 0x04001140 RID: 4416
	public global::GameObjectRef bulletEffect;

	// Token: 0x04001141 RID: 4417
	public global::GameObjectRef triggeredEffect;

	// Token: 0x04001142 RID: 4418
	public Transform muzzlePos;

	// Token: 0x04001143 RID: 4419
	public Transform eyeTransform;

	// Token: 0x04001144 RID: 4420
	public int numPellets = 15;

	// Token: 0x04001145 RID: 4421
	public int aimCone = 30;

	// Token: 0x04001146 RID: 4422
	public float sensorRadius = 1.25f;

	// Token: 0x04001147 RID: 4423
	public global::ItemDefinition ammoType;

	// Token: 0x04001148 RID: 4424
	public global::TargetTrigger trigger;

	// Token: 0x04001149 RID: 4425
	public const global::BaseEntity.Flags Flag_Triggered = global::BaseEntity.Flags.Reserved4;

	// Token: 0x0400114A RID: 4426
	private float triggeredTime;

	// Token: 0x0400114B RID: 4427
	private readonly float triggerCooldownDuration = 0.5f;

	// Token: 0x0400114C RID: 4428
	private float triggerCooldown;

	// Token: 0x0400114D RID: 4429
	private global::BuildingPrivlidge _cachedTc;

	// Token: 0x0400114E RID: 4430
	private float _cacheTimeout;

	// Token: 0x0400114F RID: 4431
	[ServerVar(Help = "How many milliseconds to spend on target scanning per frame")]
	public static float gun_trap_budget_ms = 0.5f;

	// Token: 0x04001150 RID: 4432
	public static global::GunTrap.GunTrapScanWorkQueue updateGunTrapWorkQueue = new global::GunTrap.GunTrapScanWorkQueue();

	// Token: 0x020001F3 RID: 499
	public class GunTrapScanWorkQueue : PersistentObjectWorkQueue<global::GunTrap>
	{
		// Token: 0x0600225B RID: 8795 RVA: 0x000D5030 File Offset: 0x000D3230
		protected override void RunJob(global::GunTrap entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.ServerThink();
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000D5044 File Offset: 0x000D3244
		protected override bool ShouldAdd(global::GunTrap entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
