using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001871 RID: 6257
	[global::SoftRequireComponent(typeof(global::WeaponlessShootingComponent), typeof(SenseComponent))]
	public class NpcShootingComponent : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x0600909E RID: 37022 RVA: 0x00335DE8 File Offset: 0x00333FE8
		public global::BaseProjectile WeaponTemplate
		{
			get
			{
				global::BaseProjectile result;
				if ((result = this._weaponTemplate) == null)
				{
					result = (this._weaponTemplate = this.weaponEntityPrefab.Get().GetComponent<global::BaseProjectile>());
				}
				return result;
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x0600909F RID: 37023 RVA: 0x00335E18 File Offset: 0x00334018
		private global::WeaponlessShootingComponent Weapon
		{
			get
			{
				global::WeaponlessShootingComponent result;
				if ((result = this._weapon) == null)
				{
					result = (this._weapon = base.GetComponent<global::WeaponlessShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060090A0 RID: 37024 RVA: 0x00335E40 File Offset: 0x00334040
		private SenseComponent Senses
		{
			get
			{
				SenseComponent result;
				if ((result = this._senses) == null)
				{
					result = (this._senses = base.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060090A1 RID: 37025 RVA: 0x00335E68 File Offset: 0x00334068
		private LimitedTurnNavAgent Agent
		{
			get
			{
				LimitedTurnNavAgent result;
				if ((result = this._agent) == null)
				{
					result = (this._agent = base.GetComponent<LimitedTurnNavAgent>());
				}
				return result;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060090A2 RID: 37026 RVA: 0x00335E90 File Offset: 0x00334090
		private Vector3 EyePosition
		{
			get
			{
				return this.Senses.EyePosition;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x060090A3 RID: 37027 RVA: 0x00335EA0 File Offset: 0x003340A0
		private float minTimeBetweenShots
		{
			get
			{
				return this.WeaponTemplate.repeatDelay;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060090A4 RID: 37028 RVA: 0x00335EB0 File Offset: 0x003340B0
		private float reloadTime
		{
			get
			{
				if (this.reloadTimeOverride <= 0f)
				{
					return this.WeaponTemplate.reloadTime;
				}
				return this.reloadTimeOverride;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060090A5 RID: 37029 RVA: 0x00335ED4 File Offset: 0x003340D4
		private int magazineSize
		{
			get
			{
				if (this.magazineSizeOverride <= 0)
				{
					return this.WeaponTemplate.primaryMagazine.definition.builtInSize;
				}
				return this.magazineSizeOverride;
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060090A6 RID: 37030 RVA: 0x00335EFC File Offset: 0x003340FC
		private float maxEffectiveRange
		{
			get
			{
				return this.WeaponTemplate.effectiveRange;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060090A7 RID: 37031 RVA: 0x00335F0C File Offset: 0x0033410C
		public bool IsReloading
		{
			get
			{
				return this.remainingReloadTime > 0f;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060090A8 RID: 37032 RVA: 0x00335F1C File Offset: 0x0033411C
		// (set) Token: 0x060090A9 RID: 37033 RVA: 0x00335F24 File Offset: 0x00334124
		public bool AllowShooting { get; set; } = true;

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x060090AA RID: 37034 RVA: 0x00335F30 File Offset: 0x00334130
		// (set) Token: 0x060090AB RID: 37035 RVA: 0x00335F38 File Offset: 0x00334138
		public bool AllowBeingAccurate { get; set; } = true;

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060090AC RID: 37036 RVA: 0x00335F44 File Offset: 0x00334144
		// (set) Token: 0x060090AD RID: 37037 RVA: 0x00335F4C File Offset: 0x0033414C
		public bool OnlyShootIfTargetIsVisible { get; set; } = true;

		// Token: 0x060090AE RID: 37038 RVA: 0x00335F58 File Offset: 0x00334158
		public override void InitShared()
		{
			this.Reset();
			this.currentAmmo = this.magazineSize;
		}

		// Token: 0x060090AF RID: 37039 RVA: 0x00335F6C File Offset: 0x0033416C
		private void Reset()
		{
			this.remainingReloadTime = 0f;
			this.remainingTimeBeforeNextShot = 0f;
			this.remainingNormTimeBeforeAccurateShot = 1f;
			this.remainingShotsInCurrentBurst = null;
		}

		// Token: 0x060090B0 RID: 37040 RVA: 0x00335F9C File Offset: 0x0033419C
		private void OnDisable()
		{
			this.Reset();
		}

		// Token: 0x060090B1 RID: 37041 RVA: 0x00335FA4 File Offset: 0x003341A4
		private void Update()
		{
			global::BaseCombatEntity baseCombatEntity;
			if (base.baseEntity.Is(out baseCombatEntity) && baseCombatEntity.IsDead())
			{
				return;
			}
			global::BaseEntity baseEntity;
			this.Senses.FindTarget(out baseEntity);
			SenseComponent.VisibilityStatus visibilityStatus;
			if (baseEntity != null && this.Senses.GetVisibilityStatus(baseEntity, out visibilityStatus) && !visibilityStatus.IsAware && visibilityStatus.timeNotVisible > 6f && (float)this.currentAmmo < (float)this.magazineSize * 0.5f && this.TryReload())
			{
				return;
			}
			if (this.remainingReloadTime > 0f)
			{
				this.remainingReloadTime -= Time.deltaTime;
				if (this.remainingReloadTime <= 0f)
				{
					this.remainingReloadTime = 0f;
					this.currentAmmo = this.magazineSize;
				}
				return;
			}
			this.remainingTimeBeforeNextShot -= Time.deltaTime;
			if (baseEntity == null)
			{
				this.Reset();
				return;
			}
			this.remainingNormTimeBeforeAccurateShot -= Time.deltaTime / this.GetDesiredTimeBetweenAccurateShotsFor(baseEntity);
			Vector3 a;
			if (this.AllowShooting && this.remainingTimeBeforeNextShot <= 0f && !this.Agent.IsSprinting && this.Senses.FindLKP(baseEntity, out a, false, false, true) && Vector3.Angle(base.baseEntity.transform.forward, (a - base.baseEntity.transform.position).WithY(0f)) < 5f)
			{
				this.remainingTimeBeforeNextShot += this.Shoot(baseEntity);
				if (this.remainingTimeBeforeNextShot < 0f)
				{
					this.remainingTimeBeforeNextShot = 0f;
				}
			}
		}

		// Token: 0x060090B2 RID: 37042 RVA: 0x00336148 File Offset: 0x00334348
		private float GetDesiredTimeBetweenAccurateShotsFor(global::BaseEntity target)
		{
			SenseComponent.VisibilityStatus visibilityStatus;
			if (!this.Senses.GetVisibilityStatus(target, out visibilityStatus))
			{
				return this.maxTimeBetweenAccurateShots;
			}
			return Mathx.RemapValClamped(visibilityStatus.Accuracy, 1f, 0f, this.minTimeBetweenAccurateShots, this.maxTimeBetweenAccurateShots);
		}

		// Token: 0x060090B3 RID: 37043 RVA: 0x00336190 File Offset: 0x00334390
		public bool CanShootFromAt(Vector3 potentialLocation, Vector3 targetLocation, string debugCategory = "shoot trace")
		{
			return !this.Senses.IsLineOccluded(potentialLocation, targetLocation, 1218519297, debugCategory);
		}

		// Token: 0x060090B4 RID: 37044 RVA: 0x003361A8 File Offset: 0x003343A8
		private float Shoot(global::BaseEntity target)
		{
			float result;
			using (TimeWarning.New("NpcShootingComponent.Shoot", 0))
			{
				SenseComponent.VisibilityStatus visibilityStatus;
				Vector3 vector;
				if (!this.Senses.GetVisibilityStatus(target, out visibilityStatus))
				{
					result = 0f;
				}
				else if (!this.Senses.FindLKP(target, out vector, false, false, true))
				{
					result = 0f;
				}
				else
				{
					Vector3 entityPointToShootAt = NpcShootingComponent.GetEntityPointToShootAt(target, vector);
					Vector3 vector2 = entityPointToShootAt;
					bool flag = true;
					if (visibilityStatus.IsVisible && visibilityStatus.IsAware)
					{
						float num = 0.1f;
						float num2 = 0.1f;
						flag = (!this.AllowBeingAccurate || this.remainingNormTimeBeforeAccurateShot > 0f);
						if (flag)
						{
							Vector3 extents = target.bounds.extents;
							num += extents.x;
							num2 += extents.y;
						}
						else
						{
							this.remainingNormTimeBeforeAccurateShot = 1f;
						}
						vector2 += this.CalculateSpreadOffset(entityPointToShootAt, num, num2);
					}
					else
					{
						if (this.OnlyShootIfTargetIsVisible || visibilityStatus.timeNotVisible >= 5f)
						{
							return 0f;
						}
						vector2 += this.CalculateSpreadOffset(entityPointToShootAt, 0.1f, 0.1f);
					}
					Vector3 muzzleEstimatedPositionOnServer = this.GetMuzzleEstimatedPositionOnServer(vector, false);
					if (!flag && !this.CanShootFromAt(muzzleEstimatedPositionOnServer, vector2, "shoot trace") && !this.Senses.FindLKP(target, out vector2, true, false, false))
					{
						result = 1f;
					}
					else
					{
						this.Weapon.Shoot(muzzleEstimatedPositionOnServer, vector2, this.bulletDamage);
						base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_Attack"));
						if (visibilityStatus.IsAware && visibilityStatus.IsVisible)
						{
							SingletonComponent<NpcNoiseManager>.Instance.OnNpcWeaponShot(base.baseEntity, target, vector2);
						}
						this.currentAmmo--;
						if (this.currentAmmo <= 0 && this.TryReload())
						{
							result = 0f;
						}
						else
						{
							if (this.fireInBursts)
							{
								float distanceRatio = Mathx.RemapValClamped(Vector3.Distance(this.EyePosition, entityPointToShootAt), 0f, this.maxEffectiveRange, 0f, 1f);
								if (this.remainingShotsInCurrentBurst == null)
								{
									this.UpdateBurstFire(distanceRatio);
								}
								this.remainingShotsInCurrentBurst--;
								int? num3 = this.remainingShotsInCurrentBurst;
								int num4 = 0;
								if (num3.GetValueOrDefault() <= num4 & num3 != null)
								{
									return this.UpdateBurstFire(distanceRatio);
								}
							}
							result = this.minTimeBetweenShots;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060090B5 RID: 37045 RVA: 0x00336460 File Offset: 0x00334660
		private bool TryReload()
		{
			if (this.IsReloading || this.currentAmmo >= this.magazineSize)
			{
				return false;
			}
			this.Reset();
			this.remainingReloadTime = this.reloadTime;
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_Reload"));
			return true;
		}

		// Token: 0x060090B6 RID: 37046 RVA: 0x003364B0 File Offset: 0x003346B0
		private Vector3 CalculateSpreadOffset(Vector3 targetPos, float spreadX = 0.1f, float spreadY = 0.1f)
		{
			Vector3 normalized = (targetPos - this.EyePosition).normalized;
			Vector3 rhs = Vector3.up;
			if (Mathf.Abs(Vector3.Dot(normalized, Vector3.up)) > 0.99f)
			{
				rhs = Vector3.right;
			}
			Vector3 normalized2 = Vector3.Cross(normalized, rhs).normalized;
			Vector3 normalized3 = Vector3.Cross(normalized2, normalized).normalized;
			float f = UnityEngine.Random.Range(0f, 6.2831855f);
			return normalized2 * Mathf.Cos(f) * spreadX + normalized3 * Mathf.Sin(f) * spreadY;
		}

		// Token: 0x060090B7 RID: 37047 RVA: 0x00336550 File Offset: 0x00334750
		private float UpdateBurstFire(float distanceRatio)
		{
			int maxExclusive = Mathf.Min(10, this.currentAmmo);
			if (distanceRatio < 0.4f)
			{
				this.remainingShotsInCurrentBurst = new int?(UnityEngine.Random.Range(1, maxExclusive));
				return UnityEngine.Random.Range(0.3f, 0.4f);
			}
			if (distanceRatio < 0.75f)
			{
				this.remainingShotsInCurrentBurst = new int?(UnityEngine.Random.Range(1, maxExclusive));
				return UnityEngine.Random.Range(0.5f, 1.2f);
			}
			this.remainingShotsInCurrentBurst = new int?(1);
			return UnityEngine.Random.Range(0.5f, 1.5f);
		}

		// Token: 0x060090B8 RID: 37048 RVA: 0x003365DC File Offset: 0x003347DC
		public static Vector3 GetEntityPointToShootAt(global::BaseEntity entity, Vector3 entityGroundPos)
		{
			return entityGroundPos + entity.bounds.extents.y * Vector3.up;
		}

		// Token: 0x060090B9 RID: 37049 RVA: 0x00336600 File Offset: 0x00334800
		public Vector3 GetMuzzleEstimatedPositionOnServer(Vector3 targetGroundPos, bool noZ = false)
		{
			Quaternion rhs = Quaternion.LookRotation(targetGroundPos - base.baseEntity.transform.position);
			if (noZ)
			{
				return base.baseEntity.transform.TransformPoint(this.offset.WithZ(0f));
			}
			Quaternion rotation = Quaternion.Inverse(base.baseEntity.transform.rotation) * rhs;
			return base.baseEntity.transform.TransformPoint(rotation * this.offset.WithXY(0f, 0f) + this.offset.WithZ(0f));
		}

		// Token: 0x04008A94 RID: 35476
		[Header("Weapon Stats")]
		[SerializeField]
		private global::GameObjectRef weaponEntityPrefab;

		// Token: 0x04008A95 RID: 35477
		[SerializeField]
		private float bulletDamage = 20f;

		// Token: 0x04008A96 RID: 35478
		[SerializeField]
		private float minTimeBetweenAccurateShots = 0.5f;

		// Token: 0x04008A97 RID: 35479
		[SerializeField]
		private float maxTimeBetweenAccurateShots = 4f;

		// Token: 0x04008A98 RID: 35480
		[SerializeField]
		private bool fireInBursts = true;

		// Token: 0x04008A99 RID: 35481
		[SerializeField]
		private Vector3 offset = new Vector3(0.25f, 1.4f, 0.71f);

		// Token: 0x04008A9A RID: 35482
		[SerializeField]
		private int magazineSizeOverride;

		// Token: 0x04008A9B RID: 35483
		[SerializeField]
		private float reloadTimeOverride;

		// Token: 0x04008A9C RID: 35484
		private global::BaseProjectile _weaponTemplate;

		// Token: 0x04008A9D RID: 35485
		private const float spreadWhenAccurate = 0.1f;

		// Token: 0x04008A9E RID: 35486
		private global::WeaponlessShootingComponent _weapon;

		// Token: 0x04008A9F RID: 35487
		private SenseComponent _senses;

		// Token: 0x04008AA0 RID: 35488
		private LimitedTurnNavAgent _agent;

		// Token: 0x04008AA1 RID: 35489
		private int currentAmmo;

		// Token: 0x04008AA2 RID: 35490
		private float remainingReloadTime;

		// Token: 0x04008AA3 RID: 35491
		private float remainingTimeBeforeNextShot;

		// Token: 0x04008AA4 RID: 35492
		private float remainingNormTimeBeforeAccurateShot;

		// Token: 0x04008AA5 RID: 35493
		private int? remainingShotsInCurrentBurst;
	}
}
