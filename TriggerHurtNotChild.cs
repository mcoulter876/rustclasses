using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000B7A RID: 2938
public class TriggerHurtNotChild : global::TriggerBase, IServerComponent, global::IHurtTrigger
{
	// Token: 0x0600583E RID: 22590 RVA: 0x001F34A0 File Offset: 0x001F16A0
	public void SetSourceEntity(global::BaseEntity source)
	{
		this.SourceEntity = source;
		this.hurtTiggerUser = (source as global::TriggerHurtNotChild.IHurtTriggerUser);
	}

	// Token: 0x0600583F RID: 22591 RVA: 0x001F34B8 File Offset: 0x001F16B8
	public void ClearSourceEntity()
	{
		this.SourceEntity = null;
		this.hurtTiggerUser = null;
	}

	// Token: 0x06005840 RID: 22592 RVA: 0x001F34C8 File Offset: 0x001F16C8
	public override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		if (this.ignoreNPC && baseEntity.IsNpc)
		{
			return null;
		}
		if (!ConVar.Physics.treecollision && obj.layer == 30)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06005841 RID: 22593 RVA: 0x001F3534 File Offset: 0x001F1734
	public override void OnObjects()
	{
		base.InvokeRepeating(new Action(this.OnTick), 0f, 1f / this.DamageTickRate);
	}

	// Token: 0x06005842 RID: 22594 RVA: 0x001F355C File Offset: 0x001F175C
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (ent != null && this.DamageDelay > 0f)
		{
			if (this.entryTimes == null)
			{
				this.entryTimes = new Dictionary<global::BaseEntity, float>();
			}
			this.entryTimes.Add(ent, UnityEngine.Time.time);
		}
	}

	// Token: 0x06005843 RID: 22595 RVA: 0x001F35AC File Offset: 0x001F17AC
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		if (ent != null && this.entryTimes != null)
		{
			this.entryTimes.Remove(ent);
		}
		base.OnEntityLeave(ent);
	}

	// Token: 0x06005844 RID: 22596 RVA: 0x001F35D4 File Offset: 0x001F17D4
	public override void OnEmpty()
	{
		base.CancelInvoke(new Action(this.OnTick));
	}

	// Token: 0x06005845 RID: 22597 RVA: 0x001F35E8 File Offset: 0x001F17E8
	protected void OnEnable()
	{
		this.timeSinceAcivation = 0f;
		this.hurtTiggerUser = (this.SourceEntity as global::TriggerHurtNotChild.IHurtTriggerUser);
	}

	// Token: 0x06005846 RID: 22598 RVA: 0x001F360C File Offset: 0x001F180C
	public new void OnDisable()
	{
		base.CancelInvoke(new Action(this.OnTick));
		base.OnDisable();
	}

	// Token: 0x06005847 RID: 22599 RVA: 0x001F3628 File Offset: 0x001F1828
	private bool IsInterested(global::BaseEntity ent)
	{
		if (this.timeSinceAcivation < this.activationDelay)
		{
			return false;
		}
		global::BasePlayer basePlayer = ent.ToPlayer();
		if (basePlayer != null)
		{
			if (basePlayer.isMounted)
			{
				global::BaseVehicle mountedVehicle = basePlayer.GetMountedVehicle();
				if (this.SourceEntity != null && mountedVehicle == this.SourceEntity)
				{
					return false;
				}
				if (this.ignoreAllVehicleMounted && mountedVehicle != null)
				{
					return false;
				}
			}
			if (this.SourceEntity != null && basePlayer.HasEntityInParents(this.SourceEntity))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005848 RID: 22600 RVA: 0x001F36BC File Offset: 0x001F18BC
	private void OnTick()
	{
		if (this.entityContents.IsNullOrEmpty<global::BaseEntity>())
		{
			return;
		}
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		list.AddRange(this.entityContents);
		foreach (global::BaseEntity baseEntity in list)
		{
			float num;
			if (baseEntity.IsValid() && this.IsInterested(baseEntity) && (this.DamageDelay <= 0f || this.entryTimes == null || !this.entryTimes.TryGetValue(baseEntity, out num) || num + this.DamageDelay <= UnityEngine.Time.time) && (!this.RequireUpAxis || Vector3.Dot(baseEntity.transform.up, base.transform.up) >= 0f))
			{
				float num2 = this.DamagePerSecond * 1f / this.DamageTickRate;
				if (this.UseSourceEntityDamageMultiplier && this.hurtTiggerUser != null)
				{
					num2 *= this.hurtTiggerUser.GetDamageMultiplier(baseEntity);
				}
				if (baseEntity.IsNpc)
				{
					num2 *= this.npcMultiplier;
				}
				if (baseEntity is global::ResourceEntity)
				{
					num2 *= this.resourceMultiplier;
				}
				if (baseEntity is global::LootContainer)
				{
					num2 *= this.lootContainerMultiplier;
				}
				Vector3 vector = baseEntity.transform.position + Vector3.up * 1f;
				bool flag = baseEntity is global::BasePlayer || baseEntity is global::BaseNpc;
				global::BaseEntity baseEntity2 = null;
				global::BaseEntity weaponPrefab = null;
				if (this.hurtTiggerUser != null)
				{
					baseEntity2 = this.hurtTiggerUser.GetPlayerDamageInitiator();
					weaponPrefab = this.SourceEntity.LookupPrefab();
				}
				if (baseEntity2 == null)
				{
					if (this.SourceEntity != null)
					{
						baseEntity2 = this.SourceEntity;
					}
					else
					{
						baseEntity2 = base.gameObject.ToBaseEntity(false);
					}
				}
				global::HitInfo hitInfo = new global::HitInfo
				{
					DoHitEffects = true,
					HitEntity = baseEntity,
					HitPositionWorld = vector,
					HitPositionLocal = baseEntity.transform.InverseTransformPoint(vector),
					HitNormalWorld = Vector3.up,
					HitMaterial = (flag ? global::StringPool.Get("Flesh") : 0U),
					WeaponPrefab = weaponPrefab,
					Initiator = baseEntity2
				};
				hitInfo.damageTypes = new Rust.DamageTypeList();
				hitInfo.damageTypes.Set(this.damageType, num2);
				baseEntity.OnAttacked(hitInfo);
				if (this.hurtTiggerUser != null)
				{
					this.hurtTiggerUser.OnHurtTriggerOccupant(baseEntity, this.damageType, num2);
				}
				if (this.triggerHitImpacts)
				{
					global::Effect.server.ImpactEffect(hitInfo, null);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		base.RemoveInvalidEntities();
	}

	// Token: 0x040045FF RID: 17919
	public float DamagePerSecond = 1f;

	// Token: 0x04004600 RID: 17920
	public float DamageTickRate = 4f;

	// Token: 0x04004601 RID: 17921
	public float DamageDelay;

	// Token: 0x04004602 RID: 17922
	public Rust.DamageType damageType;

	// Token: 0x04004603 RID: 17923
	public bool ignoreNPC = true;

	// Token: 0x04004604 RID: 17924
	public float npcMultiplier = 1f;

	// Token: 0x04004605 RID: 17925
	public float resourceMultiplier = 1f;

	// Token: 0x04004606 RID: 17926
	public float lootContainerMultiplier = 1f;

	// Token: 0x04004607 RID: 17927
	public bool triggerHitImpacts = true;

	// Token: 0x04004608 RID: 17928
	public bool RequireUpAxis;

	// Token: 0x04004609 RID: 17929
	public global::BaseEntity SourceEntity;

	// Token: 0x0400460A RID: 17930
	public bool UseSourceEntityDamageMultiplier = true;

	// Token: 0x0400460B RID: 17931
	public bool ignoreAllVehicleMounted;

	// Token: 0x0400460C RID: 17932
	public float activationDelay;

	// Token: 0x0400460D RID: 17933
	private Dictionary<global::BaseEntity, float> entryTimes;

	// Token: 0x0400460E RID: 17934
	private TimeSince timeSinceAcivation;

	// Token: 0x0400460F RID: 17935
	private global::TriggerHurtNotChild.IHurtTriggerUser hurtTiggerUser;

	// Token: 0x02000B7B RID: 2939
	public interface IHurtTriggerUser
	{
		// Token: 0x0600584A RID: 22602
		global::BasePlayer GetPlayerDamageInitiator();

		// Token: 0x0600584B RID: 22603
		float GetDamageMultiplier(global::BaseEntity ent);

		// Token: 0x0600584C RID: 22604
		void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal);
	}
}
