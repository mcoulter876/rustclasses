using System;
using UnityEngine;

// Token: 0x020008AE RID: 2222
public class SeekingServerProjectile : global::ServerProjectile
{
	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x06004B49 RID: 19273 RVA: 0x001B7E20 File Offset: 0x001B6020
	public float totalArmingPhaseDuration
	{
		get
		{
			return this.launchingDuration + this.armingDuration;
		}
	}

	// Token: 0x06004B4A RID: 19274 RVA: 0x001B7E30 File Offset: 0x001B6030
	public void NotifyOrphaned()
	{
		this.orphanedProjectile = true;
		this.orphanedTargetVector = UnityEngine.Random.onUnitSphere;
	}

	// Token: 0x06004B4B RID: 19275 RVA: 0x001B7E44 File Offset: 0x001B6044
	public virtual void UpdateTarget()
	{
		if (this.orphanedProjectile)
		{
			this.lockedTarget = null;
			return;
		}
		if (Time.realtimeSinceStartup >= this.nextTargetUpdateTime)
		{
			if (this.autoSeek)
			{
				this.lockedTarget = global::SeekerTarget.GetBestForPoint(base.transform.position, base.transform.forward, this.minLockDot, this.maxTrackDistance, global::SeekerTarget.SeekerStrength.LOW);
			}
			else
			{
				global::SeekerTarget bestForPoint = global::SeekerTarget.GetBestForPoint(base.transform.position, base.transform.forward, this.flareLockDot, this.maxTrackDistance, global::SeekerTarget.SeekerStrength.HIGH);
				if (bestForPoint != null)
				{
					this.lockedTarget = bestForPoint;
				}
			}
			this.nextTargetUpdateTime = Time.realtimeSinceStartup + 0.1f;
		}
		Vector3 vector;
		if (this.lockedTarget != null && this.lockedTarget.TryGetPosition(out vector))
		{
			this.seekingDestination = vector;
		}
		else
		{
			this.seekingDestination = base.transform.position + base.transform.forward * 1000f;
		}
		if (this.lockedTarget != null)
		{
			this.lockedTarget.SendOwnerMessage(base.baseEntity, "RadarLock");
		}
	}

	// Token: 0x06004B4C RID: 19276 RVA: 0x001B7F5C File Offset: 0x001B615C
	public Vector3 GetSeekingDestination()
	{
		return this.seekingDestination;
	}

	// Token: 0x06004B4D RID: 19277 RVA: 0x001B7F64 File Offset: 0x001B6164
	public override bool DoMovement()
	{
		float num = this.TimeSinceLaunch();
		if (num >= this.launchingDuration)
		{
			if (num < this.totalArmingPhaseDuration)
			{
				float num2 = num - this.launchingDuration;
				Vector3 a = Vector3.Lerp(this.initialDir, this.armingFinalDir, Mathf.Clamp01(num2 / this.armingDuration));
				base.CurrentVelocity = a * this.armingVelocity * this.armingVelocityCurve.Evaluate(num);
			}
			else
			{
				this.UpdateTarget();
				Vector3 normalized = base.CurrentVelocity.normalized;
				Vector3 normalized2;
				if (this.orphanedProjectile)
				{
					normalized2 = this.orphanedTargetVector;
					this.orphanedTargetVector = Quaternion.AngleAxis(this.orphanedVectorChangeRate * Time.deltaTime, this.orphanedRotationAxis) * this.orphanedTargetVector;
					if (UnityEngine.Random.value < 0.02f)
					{
						this.PickNewRotationAxis();
					}
				}
				else
				{
					normalized2 = (this.GetSeekingDestination() - base.transform.position).normalized;
				}
				Vector3 a2 = Vector3.MoveTowards(normalized, normalized2, Time.fixedDeltaTime * this.courseAdjustRate);
				a2.Normalize();
				float d = this.armingVelocity + this.velocityCurve.Evaluate(this.TimeSinceArmed() / this.velocityRampUpTime) * this.speed;
				base.CurrentVelocity = a2 * d;
			}
		}
		return base.DoMovement();
	}

	// Token: 0x06004B4E RID: 19278 RVA: 0x001B80B8 File Offset: 0x001B62B8
	public float TimeSinceArmed()
	{
		return this.TimeSinceLaunch() - this.totalArmingPhaseDuration;
	}

	// Token: 0x06004B4F RID: 19279 RVA: 0x001B80C8 File Offset: 0x001B62C8
	public float TimeSinceLaunch()
	{
		return Mathf.Max(Time.time - this.launchTime, 0f);
	}

	// Token: 0x06004B50 RID: 19280 RVA: 0x001B80E0 File Offset: 0x001B62E0
	public void EnableBoosters()
	{
		base.baseEntity.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.Invoke(new Action(this.DisableBoosters), 1f);
	}

	// Token: 0x06004B51 RID: 19281 RVA: 0x001B8108 File Offset: 0x001B6308
	public void DisableBoosters()
	{
		base.baseEntity.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06004B52 RID: 19282 RVA: 0x001B811C File Offset: 0x001B631C
	public override void InitializeVelocity(Vector3 overrideVel)
	{
		Vector3 normalized = overrideVel.normalized;
		this.launchTime = Time.time;
		this.initialDir = normalized;
		base.Invoke(new Action(this.EnableBoosters), 0.5f);
		base.InitializeVelocity(overrideVel);
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x001B8164 File Offset: 0x001B6364
	private void PickNewRotationAxis()
	{
		this.orphanedRotationAxis = Vector3.Cross(this.orphanedTargetVector, UnityEngine.Random.onUnitSphere).normalized;
	}

	// Token: 0x040037DF RID: 14303
	public float courseAdjustRate = 1f;

	// Token: 0x040037E0 RID: 14304
	public float maxTrackDistance = 500f;

	// Token: 0x040037E1 RID: 14305
	public float minLockDot;

	// Token: 0x040037E2 RID: 14306
	public float flareLockDot = 0.6f;

	// Token: 0x040037E3 RID: 14307
	public bool autoSeek;

	// Token: 0x040037E4 RID: 14308
	public float swimAfter = 6f;

	// Token: 0x040037E5 RID: 14309
	public float launchingDuration = 0.15f;

	// Token: 0x040037E6 RID: 14310
	public float armingDuration = 0.75f;

	// Token: 0x040037E7 RID: 14311
	public float velocityRampUpTime = 6f;

	// Token: 0x040037E8 RID: 14312
	public Vector3 armingFinalDir;

	// Token: 0x040037E9 RID: 14313
	public AnimationCurve airmingDirCurve;

	// Token: 0x040037EA RID: 14314
	public AnimationCurve armingVelocityCurve;

	// Token: 0x040037EB RID: 14315
	public float armingVelocity;

	// Token: 0x040037EC RID: 14316
	public AnimationCurve velocityCurve;

	// Token: 0x040037ED RID: 14317
	public float orphanedVectorChangeRate = 30f;

	// Token: 0x040037EE RID: 14318
	public global::SeekerTarget lockedTarget;

	// Token: 0x040037EF RID: 14319
	private float nextTargetUpdateTime = float.NegativeInfinity;

	// Token: 0x040037F0 RID: 14320
	private Vector3 seekingDestination;

	// Token: 0x040037F1 RID: 14321
	private float launchTime;

	// Token: 0x040037F2 RID: 14322
	private Vector3 initialDir = Vector3.forward;

	// Token: 0x040037F3 RID: 14323
	private bool orphanedProjectile;

	// Token: 0x040037F4 RID: 14324
	private Vector3 orphanedTargetVector;

	// Token: 0x040037F5 RID: 14325
	private Vector3 orphanedRotationAxis;
}
