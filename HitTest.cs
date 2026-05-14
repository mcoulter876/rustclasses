using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000AC3 RID: 2755
public class HitTest : Pool.IPooled
{
	// Token: 0x0600556A RID: 21866 RVA: 0x001E6C50 File Offset: 0x001E4E50
	public void EnterPool()
	{
		this.Clear();
	}

	// Token: 0x0600556B RID: 21867 RVA: 0x001E6C58 File Offset: 0x001E4E58
	public void LeavePool()
	{
	}

	// Token: 0x0600556C RID: 21868 RVA: 0x001E6C5C File Offset: 0x001E4E5C
	public void CopyFrom(global::HitTest other, bool copyHitInfo = false)
	{
		this.type = other.type;
		this.AttackRay = other.AttackRay;
		this.Radius = other.Radius;
		this.Forgiveness = other.Forgiveness;
		this.MaxDistance = other.MaxDistance;
		this.RayHit = other.RayHit;
		this.damageProperties = other.damageProperties;
		this.ignoreEntity = other.ignoreEntity;
		this.ignoredTypes = other.ignoredTypes;
		if (copyHitInfo)
		{
			this.HitEntity = other.HitEntity;
			this.HitPoint = other.HitPoint;
			this.HitNormal = other.HitNormal;
			this.HitDistance = other.HitDistance;
			this.HitTransform = other.HitTransform;
			this.HitPart = other.HitPart;
			this.HitMaterial = other.HitMaterial;
			this.MultiHit = other.MultiHit;
			this.BestHit = other.BestHit;
			this.DidHit = other.DidHit;
		}
	}

	// Token: 0x0600556D RID: 21869 RVA: 0x001E6D50 File Offset: 0x001E4F50
	public Vector3 HitPointWorld()
	{
		if (this.HitEntity != null)
		{
			Transform transform = this.HitTransform;
			if (!transform)
			{
				transform = this.HitEntity.transform;
			}
			return transform.TransformPoint(this.HitPoint);
		}
		return this.HitPoint;
	}

	// Token: 0x0600556E RID: 21870 RVA: 0x001E6D9C File Offset: 0x001E4F9C
	public Vector3 HitNormalWorld()
	{
		if (this.HitEntity != null)
		{
			Transform transform = this.HitTransform;
			if (!transform)
			{
				transform = this.HitEntity.transform;
			}
			return transform.TransformDirection(this.HitNormal);
		}
		return this.HitNormal;
	}

	// Token: 0x0600556F RID: 21871 RVA: 0x001E6DE8 File Offset: 0x001E4FE8
	public void Clear()
	{
		this.hasLifetimeSetup = false;
		this.type = global::HitTest.Type.Generic;
		this.AttackRay = default(Ray);
		this.Radius = 0f;
		this.Forgiveness = 0f;
		this.MaxDistance = 0f;
		this.RayHit = default(RaycastHit);
		this.MultiHit = false;
		this.BestHit = false;
		this.DidHit = false;
		this.damageProperties = null;
		this.gameObject = null;
		this.collider = null;
		this.ignoreEntity = null;
		this.HitEntity = null;
		this.HitPoint = default(Vector3);
		this.HitNormal = default(Vector3);
		this.HitDistance = 0f;
		this.HitTransform = null;
		this.HitPart = 0U;
		this.HitMaterial = null;
		this.ignoredTypes.Clear();
	}

	// Token: 0x04004357 RID: 17239
	public bool hasLifetimeSetup;

	// Token: 0x04004358 RID: 17240
	public global::HitTest.Type type;

	// Token: 0x04004359 RID: 17241
	public Ray AttackRay;

	// Token: 0x0400435A RID: 17242
	public float Radius;

	// Token: 0x0400435B RID: 17243
	public float Forgiveness;

	// Token: 0x0400435C RID: 17244
	public float MaxDistance;

	// Token: 0x0400435D RID: 17245
	public RaycastHit RayHit;

	// Token: 0x0400435E RID: 17246
	public bool MultiHit;

	// Token: 0x0400435F RID: 17247
	public bool BestHit;

	// Token: 0x04004360 RID: 17248
	public bool DidHit;

	// Token: 0x04004361 RID: 17249
	public global::DamageProperties damageProperties;

	// Token: 0x04004362 RID: 17250
	public GameObject gameObject;

	// Token: 0x04004363 RID: 17251
	public Collider collider;

	// Token: 0x04004364 RID: 17252
	public global::BaseEntity ignoreEntity;

	// Token: 0x04004365 RID: 17253
	public List<System.Type> ignoredTypes = new List<System.Type>();

	// Token: 0x04004366 RID: 17254
	public global::BaseEntity HitEntity;

	// Token: 0x04004367 RID: 17255
	public Vector3 HitPoint;

	// Token: 0x04004368 RID: 17256
	public Vector3 HitNormal;

	// Token: 0x04004369 RID: 17257
	public float HitDistance;

	// Token: 0x0400436A RID: 17258
	public Transform HitTransform;

	// Token: 0x0400436B RID: 17259
	public uint HitPart;

	// Token: 0x0400436C RID: 17260
	public string HitMaterial;

	// Token: 0x02000AC4 RID: 2756
	public enum Type
	{
		// Token: 0x0400436E RID: 17262
		Generic,
		// Token: 0x0400436F RID: 17263
		ProjectileEffect,
		// Token: 0x04004370 RID: 17264
		Projectile,
		// Token: 0x04004371 RID: 17265
		MeleeAttack,
		// Token: 0x04004372 RID: 17266
		Use
	}
}
