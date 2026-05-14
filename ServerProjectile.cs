using System;
using System.Collections.Generic;
using Facepunch;
using Rust.Ai.Gen2;
using UnityEngine;

// Token: 0x02000922 RID: 2338
public class ServerProjectile : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x06004D54 RID: 19796 RVA: 0x001C15C0 File Offset: 0x001BF7C0
	public virtual bool HasRangeLimit
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004D55 RID: 19797 RVA: 0x001C15C4 File Offset: 0x001BF7C4
	public float GetMaxRange(float maxFuseTime)
	{
		if (this.gravityModifier == 0f)
		{
			return float.PositiveInfinity;
		}
		float a = Mathf.Sin(1.5707964f) * this.speed * this.speed / -(Physics.gravity.y * this.gravityModifier);
		float b = this.speed * maxFuseTime;
		return Mathf.Min(a, b);
	}

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x06004D56 RID: 19798 RVA: 0x001C1620 File Offset: 0x001BF820
	protected virtual int mask
	{
		get
		{
			return 1237003025;
		}
	}

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x06004D57 RID: 19799 RVA: 0x001C1628 File Offset: 0x001BF828
	// (set) Token: 0x06004D58 RID: 19800 RVA: 0x001C1630 File Offset: 0x001BF830
	public Vector3 CurrentVelocity { get; set; }

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x06004D59 RID: 19801 RVA: 0x001C163C File Offset: 0x001BF83C
	public bool Impacted
	{
		get
		{
			return this.impacted;
		}
	}

	// Token: 0x06004D5A RID: 19802 RVA: 0x001C1644 File Offset: 0x001BF844
	protected void FixedUpdate()
	{
		if (base.baseEntity != null && base.baseEntity.isServer)
		{
			this.DoMovement();
		}
	}

	// Token: 0x06004D5B RID: 19803 RVA: 0x001C1668 File Offset: 0x001BF868
	public void AdjustVelocity(Vector3 adjustment)
	{
		this.CurrentVelocity += adjustment;
	}

	// Token: 0x06004D5C RID: 19804 RVA: 0x001C167C File Offset: 0x001BF87C
	public virtual Vector3 GetVelocityStep()
	{
		return Physics.gravity * this.gravityModifier * Time.fixedDeltaTime * Time.timeScale;
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x001C16A4 File Offset: 0x001BF8A4
	public virtual void InitializeVelocity(Vector3 overrideVel)
	{
		if (this.AutomaticallyRotate())
		{
			base.transform.rotation = Quaternion.LookRotation(overrideVel.normalized);
		}
		this.initialVelocity = overrideVel;
		this.CurrentVelocity = overrideVel;
	}

	// Token: 0x06004D5E RID: 19806 RVA: 0x001C16D4 File Offset: 0x001BF8D4
	public void SetVelocity(Vector3 overrideVel)
	{
		if (this.AutomaticallyRotate() && overrideVel != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(overrideVel.normalized);
		}
		this.CurrentVelocity = overrideVel;
	}

	// Token: 0x06004D5F RID: 19807 RVA: 0x001C170C File Offset: 0x001BF90C
	public virtual bool DoMovement()
	{
		if (base.baseEntity.isClient)
		{
			return false;
		}
		if (this.impacted)
		{
			return false;
		}
		this.CurrentVelocity += this.GetVelocityStep();
		Vector3 vector = this.AddSwim(this.CurrentVelocity);
		float num = vector.magnitude * Time.fixedDeltaTime;
		if (this.DoHitDetection(vector, num))
		{
			return false;
		}
		if (this.shouldMoveProjectile)
		{
			base.transform.position += base.transform.forward * num;
		}
		if (this.AutomaticallyRotate() && vector != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(vector.normalized);
		}
		this.PostDoMove();
		return true;
	}

	// Token: 0x06004D60 RID: 19808 RVA: 0x001C17D4 File Offset: 0x001BF9D4
	protected virtual bool DoHitDetection(Vector3 velocityToUse, float distance)
	{
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		Vector3 position = base.transform.position;
		global::GamePhysics.TraceAll(new Ray(position, velocityToUse.normalized), this.radius, list, distance + this.scanRange, this.mask, QueryTriggerInteraction.Ignore, null);
		foreach (RaycastHit raycastHit in list)
		{
			global::BaseEntity entity = raycastHit.GetEntity();
			if ((!(entity != null) || !entity.isClient) && (!this.IgnoreAI || !this.IsAnIgnoredAI(entity)) && this.IsAValidHit(entity) && this.IsShootable(raycastHit))
			{
				this.ProcessHit(raycastHit, entity, position);
				Pool.FreeUnmanaged<RaycastHit>(ref list);
				return true;
			}
		}
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		return false;
	}

	// Token: 0x06004D61 RID: 19809 RVA: 0x001C18B8 File Offset: 0x001BFAB8
	private Vector3 AddSwim(Vector3 currentVelocity)
	{
		Vector3 vector = currentVelocity;
		if (this.swimScale != Vector3.zero)
		{
			if (this.swimRandom == 0f)
			{
				this.swimRandom = UnityEngine.Random.Range(0f, 20f);
			}
			float num = Time.time + this.swimRandom;
			Vector3 vector2 = new Vector3(Mathf.Sin(num * this.swimSpeed.x) * this.swimScale.x, Mathf.Cos(num * this.swimSpeed.y) * this.swimScale.y, Mathf.Sin(num * this.swimSpeed.z) * this.swimScale.z);
			vector2 = base.transform.InverseTransformDirection(vector2);
			vector += vector2;
		}
		return vector;
	}

	// Token: 0x06004D62 RID: 19810 RVA: 0x001C1984 File Offset: 0x001BFB84
	protected void ProcessHit(RaycastHit hitInfo, global::BaseEntity hitEnt, Vector3 rayOrigin)
	{
		base.transform.position += base.transform.forward * Mathf.Max(0f, hitInfo.distance - 0.1f);
		global::ServerProjectile.IProjectileImpact component = base.GetComponent<global::ServerProjectile.IProjectileImpact>();
		if (component != null)
		{
			component.ProjectileImpact(hitInfo, rayOrigin);
		}
		SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnServerProjectileHit(base.baseEntity, this, hitInfo);
		this.impacted = true;
		this.OnHit(hitInfo, hitEnt);
		this.PostDoMove();
	}

	// Token: 0x06004D63 RID: 19811 RVA: 0x001C1A08 File Offset: 0x001BFC08
	protected bool IsShootable(RaycastHit hitInfo)
	{
		global::ColliderInfo colliderInfo = (hitInfo.collider != null) ? hitInfo.collider.GetComponent<global::ColliderInfo>() : null;
		return colliderInfo == null || colliderInfo.HasFlag(global::ColliderInfo.Flags.Shootable);
	}

	// Token: 0x06004D64 RID: 19812 RVA: 0x001C1A48 File Offset: 0x001BFC48
	protected virtual void OnHit(RaycastHit rayHit, global::BaseEntity hitEntity)
	{
	}

	// Token: 0x06004D65 RID: 19813 RVA: 0x001C1A4C File Offset: 0x001BFC4C
	protected virtual void PostDoMove()
	{
	}

	// Token: 0x06004D66 RID: 19814 RVA: 0x001C1A50 File Offset: 0x001BFC50
	protected virtual bool IsAValidHit(global::BaseEntity hitEnt)
	{
		return !hitEnt.IsValid() || ((!base.baseEntity.creatorEntity.IsValid() || !(hitEnt.net.ID == base.baseEntity.creatorEntity.net.ID)) && (!this.ignoreEntity.IsValid() || !(hitEnt.net.ID == this.ignoreEntity.net.ID)));
	}

	// Token: 0x06004D67 RID: 19815 RVA: 0x001C1AD4 File Offset: 0x001BFCD4
	protected virtual bool IsAnIgnoredAI(global::BaseEntity hitEnt)
	{
		return hitEnt is global::ScientistNPC;
	}

	// Token: 0x06004D68 RID: 19816 RVA: 0x001C1AE0 File Offset: 0x001BFCE0
	protected virtual bool AutomaticallyRotate()
	{
		return true;
	}

	// Token: 0x04003A9B RID: 15003
	public Vector3 initialVelocity;

	// Token: 0x04003A9C RID: 15004
	public float drag;

	// Token: 0x04003A9D RID: 15005
	public float gravityModifier = 1f;

	// Token: 0x04003A9E RID: 15006
	public float speed = 15f;

	// Token: 0x04003A9F RID: 15007
	public float scanRange;

	// Token: 0x04003AA0 RID: 15008
	public Vector3 swimScale;

	// Token: 0x04003AA1 RID: 15009
	public Vector3 swimSpeed;

	// Token: 0x04003AA2 RID: 15010
	public float radius;

	// Token: 0x04003AA3 RID: 15011
	public bool IgnoreAI;

	// Token: 0x04003AA4 RID: 15012
	[HideInInspector]
	public global::BaseEntity ignoreEntity;

	// Token: 0x04003AA5 RID: 15013
	protected bool shouldMoveProjectile = true;

	// Token: 0x04003AA6 RID: 15014
	public bool impacted;

	// Token: 0x04003AA7 RID: 15015
	public float swimRandom;

	// Token: 0x02000923 RID: 2339
	public interface IProjectileImpact
	{
		// Token: 0x06004D6A RID: 19818
		void ProjectileImpact(RaycastHit hitInfo, Vector3 rayOrigin);
	}
}
