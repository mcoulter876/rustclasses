using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000984 RID: 2436
[RequireComponent(typeof(Rigidbody))]
public class HeliPilotFlare : MonoBehaviour, global::SeekerTarget.ISeekerTargetOwner
{
	// Token: 0x06004F9D RID: 20381 RVA: 0x001CDF6C File Offset: 0x001CC16C
	protected void Start()
	{
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.HIGH);
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x001CDF7C File Offset: 0x001CC17C
	protected void OnDestroy()
	{
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x001CDF88 File Offset: 0x001CC188
	public void Init(Vector3 initialVelocity)
	{
		base.GetComponent<Rigidbody>().velocity = initialVelocity;
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x001CDF98 File Offset: 0x001CC198
	public Vector3 CenterPoint()
	{
		return base.transform.position;
	}

	// Token: 0x06004FA1 RID: 20385 RVA: 0x001CDFA8 File Offset: 0x001CC1A8
	public bool IsVisible(Vector3 from, float maxDistance = float.PositiveInfinity)
	{
		return global::GamePhysics.LineOfSight(from, this.CenterPoint(), 1218519041, null);
	}

	// Token: 0x06004FA2 RID: 20386 RVA: 0x001CDFBC File Offset: 0x001CC1BC
	public bool InSafeZone()
	{
		return global::GamePhysics.CheckSphere<global::TriggerSafeZone>(this.CenterPoint(), 0.1f, 262144, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06004FA3 RID: 20387 RVA: 0x001CDFD4 File Offset: 0x001CC1D4
	public bool IsValidHomingTarget()
	{
		object obj = Interface.CallHook("CanBeHomingTargeted", this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x06004FA4 RID: 20388 RVA: 0x001CE000 File Offset: 0x001CC200
	public void OnEntityMessage(global::BaseEntity from, string msg)
	{
	}
}
