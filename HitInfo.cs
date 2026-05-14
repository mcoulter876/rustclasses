using System;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000AC5 RID: 2757
public class HitInfo : Pool.IPooled
{
	// Token: 0x06005571 RID: 21873 RVA: 0x001E6ECC File Offset: 0x001E50CC
	public void EnterPool()
	{
		this.Clear();
	}

	// Token: 0x06005572 RID: 21874 RVA: 0x001E6ED4 File Offset: 0x001E50D4
	public void LeavePool()
	{
	}

	// Token: 0x06005573 RID: 21875 RVA: 0x001E6ED8 File Offset: 0x001E50D8
	public void Clear()
	{
		this.Initiator = null;
		this.WeaponPrefab = null;
		this.Weapon = null;
		this.DoHitEffects = true;
		this.DoDecals = true;
		this.IsPredicting = false;
		this.UseProtection = true;
		this.Predicted = null;
		this.DidHit = false;
		this.HitEntity = null;
		this.HitBone = 0U;
		this.HitPart = 0U;
		this.HitMaterial = 0U;
		this.HitPositionWorld = default(Vector3);
		this.HitPositionLocal = default(Vector3);
		this.HitNormalWorld = default(Vector3);
		this.HitNormalLocal = default(Vector3);
		this.PointStart = default(Vector3);
		this.PointEnd = default(Vector3);
		this.ProjectileID = 0;
		this.ProjectileHits = 0;
		this.ProjectileDistance = 0f;
		this.ProjectileIntegrity = 0f;
		this.ProjectileTravelTime = 0f;
		this.ProjectileTrajectoryMismatch = 0f;
		this.ProjectileVelocity = default(Vector3);
		this.ProjectilePrefab = null;
		this.material = null;
		this.damageProperties = null;
		this.damageTypes.Clear();
		this.CanGather = false;
		this.DidGather = false;
		this.gatherScale = 1f;
	}

	// Token: 0x06005574 RID: 21876 RVA: 0x001E7008 File Offset: 0x001E5208
	public void CopyFrom(global::HitInfo other)
	{
		this.Initiator = other.Initiator;
		this.WeaponPrefab = other.WeaponPrefab;
		this.Weapon = other.Weapon;
		this.DoHitEffects = other.DoHitEffects;
		this.DoDecals = other.DoDecals;
		this.IsPredicting = other.IsPredicting;
		this.UseProtection = other.UseProtection;
		this.Predicted = other.Predicted;
		this.DidHit = other.DidHit;
		this.HitEntity = other.HitEntity;
		this.HitBone = other.HitBone;
		this.HitPart = other.HitPart;
		this.HitMaterial = other.HitMaterial;
		this.HitPositionWorld = other.HitPositionWorld;
		this.HitPositionLocal = other.HitPositionLocal;
		this.HitNormalWorld = other.HitNormalWorld;
		this.HitNormalLocal = other.HitNormalLocal;
		this.PointStart = other.PointStart;
		this.PointEnd = other.PointEnd;
		this.ProjectileID = other.ProjectileID;
		this.ProjectileHits = other.ProjectileHits;
		this.ProjectileDistance = other.ProjectileDistance;
		this.ProjectileIntegrity = other.ProjectileIntegrity;
		this.ProjectileTravelTime = other.ProjectileTravelTime;
		this.ProjectileTrajectoryMismatch = other.ProjectileTrajectoryMismatch;
		this.ProjectileVelocity = other.ProjectileVelocity;
		this.ProjectilePrefab = other.ProjectilePrefab;
		this.material = other.material;
		this.damageProperties = other.damageProperties;
		for (int i = 0; i < this.damageTypes.types.Length; i++)
		{
			this.damageTypes.types[i] = other.damageTypes.types[i];
		}
		this.CanGather = other.CanGather;
		this.DidGather = other.DidGather;
		this.gatherScale = other.gatherScale;
	}

	// Token: 0x06005575 RID: 21877 RVA: 0x001E71C8 File Offset: 0x001E53C8
	public bool IsProjectile()
	{
		return this.ProjectileID != 0;
	}

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06005576 RID: 21878 RVA: 0x001E71D4 File Offset: 0x001E53D4
	public global::BasePlayer InitiatorPlayer
	{
		get
		{
			if (!this.Initiator)
			{
				return null;
			}
			return this.Initiator.ToPlayer();
		}
	}

	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x06005577 RID: 21879 RVA: 0x001E71F0 File Offset: 0x001E53F0
	public Vector3 attackNormal
	{
		get
		{
			return (this.PointEnd - this.PointStart).normalized;
		}
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x06005578 RID: 21880 RVA: 0x001E7218 File Offset: 0x001E5418
	public bool hasDamage
	{
		get
		{
			return this.damageTypes.Total() > 0f;
		}
	}

	// Token: 0x06005579 RID: 21881 RVA: 0x001E722C File Offset: 0x001E542C
	public void Init(global::BaseEntity attacker, global::BaseEntity target, Rust.DamageType type, float damageAmount, Vector3 vhitPosition)
	{
		this.Initiator = attacker;
		this.HitEntity = target;
		this.HitPositionWorld = vhitPosition;
		if (attacker != null)
		{
			this.PointStart = attacker.transform.position;
		}
		this.damageTypes.Add(type, damageAmount);
	}

	// Token: 0x0600557A RID: 21882 RVA: 0x001E726C File Offset: 0x001E546C
	public HitInfo()
	{
	}

	// Token: 0x0600557B RID: 21883 RVA: 0x001E72A0 File Offset: 0x001E54A0
	public HitInfo(global::BaseEntity attacker, global::BaseEntity target, Rust.DamageType type, float damageAmount, Vector3 vhitPosition)
	{
		this.Init(attacker, target, type, damageAmount, vhitPosition);
	}

	// Token: 0x0600557C RID: 21884 RVA: 0x001E72E0 File Offset: 0x001E54E0
	public HitInfo(global::BaseEntity attacker, global::BaseEntity target, Rust.DamageType type, float damageAmount)
	{
		this.Init(attacker, target, type, damageAmount, target.transform.position);
	}

	// Token: 0x0600557D RID: 21885 RVA: 0x001E7334 File Offset: 0x001E5534
	public void LoadFromAttack(Attack attack, bool serverSide)
	{
		this.HitEntity = null;
		this.PointStart = attack.pointStart;
		this.PointEnd = attack.pointEnd;
		if (attack.hitID.IsValid)
		{
			this.DidHit = true;
			if (serverSide)
			{
				this.HitEntity = (global::BaseNetworkable.serverEntities.Find(attack.hitID) as global::BaseEntity);
			}
			if (this.HitEntity)
			{
				this.HitBone = attack.hitBone;
				this.HitPart = attack.hitPartID;
			}
		}
		this.DidHit = true;
		this.HitPositionLocal = attack.hitPositionLocal;
		this.HitPositionWorld = attack.hitPositionWorld;
		this.HitNormalLocal = attack.hitNormalLocal.normalized;
		this.HitNormalWorld = attack.hitNormalWorld.normalized;
		this.HitMaterial = attack.hitMaterialID;
		if (attack.srcParentID.IsValid)
		{
			global::BaseEntity baseEntity = null;
			if (serverSide)
			{
				baseEntity = (global::BaseNetworkable.serverEntities.Find(attack.srcParentID) as global::BaseEntity);
			}
			if (baseEntity.IsValid())
			{
				this.PointStart = baseEntity.transform.TransformPoint(this.PointStart);
			}
		}
		if (attack.dstParentID.IsValid)
		{
			global::BaseEntity baseEntity2 = null;
			if (serverSide)
			{
				baseEntity2 = (global::BaseNetworkable.serverEntities.Find(attack.dstParentID) as global::BaseEntity);
			}
			if (baseEntity2.IsValid())
			{
				this.PointEnd = baseEntity2.transform.TransformPoint(this.PointEnd);
				this.HitPositionWorld = baseEntity2.transform.TransformPoint(this.HitPositionWorld);
				this.HitNormalWorld = baseEntity2.transform.TransformDirection(this.HitNormalWorld);
			}
		}
	}

	// Token: 0x170006A9 RID: 1705
	// (get) Token: 0x0600557E RID: 21886 RVA: 0x001E74C0 File Offset: 0x001E56C0
	public bool InitiatorParented
	{
		get
		{
			return this.Initiator != null && this.Initiator.GetParentEntity() != null && this.Initiator.GetParentEntity().IsValid();
		}
	}

	// Token: 0x170006AA RID: 1706
	// (get) Token: 0x0600557F RID: 21887 RVA: 0x001E74F8 File Offset: 0x001E56F8
	public bool HitEntityParented
	{
		get
		{
			return this.HitEntity != null && this.HitEntity.GetParentEntity() != null && this.HitEntity.GetParentEntity().IsValid();
		}
	}

	// Token: 0x170006AB RID: 1707
	// (get) Token: 0x06005580 RID: 21888 RVA: 0x001E7530 File Offset: 0x001E5730
	public bool isHeadshot
	{
		get
		{
			if (this.HitEntity == null)
			{
				return false;
			}
			global::BaseCombatEntity baseCombatEntity = this.HitEntity as global::BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return false;
			}
			if (baseCombatEntity.skeletonProperties == null)
			{
				return false;
			}
			global::SkeletonProperties.BoneProperty boneProperty = baseCombatEntity.skeletonProperties.FindBone(this.HitBone);
			return boneProperty != null && boneProperty.area == global::HitArea.Head;
		}
	}

	// Token: 0x170006AC RID: 1708
	// (get) Token: 0x06005581 RID: 21889 RVA: 0x001E7594 File Offset: 0x001E5794
	public string boneName
	{
		get
		{
			if (this.HitEntity == null)
			{
				return null;
			}
			global::BaseCombatEntity baseCombatEntity = this.HitEntity as global::BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return null;
			}
			if (baseCombatEntity.skeletonProperties == null)
			{
				return null;
			}
			global::SkeletonProperties.BoneProperty boneProperty = baseCombatEntity.skeletonProperties.FindBone(this.HitBone);
			if (boneProperty == null)
			{
				return null;
			}
			return boneProperty.boneName;
		}
	}

	// Token: 0x170006AD RID: 1709
	// (get) Token: 0x06005582 RID: 21890 RVA: 0x001E75F8 File Offset: 0x001E57F8
	public global::HitArea boneArea
	{
		get
		{
			if (this.HitEntity == null)
			{
				return (global::HitArea)-1;
			}
			global::BaseCombatEntity baseCombatEntity = this.HitEntity as global::BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return (global::HitArea)-1;
			}
			return baseCombatEntity.SkeletonLookup(this.HitBone);
		}
	}

	// Token: 0x06005583 RID: 21891 RVA: 0x001E7638 File Offset: 0x001E5838
	public Vector3 PositionOnRay(Vector3 position)
	{
		Ray ray = new Ray(this.PointStart, this.attackNormal);
		if (this.ProjectilePrefab == null)
		{
			return ray.ClosestPoint(position);
		}
		Sphere sphere = new Sphere(position, this.ProjectilePrefab.thickness);
		RaycastHit raycastHit;
		if (sphere.Trace(ray, out raycastHit, float.PositiveInfinity))
		{
			return raycastHit.point;
		}
		return position;
	}

	// Token: 0x06005584 RID: 21892 RVA: 0x001E769C File Offset: 0x001E589C
	public Vector3 HitPositionOnRay()
	{
		return this.PositionOnRay(this.HitPositionWorld);
	}

	// Token: 0x06005585 RID: 21893 RVA: 0x001E76AC File Offset: 0x001E58AC
	public bool IsNaNOrInfinity()
	{
		return this.PointStart.IsNaNOrInfinity() || this.PointEnd.IsNaNOrInfinity() || this.HitPositionWorld.IsNaNOrInfinity() || this.HitPositionLocal.IsNaNOrInfinity() || this.HitNormalWorld.IsNaNOrInfinity() || this.HitNormalLocal.IsNaNOrInfinity() || this.ProjectileVelocity.IsNaNOrInfinity() || float.IsNaN(this.ProjectileDistance) || float.IsInfinity(this.ProjectileDistance) || float.IsNaN(this.ProjectileIntegrity) || float.IsInfinity(this.ProjectileIntegrity) || float.IsNaN(this.ProjectileTravelTime) || float.IsInfinity(this.ProjectileTravelTime) || float.IsNaN(this.ProjectileTrajectoryMismatch) || float.IsInfinity(this.ProjectileTrajectoryMismatch);
	}

	// Token: 0x04004373 RID: 17267
	public global::BaseEntity Initiator;

	// Token: 0x04004374 RID: 17268
	public global::BaseEntity WeaponPrefab;

	// Token: 0x04004375 RID: 17269
	public global::AttackEntity Weapon;

	// Token: 0x04004376 RID: 17270
	public bool DoHitEffects = true;

	// Token: 0x04004377 RID: 17271
	public bool DoDecals = true;

	// Token: 0x04004378 RID: 17272
	public bool IsPredicting;

	// Token: 0x04004379 RID: 17273
	public bool UseProtection = true;

	// Token: 0x0400437A RID: 17274
	public Connection Predicted;

	// Token: 0x0400437B RID: 17275
	public bool DidHit;

	// Token: 0x0400437C RID: 17276
	public global::BaseEntity HitEntity;

	// Token: 0x0400437D RID: 17277
	public uint HitBone;

	// Token: 0x0400437E RID: 17278
	public uint HitPart;

	// Token: 0x0400437F RID: 17279
	public uint HitMaterial;

	// Token: 0x04004380 RID: 17280
	public Vector3 HitPositionWorld;

	// Token: 0x04004381 RID: 17281
	public Vector3 HitPositionLocal;

	// Token: 0x04004382 RID: 17282
	public Vector3 HitNormalWorld;

	// Token: 0x04004383 RID: 17283
	public Vector3 HitNormalLocal;

	// Token: 0x04004384 RID: 17284
	public Vector3 PointStart;

	// Token: 0x04004385 RID: 17285
	public Vector3 PointEnd;

	// Token: 0x04004386 RID: 17286
	public int ProjectileID;

	// Token: 0x04004387 RID: 17287
	public int ProjectileHits;

	// Token: 0x04004388 RID: 17288
	public float ProjectileDistance;

	// Token: 0x04004389 RID: 17289
	public float ProjectileIntegrity;

	// Token: 0x0400438A RID: 17290
	public float ProjectileTravelTime;

	// Token: 0x0400438B RID: 17291
	public float ProjectileTrajectoryMismatch;

	// Token: 0x0400438C RID: 17292
	public Vector3 ProjectileVelocity;

	// Token: 0x0400438D RID: 17293
	public global::Projectile ProjectilePrefab;

	// Token: 0x0400438E RID: 17294
	public PhysicMaterial material;

	// Token: 0x0400438F RID: 17295
	public global::DamageProperties damageProperties;

	// Token: 0x04004390 RID: 17296
	public Rust.DamageTypeList damageTypes = new Rust.DamageTypeList();

	// Token: 0x04004391 RID: 17297
	public bool CanGather;

	// Token: 0x04004392 RID: 17298
	public bool DidGather;

	// Token: 0x04004393 RID: 17299
	public float gatherScale = 1f;
}
