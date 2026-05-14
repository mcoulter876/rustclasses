using System;
using System.Collections.Generic;
using ConVar;
using Oxide.Core;
using UnityEngine;

// Token: 0x020008A0 RID: 2208
public class HelicopterTurret : MonoBehaviour
{
	// Token: 0x06004A8E RID: 19086 RVA: 0x001B3554 File Offset: 0x001B1754
	public void SetTarget(global::BaseCombatEntity newTarget)
	{
		if (Interface.CallHook("OnHelicopterTarget", this, newTarget) != null)
		{
			return;
		}
		this._target = newTarget;
		this.UpdateTargetVisibility();
	}

	// Token: 0x06004A8F RID: 19087 RVA: 0x001B3574 File Offset: 0x001B1774
	public bool NeedsNewTarget()
	{
		return !this.HasTarget() || (!this.targetVisible && this.TimeSinceTargetLastSeen() > this.loseTargetAfter);
	}

	// Token: 0x06004A90 RID: 19088 RVA: 0x001B3598 File Offset: 0x001B1798
	public bool UpdateTargetFromList(List<global::PatrolHelicopterAI.targetinfo> newTargetList)
	{
		int num = UnityEngine.Random.Range(0, newTargetList.Count);
		int i = newTargetList.Count;
		while (i >= 0)
		{
			i--;
			global::PatrolHelicopterAI.targetinfo targetinfo = newTargetList[num];
			if (targetinfo != null && targetinfo.ent != null && targetinfo.IsVisible() && this.InFiringArc(targetinfo.ply))
			{
				this.SetTarget(targetinfo.ply);
				return true;
			}
			num++;
			if (num >= newTargetList.Count)
			{
				num = 0;
			}
		}
		return false;
	}

	// Token: 0x06004A91 RID: 19089 RVA: 0x001B3610 File Offset: 0x001B1810
	public bool TargetVisible()
	{
		this.UpdateTargetVisibility();
		return this.targetVisible;
	}

	// Token: 0x06004A92 RID: 19090 RVA: 0x001B3620 File Offset: 0x001B1820
	public float TimeSinceTargetLastSeen()
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastSeenTargetTime;
	}

	// Token: 0x06004A93 RID: 19091 RVA: 0x001B3630 File Offset: 0x001B1830
	public bool HasTarget()
	{
		return this._target != null;
	}

	// Token: 0x06004A94 RID: 19092 RVA: 0x001B3640 File Offset: 0x001B1840
	public void ClearTarget()
	{
		this._target = null;
		this.targetVisible = false;
	}

	// Token: 0x06004A95 RID: 19093 RVA: 0x001B3650 File Offset: 0x001B1850
	public void TurretThink()
	{
		if (this.HasTarget() && this.TimeSinceTargetLastSeen() > this.loseTargetAfter * 2f)
		{
			this.ClearTarget();
		}
		if (!this.HasTarget())
		{
			return;
		}
		if (UnityEngine.Time.time - this.lastBurstTime > this.burstLength + this.timeBetweenBursts && this.TargetVisible())
		{
			this.lastBurstTime = UnityEngine.Time.time;
		}
		if (UnityEngine.Time.time < this.lastBurstTime + this.burstLength && UnityEngine.Time.time - this.lastFireTime >= this.fireRate && this.InFiringArc(this._target))
		{
			this.lastFireTime = UnityEngine.Time.time;
			this.FireGun();
		}
	}

	// Token: 0x06004A96 RID: 19094 RVA: 0x001B3700 File Offset: 0x001B1900
	public void FireGun()
	{
		this._heliAI.FireGun(this._target.transform.position + new Vector3(0f, 0.25f, 0f), ConVar.PatrolHelicopter.bulletAccuracy, this.left);
	}

	// Token: 0x06004A97 RID: 19095 RVA: 0x001B374C File Offset: 0x001B194C
	public Vector3 GetPositionForEntity(global::BaseCombatEntity potentialtarget)
	{
		return potentialtarget.transform.position;
	}

	// Token: 0x06004A98 RID: 19096 RVA: 0x001B375C File Offset: 0x001B195C
	public float AngleToTarget(global::BaseCombatEntity potentialtarget)
	{
		Vector3 positionForEntity = this.GetPositionForEntity(potentialtarget);
		Vector3 position = this.muzzleTransform.position;
		Vector3 normalized = (positionForEntity - position).normalized;
		return Vector3.Angle(this.left ? (-this._heliAI.transform.right) : this._heliAI.transform.right, normalized);
	}

	// Token: 0x06004A99 RID: 19097 RVA: 0x001B37C0 File Offset: 0x001B19C0
	public bool InFiringArc(global::BaseCombatEntity potentialtarget)
	{
		object obj = Interface.CallHook("CanBeTargeted", potentialtarget, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.AngleToTarget(potentialtarget) < 80f;
	}

	// Token: 0x06004A9A RID: 19098 RVA: 0x001B37F8 File Offset: 0x001B19F8
	public void UpdateTargetVisibility()
	{
		if (!this.HasTarget())
		{
			return;
		}
		Vector3 position = this._target.transform.position;
		global::BasePlayer basePlayer = this._target as global::BasePlayer;
		if (basePlayer)
		{
			position = basePlayer.eyes.position;
		}
		bool flag = false;
		float num = Vector3.Distance(position, this.muzzleTransform.position);
		Vector3 normalized = (position - this.muzzleTransform.position).normalized;
		RaycastHit raycastHit;
		if (num < this.maxTargetRange && this.InFiringArc(this._target) && global::GamePhysics.Trace(new Ray(this.muzzleTransform.position + normalized * 6f, normalized), 0f, out raycastHit, num * 1.1f, 1218652417, QueryTriggerInteraction.UseGlobal, null) && raycastHit.collider.gameObject.ToBaseEntity(false) == this._target)
		{
			flag = true;
		}
		if (flag)
		{
			this.lastSeenTargetTime = UnityEngine.Time.realtimeSinceStartup;
		}
		this.targetVisible = flag;
	}

	// Token: 0x04003741 RID: 14145
	public global::PatrolHelicopterAI _heliAI;

	// Token: 0x04003742 RID: 14146
	public float fireRate = 0.125f;

	// Token: 0x04003743 RID: 14147
	public float burstLength = 3f;

	// Token: 0x04003744 RID: 14148
	public float timeBetweenBursts = 3f;

	// Token: 0x04003745 RID: 14149
	public float maxTargetRange = 300f;

	// Token: 0x04003746 RID: 14150
	public float loseTargetAfter = 5f;

	// Token: 0x04003747 RID: 14151
	public Transform gun_yaw;

	// Token: 0x04003748 RID: 14152
	public Transform gun_pitch;

	// Token: 0x04003749 RID: 14153
	public Transform muzzleTransform;

	// Token: 0x0400374A RID: 14154
	public bool left;

	// Token: 0x0400374B RID: 14155
	public global::BaseCombatEntity _target;

	// Token: 0x0400374C RID: 14156
	private float lastBurstTime = float.NegativeInfinity;

	// Token: 0x0400374D RID: 14157
	private float lastFireTime = float.NegativeInfinity;

	// Token: 0x0400374E RID: 14158
	private float lastSeenTargetTime = float.NegativeInfinity;

	// Token: 0x0400374F RID: 14159
	private bool targetVisible;
}
