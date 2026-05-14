using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000494 RID: 1172
public class ThrownBoomerangServerProjectile : global::ServerProjectile
{
	// Token: 0x0600397D RID: 14717 RVA: 0x00165A84 File Offset: 0x00163C84
	public void ProjectileHandleMovement(bool state)
	{
		this.shouldMoveProjectile = state;
	}

	// Token: 0x0600397E RID: 14718 RVA: 0x00165A90 File Offset: 0x00163C90
	public void SetStartPosition(Vector3 position)
	{
		this.startPosition = position;
	}

	// Token: 0x0600397F RID: 14719 RVA: 0x00165A9C File Offset: 0x00163C9C
	public void CalculateDamage(global::HitInfo info, float scale)
	{
		foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
		{
			info.damageTypes.Add(damageTypeEntry.type, damageTypeEntry.amount * scale);
		}
		if (ConVar.Global.developer > 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				" Projectile damage: ",
				info.damageTypes.Total().ToString(),
				" (scalar=",
				scale.ToString(),
				")"
			}));
		}
	}

	// Token: 0x06003980 RID: 14720 RVA: 0x00165B54 File Offset: 0x00163D54
	protected override bool AutomaticallyRotate()
	{
		return false;
	}

	// Token: 0x06003981 RID: 14721 RVA: 0x00165B58 File Offset: 0x00163D58
	protected override void OnHit(RaycastHit rayHit, global::BaseEntity hitEntity)
	{
		base.OnHit(rayHit, hitEntity);
		this.willKill = true;
		global::HitInfo hitInfo = new global::HitInfo();
		hitInfo.Initiator = base.baseEntity.creatorEntity;
		hitInfo.WeaponPrefab = base.baseEntity;
		hitInfo.IsPredicting = false;
		hitInfo.DoDecals = true;
		hitInfo.DoHitEffects = true;
		hitInfo.DidHit = true;
		hitInfo.HitPositionWorld = rayHit.point;
		hitInfo.HitNormalWorld = rayHit.normal;
		hitInfo.ProjectileVelocity = base.CurrentVelocity;
		hitInfo.PointStart = this.startPosition;
		hitInfo.PointEnd = rayHit.point;
		hitInfo.damageProperties = this.damageProperties;
		this.CalculateDamage(hitInfo, 1f);
		hitInfo.HitMaterial = global::StringPool.Get(this.GetMaterialName(rayHit));
		global::ThrownBoomerang thrownBoomerang = base.baseEntity as global::ThrownBoomerang;
		thrownBoomerang.OnHit();
		if (hitEntity.IsValid())
		{
			hitInfo.HitEntity = hitEntity;
			hitInfo.HitPositionLocal = hitInfo.HitEntity.transform.InverseTransformPoint(hitInfo.HitPositionWorld);
			hitInfo.HitNormalLocal = hitInfo.HitEntity.transform.InverseTransformDirection(hitInfo.HitNormalWorld);
			global::Shield shield = hitInfo.HitEntity as global::Shield;
			if (hitInfo.HitEntity is global::BasePlayer || hitInfo.HitEntity is global::BaseNpc || shield != null)
			{
				hitInfo.HitMaterial = global::StringPool.Get((shield != null) ? shield.GetHitMaterialString() : "Flesh");
			}
			if (!(hitInfo.HitEntity is global::BasePlayer) && !(hitInfo.HitEntity is global::BaseNpc))
			{
				hitInfo.damageTypes.ScaleAll(0.03f);
			}
			hitInfo.HitEntity.OnAttacked(hitInfo);
		}
		thrownBoomerang.CreateWorldModel(hitInfo, base.CurrentVelocity.normalized);
		global::Effect.server.ImpactEffect(hitInfo, null);
	}

	// Token: 0x06003982 RID: 14722 RVA: 0x00165D18 File Offset: 0x00163F18
	protected override bool DoHitDetection(Vector3 velocityToUse, float distance)
	{
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		List<RaycastHit> list2 = Facepunch.Pool.Get<List<RaycastHit>>();
		Vector3 position = base.transform.position;
		global::GamePhysics.TraceAll(new Ray(position, velocityToUse.normalized), this.radius, list, distance + this.scanRange, this.mask, QueryTriggerInteraction.Ignore, null);
		global::GamePhysics.TraceAll(new Ray(position, velocityToUse.normalized), this.worldAttackRadius, list2, distance + this.scanRange, this.mask, QueryTriggerInteraction.Ignore, null);
		foreach (RaycastHit raycastHit in list)
		{
			global::BaseEntity entity = raycastHit.GetEntity();
			if ((!(entity != null) || !entity.isClient) && (!this.IgnoreAI || !this.IsAnIgnoredAI(entity)) && (entity is global::BasePlayer || entity is global::BaseNpc) && this.IsAValidHit(entity) && global::GamePhysics.LineOfSight(base.transform.position, raycastHit.point, this.mask, 0f, null))
			{
				base.ProcessHit(raycastHit, entity, position);
				Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
				Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list2);
				return true;
			}
		}
		foreach (RaycastHit raycastHit2 in list2)
		{
			global::BaseEntity entity2 = raycastHit2.GetEntity();
			if ((!(entity2 != null) || !entity2.isClient) && (!this.IgnoreAI || !this.IsAnIgnoredAI(entity2)) && this.IsAValidHit(entity2) && base.IsShootable(raycastHit2))
			{
				base.ProcessHit(raycastHit2, entity2, position);
				Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
				Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list2);
				return true;
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list2);
		return false;
	}

	// Token: 0x06003983 RID: 14723 RVA: 0x00165F0C File Offset: 0x0016410C
	protected override void PostDoMove()
	{
		if (this.willKill)
		{
			base.baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x00165F24 File Offset: 0x00164124
	protected override bool IsAValidHit(global::BaseEntity hitEnt)
	{
		if (hitEnt != null)
		{
			if (base.baseEntity.creatorEntity.IsValid() && hitEnt.net.ID == base.baseEntity.creatorEntity.net.ID)
			{
				return false;
			}
			if (this.ignoreEntity.IsValid() && hitEnt.net.ID == this.ignoreEntity.net.ID)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x00165FA8 File Offset: 0x001641A8
	private string GetMaterialName(RaycastHit rayHit)
	{
		string result = "generic";
		if (rayHit.GetCollider() != null && rayHit.GetCollider().sharedMaterial != null)
		{
			result = rayHit.GetCollider().sharedMaterial.name;
		}
		if (rayHit.IsWaterHit())
		{
			result = "Water";
		}
		return result;
	}

	// Token: 0x04002577 RID: 9591
	public global::DamageProperties damageProperties;

	// Token: 0x04002578 RID: 9592
	public List<Rust.DamageTypeEntry> damageTypes = new List<Rust.DamageTypeEntry>();

	// Token: 0x04002579 RID: 9593
	public float worldAttackRadius;

	// Token: 0x0400257A RID: 9594
	private Vector3 startPosition;

	// Token: 0x0400257B RID: 9595
	private bool willKill;
}
