using System;
using Rust;
using UnityEngine;

// Token: 0x020003B2 RID: 946
public class SkyLantern : global::StorageContainer, global::IIgniteable
{
	// Token: 0x060035CD RID: 13773 RVA: 0x0015520C File Offset: 0x0015340C
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x060035CE RID: 13774 RVA: 0x00155214 File Offset: 0x00153414
	public override void ServerInit()
	{
		base.ServerInit();
		this.randOffset = ((UnityEngine.Random.Range(0.5f, 1f) * (float)UnityEngine.Random.Range(0, 2) == 1f) ? -1f : 1f);
		this.travelVec = (Vector3.forward + Vector3.right * this.randOffset).normalized;
		base.Invoke(new Action(this.StartSinking), this.lifeTime - 15f);
		base.Invoke(new Action(this.SelfDestroy), this.lifeTime);
		this.travelSpeed = UnityEngine.Random.Range(1.75f, 2.25f);
		this.gravityScale *= UnityEngine.Random.Range(1f, 1.25f);
		base.InvokeRepeating(new Action(this.UpdateIdealAltitude), 0f, 1f);
	}

	// Token: 0x060035CF RID: 13775 RVA: 0x00155304 File Offset: 0x00153504
	public void Ignite(Vector3 fromPos)
	{
		base.gameObject.transform.RemoveComponent<global::GroundWatch>();
		base.gameObject.transform.RemoveComponent<global::DestroyOnGroundMissing>();
		base.gameObject.layer = 14;
		this.takeOffY = base.transform.position.y;
		this.travelVec = Vector3Ex.Direction2D(base.transform.position, fromPos);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.UpdateIdealAltitude();
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x0015537C File Offset: 0x0015357C
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (!base.isServer)
		{
			return;
		}
		if (info.damageTypes.Has(Rust.DamageType.Heat) && this.CanIgnite())
		{
			this.Ignite(info.PointStart);
			return;
		}
		if (base.IsOn() && !base.IsBroken())
		{
			this.StartSinking();
		}
	}

	// Token: 0x060035D1 RID: 13777 RVA: 0x001553D4 File Offset: 0x001535D4
	public void SelfDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060035D2 RID: 13778 RVA: 0x001553E0 File Offset: 0x001535E0
	public bool CanIgnite()
	{
		return !base.IsOn() && !base.IsBroken();
	}

	// Token: 0x060035D3 RID: 13779 RVA: 0x001553F8 File Offset: 0x001535F8
	public void UpdateIdealAltitude()
	{
		if (!base.IsOn())
		{
			return;
		}
		this.idealAltitude = global::WaterLevel.GetWaterOrTerrainSurface(base.transform.position, false, false, null) + this.hoverHeight;
		if (this.takeOffY > this.idealAltitude)
		{
			this.idealAltitude = this.takeOffY + this.hoverHeight;
		}
		if (this.hoverHeight != 0f)
		{
			this.idealAltitude -= 2f * Mathf.Abs(this.randOffset);
		}
	}

	// Token: 0x060035D4 RID: 13780 RVA: 0x0015547C File Offset: 0x0015367C
	public void StartSinking()
	{
		if (base.IsBroken())
		{
			return;
		}
		this.hoverHeight = 0f;
		this.travelVec = Vector3.zero;
		this.UpdateIdealAltitude();
		base.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
	}

	// Token: 0x060035D5 RID: 13781 RVA: 0x001554B4 File Offset: 0x001536B4
	public void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (!base.IsOn())
		{
			return;
		}
		float value = Mathf.Abs(base.transform.position.y - this.idealAltitude);
		float num = (base.transform.position.y < this.idealAltitude) ? -1f : 1f;
		float d = Mathf.InverseLerp(0f, 10f, value) * num;
		if (base.IsBroken())
		{
			this.travelVec = Vector3.Lerp(this.travelVec, Vector3.zero, Time.fixedDeltaTime * 0.5f);
			d = 0.7f;
		}
		Vector3 a = Vector3.zero;
		a = Vector3.up * this.gravityScale * Physics.gravity.y * d;
		a += this.travelVec * this.travelSpeed;
		Vector3 vector = base.transform.position + a * Time.fixedDeltaTime;
		Vector3 direction = Vector3Ex.Direction(vector, base.transform.position);
		float maxDistance = Vector3.Distance(vector, base.transform.position);
		RaycastHit raycastHit;
		if (!Physics.SphereCast(this.collisionCheckPoint.position, this.collisionRadius, direction, out raycastHit, maxDistance, 1218519297))
		{
			base.transform.position = vector;
			base.transform.Rotate(Vector3.up, this.rotationSpeed * this.randOffset * Time.deltaTime, Space.Self);
			return;
		}
		this.StartSinking();
	}

	// Token: 0x040020E4 RID: 8420
	public float gravityScale = -0.1f;

	// Token: 0x040020E5 RID: 8421
	public float travelSpeed = 2f;

	// Token: 0x040020E6 RID: 8422
	public float collisionRadius = 0.5f;

	// Token: 0x040020E7 RID: 8423
	public float rotationSpeed = 5f;

	// Token: 0x040020E8 RID: 8424
	public float randOffset = 1f;

	// Token: 0x040020E9 RID: 8425
	public float lifeTime = 120f;

	// Token: 0x040020EA RID: 8426
	public float hoverHeight = 14f;

	// Token: 0x040020EB RID: 8427
	public Transform collisionCheckPoint;

	// Token: 0x040020EC RID: 8428
	private float idealAltitude;

	// Token: 0x040020ED RID: 8429
	private Vector3 travelVec = Vector3.forward;

	// Token: 0x040020EE RID: 8430
	private float takeOffY;
}
