using System;
using System.Collections.Generic;
using System.Text;
using ConVar;
using Facepunch;
using Oxide.Core;
using Rust;
using Rust.Ai;
using UnityEngine;

// Token: 0x020008A2 RID: 2210
public class PatrolHelicopterAI : global::BaseMonoBehaviour
{
	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x06004AA0 RID: 19104 RVA: 0x001B3A14 File Offset: 0x001B1C14
	public bool IsDead
	{
		get
		{
			return this.isDead;
		}
	}

	// Token: 0x06004AA1 RID: 19105 RVA: 0x001B3A1C File Offset: 0x001B1C1C
	[ServerVar]
	private void dumpstate()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[State] " + this._currentState.ToString());
		stringBuilder.AppendLine(string.Format("[Has Interest Zone] {0}", this.hasInterestZone));
		stringBuilder.AppendLine(string.Format("[Interest Zone] {0}", this.interestZoneOrigin));
		stringBuilder.AppendLine(string.Format("[Target Count] {0}", this._targetList.Count));
		stringBuilder.AppendLine(string.Format("[Retiring] {0}", this.isRetiring));
		stringBuilder.AppendLine(string.Format("[Has Entered Orbit] {0}", this.hasEnteredOrbit));
		stringBuilder.AppendLine(string.Format("[Breaking Orbit] {0}", this.breakingOrbit));
		stringBuilder.AppendLine(string.Format("[Orbit Distance] {0}", this.currentOrbitDistance));
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x06004AA2 RID: 19106 RVA: 0x001B3B24 File Offset: 0x001B1D24
	public void Awake()
	{
		if (ConVar.PatrolHelicopter.lifetimeMinutes == 0f)
		{
			base.Invoke(new Action(this.DestroyMe), 1f);
			return;
		}
		base.InvokeRepeating(new Action(this.UpdateWind), 0f, 1f / this.windFrequency);
		this._lastPos = base.transform.position;
		this.spawnTime = UnityEngine.Time.realtimeSinceStartup;
		this.InitializeAI();
	}

	// Token: 0x06004AA3 RID: 19107 RVA: 0x001B3B9C File Offset: 0x001B1D9C
	public void SetInitialDestination(Vector3 dest, float mapScaleDistance = 0.25f)
	{
		this.hasInterestZone = true;
		this.interestZoneOrigin = dest;
		Vector3 vector = global::TerrainMeta.RandomPointOffshore(false, true);
		vector.y = global::WaterLevel.GetWaterSurface(vector, false, false, null);
		if (mapScaleDistance == 0f)
		{
			vector = this.interestZoneOrigin + new Vector3(0f, 10f, 0f);
		}
		base.transform.position = vector;
		this.ExitCurrentState();
		dest.y += 45f;
		this.State_Move_Enter(dest);
	}

	// Token: 0x06004AA4 RID: 19108 RVA: 0x001B3C20 File Offset: 0x001B1E20
	public void Retire()
	{
		if (this.isRetiring)
		{
			return;
		}
		if (Interface.CallHook("OnHelicopterRetire", this) != null)
		{
			return;
		}
		base.Invoke(new Action(this.DestroyMe), 240f);
		float x = global::TerrainMeta.Size.x;
		float y = 200f;
		Vector3 vector = Vector3Ex.Range(-1f, 1f);
		vector.y = 0f;
		vector.Normalize();
		vector *= x * 20f;
		vector.y = y;
		this.ExitCurrentState();
		this.isRetiring = true;
		this.State_Move_Enter(vector);
	}

	// Token: 0x06004AA5 RID: 19109 RVA: 0x001B3CBC File Offset: 0x001B1EBC
	public void SetIdealRotation(Quaternion newTargetRot, float rotationSpeedOverride = -1f)
	{
		float num = (rotationSpeedOverride == -1f) ? Mathf.Clamp01(this.moveSpeed / (this.maxSpeed * 0.5f)) : rotationSpeedOverride;
		this.rotationSpeed = num * this.maxRotationSpeed;
		this.targetRotation = newTargetRot;
	}

	// Token: 0x06004AA6 RID: 19110 RVA: 0x001B3D04 File Offset: 0x001B1F04
	public Quaternion GetYawRotationTo(Vector3 targetDest)
	{
		Vector3 a = targetDest;
		a.y = 0f;
		Vector3 position = base.transform.position;
		position.y = 0f;
		Vector3 normalized = (a - position).normalized;
		if (!(normalized != Vector3.zero))
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(normalized);
	}

	// Token: 0x06004AA7 RID: 19111 RVA: 0x001B3D60 File Offset: 0x001B1F60
	public void SetTargetDestination(Vector3 targetDest, float minDist = 5f, float minDistForFacingRotation = 30f)
	{
		this.destination = targetDest;
		this.destination_min_dist = minDist;
		float num = Vector3.Distance(targetDest, base.transform.position);
		if (num > minDistForFacingRotation && !this.IsTargeting())
		{
			this.SetIdealRotation(this.GetYawRotationTo(this.destination), -1f);
		}
		this.targetThrottleSpeed = this.GetThrottleForDistance(num);
	}

	// Token: 0x06004AA8 RID: 19112 RVA: 0x001B3DC0 File Offset: 0x001B1FC0
	public bool AtDestination()
	{
		return Vector3Ex.Distance2D(base.transform.position, this.destination) < this.destination_min_dist;
	}

	// Token: 0x06004AA9 RID: 19113 RVA: 0x001B3DE0 File Offset: 0x001B1FE0
	public bool AtRotation()
	{
		return Quaternion.Angle(base.transform.rotation, this.targetRotation) <= 8f;
	}

	// Token: 0x06004AAA RID: 19114 RVA: 0x001B3E04 File Offset: 0x001B2004
	private void NoGoZoneAdded(global::PatrolHelicopterAI.DangerZone zone)
	{
		if (!global::PatrolHelicopterAI.use_danger_zones)
		{
			return;
		}
		if (Interface.CallHook("OnNoGoZoneAdded", this, zone) != null)
		{
			return;
		}
		if (zone.IsInMonument)
		{
			return;
		}
		this.ClearTargets();
		this.ExitCurrentState();
		this.State_Flee_Enter();
	}

	// Token: 0x06004AAB RID: 19115 RVA: 0x001B3E3C File Offset: 0x001B203C
	public float GetRandomYHeight()
	{
		return UnityEngine.Random.Range(35f, 45f);
	}

	// Token: 0x06004AAC RID: 19116 RVA: 0x001B3E50 File Offset: 0x001B2050
	public void MoveToDestination()
	{
		Vector3 vector = Vector3.Lerp(this._lastMoveDir, (this.destination - base.transform.position).normalized, UnityEngine.Time.deltaTime / this.courseAdjustLerpTime);
		this._lastMoveDir = vector;
		this.throttleSpeed = Mathf.Lerp(this.throttleSpeed, this.targetThrottleSpeed, UnityEngine.Time.deltaTime / 3f);
		float d = this.throttleSpeed * this.maxSpeed;
		this.TerrainPushback();
		Vector3 b = this.windVec * this.windForce * UnityEngine.Time.deltaTime;
		Vector3 a = vector * d * UnityEngine.Time.deltaTime;
		base.transform.position += a + b;
		this.moveSpeed = Mathf.Lerp(this.moveSpeed, Vector3.Distance(this._lastPos, base.transform.position) / UnityEngine.Time.deltaTime, UnityEngine.Time.deltaTime * 2f);
		this._lastPos = base.transform.position;
	}

	// Token: 0x06004AAD RID: 19117 RVA: 0x001B3F68 File Offset: 0x001B2168
	public void TerrainPushback()
	{
		if (this._currentState == global::PatrolHelicopterAI.aiState.DEATH && !this.forceTerrainPushback)
		{
			return;
		}
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction"
		});
		Vector3 vector = base.transform.position + new Vector3(0f, 2f, 0f);
		Vector3 normalized = (this.destination - vector).normalized;
		float b = Vector3.Distance(this.destination, base.transform.position);
		Ray ray = new Ray(vector, normalized);
		float num = 5f;
		float num2 = Mathf.Min(100f, b);
		Vector3 vector2 = Vector3.zero;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(ray, num, out raycastHit, num2 - num * 0.5f, mask))
		{
			float num3 = 1f - raycastHit.distance / num2;
			float d = this.terrainPushForce * num3;
			vector2 = Vector3.up * d;
		}
		Ray ray2 = new Ray(vector, this._lastMoveDir);
		float num4 = Mathf.Min(10f, b);
		RaycastHit raycastHit2;
		if (UnityEngine.Physics.SphereCast(ray2, num, out raycastHit2, num4 - num * 0.5f, mask))
		{
			float num5 = 1f - raycastHit2.distance / num4;
			float d2 = this.obstaclePushForce * num5;
			vector2 += this._lastMoveDir * d2 * -1f;
			vector2 += Vector3.up * d2;
		}
		int mask2 = LayerMask.GetMask(new string[]
		{
			"Water"
		});
		Ray ray3 = new Ray(vector, Vector3.down);
		float num6 = 10f;
		RaycastHit raycastHit3;
		if (global::GamePhysics.Trace(ray3, num, out raycastHit3, num6 - num * 0.5f, mask2, QueryTriggerInteraction.UseGlobal, null))
		{
			float num7 = 1f - raycastHit3.distance / num6;
			float d3 = this.obstaclePushForce * num7;
			vector2 += Vector3.up * d3;
		}
		this.pushVec = Vector3.Lerp(this.pushVec, vector2, UnityEngine.Time.deltaTime);
		base.transform.position += this.pushVec * UnityEngine.Time.deltaTime;
	}

	// Token: 0x06004AAE RID: 19118 RVA: 0x001B4194 File Offset: 0x001B2394
	public void UpdateRotation()
	{
		if (this.hasAimTarget)
		{
			Vector3 position = base.transform.position;
			position.y = 0f;
			Vector3 aimTarget = this._aimTarget;
			aimTarget.y = 0f;
			Vector3 normalized = (aimTarget - position).normalized;
			Vector3 vector = Vector3.Cross(normalized, Vector3.up);
			float num = Vector3.Angle(normalized, base.transform.right);
			float num2 = Vector3.Angle(normalized, -base.transform.right);
			if (this.aimDoorSide)
			{
				if (num < num2)
				{
					this.targetRotation = Quaternion.LookRotation(vector);
				}
				else
				{
					this.targetRotation = Quaternion.LookRotation(-vector);
				}
			}
			else
			{
				this.targetRotation = Quaternion.LookRotation(normalized);
			}
		}
		this.rotationSpeed = Mathf.Lerp(this.rotationSpeed, this.maxRotationSpeed, UnityEngine.Time.deltaTime / 2f);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this.targetRotation, this.rotationSpeed * UnityEngine.Time.deltaTime);
	}

	// Token: 0x06004AAF RID: 19119 RVA: 0x001B42AC File Offset: 0x001B24AC
	public void UpdateSpotlight()
	{
		if (this.hasInterestZone)
		{
			this.helicopterBase.spotlightTarget = new Vector3(this.interestZoneOrigin.x, global::TerrainMeta.HeightMap.GetHeight(this.interestZoneOrigin), this.interestZoneOrigin.z);
			return;
		}
		this.helicopterBase.spotlightTarget = Vector3.zero;
	}

	// Token: 0x06004AB0 RID: 19120 RVA: 0x001B4308 File Offset: 0x001B2508
	public void Update()
	{
		if (this.helicopterBase.isClient)
		{
			return;
		}
		global::PatrolHelicopterAI.heliInstance = this;
		this.UpdateTargetList();
		this.MoveToDestination();
		this.UpdateRotation();
		this.UpdateSpotlight();
		this.anim.UpdateAnimation();
		this.anim.UpdateLastPosition();
		this.AIThink();
		this.DoMachineGuns();
		if (this.timeSinceRestrictedPatrolSize > 240f && this.restrictedPatrolSize)
		{
			this.restrictedPatrolSize = false;
			this.timeSinceRestrictedPatrolSize = 0f;
		}
		if (!this.isRetiring && !this.isDead)
		{
			float num = Mathf.Max(this.spawnTime + ConVar.PatrolHelicopter.lifetimeMinutes * 60f, this.lastDamageTime + 180f);
			if (UnityEngine.Time.realtimeSinceStartup > num)
			{
				this.Retire();
			}
		}
	}

	// Token: 0x06004AB1 RID: 19121 RVA: 0x001B43D8 File Offset: 0x001B25D8
	public void FixedUpdate()
	{
		if (this._currentState == global::PatrolHelicopterAI.aiState.DEATH)
		{
			this.PhysicsDeathCheck();
		}
	}

	// Token: 0x06004AB2 RID: 19122 RVA: 0x001B43EC File Offset: 0x001B25EC
	public void OtherDamaged(global::HitInfo info)
	{
		global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		if (global::PatrolHelicopterAI.use_danger_zones)
		{
			this.UpdateDangerZones(basePlayer.transform.position, info.damageTypes.Total(), basePlayer, null);
		}
	}

	// Token: 0x06004AB3 RID: 19123 RVA: 0x001B4434 File Offset: 0x001B2634
	public void WeakspotDamaged(global::PatrolHelicopter.weakspot weak, global::HitInfo info)
	{
		global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		if (global::PatrolHelicopterAI.use_danger_zones)
		{
			this.UpdateDangerZones(basePlayer.transform.position, info.damageTypes.Total(), basePlayer, weak);
			return;
		}
		this.TryStrafePlayer(info, 5f);
	}

	// Token: 0x06004AB4 RID: 19124 RVA: 0x001B448C File Offset: 0x001B268C
	public void TryStrafePlayer(global::HitInfo info, float timeSinceDamagedThreshold)
	{
		if (this.isRetiring)
		{
			return;
		}
		if (!this.IsAlive())
		{
			return;
		}
		if (this._currentState == global::PatrolHelicopterAI.aiState.FLEE)
		{
			return;
		}
		global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
		bool flag = this.ValidRocketTarget(basePlayer);
		bool flag2 = flag && this.CanStrafe();
		bool flag3 = !flag && this.CanUseNapalm();
		float num = UnityEngine.Time.realtimeSinceStartup - this.lastDamageTime;
		this.lastDamageTime = UnityEngine.Time.realtimeSinceStartup;
		if (num < timeSinceDamagedThreshold && basePlayer != null && (flag2 || flag3))
		{
			this.ExitCurrentState();
			this.State_Strafe_Enter(basePlayer, flag3);
		}
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x001B4518 File Offset: 0x001B2718
	public void CriticalDamage()
	{
		this.isDead = true;
		this.ExitCurrentState();
		this.State_Death_Enter();
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x001B4530 File Offset: 0x001B2730
	public void DoMachineGuns()
	{
		if (this._targetList.Count > 0)
		{
			if (this.leftGun.NeedsNewTarget())
			{
				this.leftGun.UpdateTargetFromList(this._targetList);
			}
			if (this.rightGun.NeedsNewTarget())
			{
				this.rightGun.UpdateTargetFromList(this._targetList);
			}
		}
		this.leftGun.TurretThink();
		this.rightGun.TurretThink();
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x001B45A0 File Offset: 0x001B27A0
	public void FireGun(Vector3 targetPos, float aimCone, bool left)
	{
		if (ConVar.PatrolHelicopter.guns == 0)
		{
			return;
		}
		Vector3 vector = (left ? this.helicopterBase.left_gun_muzzle.transform : this.helicopterBase.right_gun_muzzle.transform).position;
		Vector3 normalized = (targetPos - vector).normalized;
		vector += normalized * 2f;
		Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(aimCone, normalized, true);
		RaycastHit hit;
		if (global::GamePhysics.Trace(new Ray(vector, modifiedAimConeDirection), 0f, out hit, 300f, 1220225809, QueryTriggerInteraction.UseGlobal, null))
		{
			targetPos = hit.point;
			if (hit.collider)
			{
				global::BaseEntity entity = hit.GetEntity();
				if (entity && entity != this.helicopterBase)
				{
					global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
					global::HitInfo info = new global::HitInfo(this.helicopterBase, entity, Rust.DamageType.Bullet, this.helicopterBase.bulletDamage * ConVar.PatrolHelicopter.bulletDamageScale, hit.point);
					if (baseCombatEntity)
					{
						baseCombatEntity.OnAttacked(info);
						if (baseCombatEntity is global::BasePlayer)
						{
							global::Effect.server.ImpactEffect(new global::HitInfo
							{
								HitPositionWorld = hit.point - modifiedAimConeDirection * 0.25f,
								HitNormalWorld = -modifiedAimConeDirection,
								HitMaterial = global::StringPool.Get("Flesh")
							}, null);
						}
					}
					else
					{
						entity.OnAttacked(info);
					}
				}
			}
		}
		else
		{
			targetPos = vector + modifiedAimConeDirection * 300f;
		}
		this.helicopterBase.ClientRPC(global::RpcTarget.NetworkGroup("FireGun"), left, targetPos);
	}

	// Token: 0x06004AB8 RID: 19128 RVA: 0x001B4738 File Offset: 0x001B2938
	public bool CanInterruptState()
	{
		global::PatrolHelicopterAI.aiState currentState = this._currentState;
		return currentState == global::PatrolHelicopterAI.aiState.IDLE || currentState == global::PatrolHelicopterAI.aiState.MOVE || currentState == global::PatrolHelicopterAI.aiState.PATROL;
	}

	// Token: 0x06004AB9 RID: 19129 RVA: 0x001B4760 File Offset: 0x001B2960
	public bool IsAlive()
	{
		return !this.isDead && this._currentState != global::PatrolHelicopterAI.aiState.DEATH;
	}

	// Token: 0x06004ABA RID: 19130 RVA: 0x001B4778 File Offset: 0x001B2978
	public void DestroyMe()
	{
		if (this.dangerZones != null)
		{
			this.helicopterBase.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06004ABB RID: 19131 RVA: 0x001B4790 File Offset: 0x001B2990
	public Vector3 GetLastMoveDir()
	{
		return this._lastMoveDir;
	}

	// Token: 0x06004ABC RID: 19132 RVA: 0x001B4798 File Offset: 0x001B2998
	public Vector3 GetMoveDirection()
	{
		return (this.destination - base.transform.position).normalized;
	}

	// Token: 0x06004ABD RID: 19133 RVA: 0x001B47C4 File Offset: 0x001B29C4
	public float GetMoveSpeed()
	{
		return this.moveSpeed;
	}

	// Token: 0x06004ABE RID: 19134 RVA: 0x001B47CC File Offset: 0x001B29CC
	public float GetMaxRotationSpeed()
	{
		return this.maxRotationSpeed;
	}

	// Token: 0x06004ABF RID: 19135 RVA: 0x001B47D4 File Offset: 0x001B29D4
	public bool IsTargeting()
	{
		return this.hasAimTarget;
	}

	// Token: 0x06004AC0 RID: 19136 RVA: 0x001B47DC File Offset: 0x001B29DC
	public void UpdateWind()
	{
		this.targetWindVec = UnityEngine.Random.onUnitSphere;
	}

	// Token: 0x06004AC1 RID: 19137 RVA: 0x001B47EC File Offset: 0x001B29EC
	public void SetAimTarget(Vector3 aimTarg, bool isDoorSide)
	{
		if (this.movementLockingAiming)
		{
			return;
		}
		this.hasAimTarget = true;
		this._aimTarget = aimTarg;
		this.aimDoorSide = isDoorSide;
	}

	// Token: 0x06004AC2 RID: 19138 RVA: 0x001B480C File Offset: 0x001B2A0C
	public void ClearAimTarget()
	{
		this.hasAimTarget = false;
		this._aimTarget = Vector3.zero;
	}

	// Token: 0x06004AC3 RID: 19139 RVA: 0x001B4820 File Offset: 0x001B2A20
	public void UpdateTargetList()
	{
		global::BasePlayer strafeTarget = null;
		bool flag = false;
		bool shouldUseNapalm = false;
		float num = 0f;
		global::PatrolHelicopterAI.targetinfo targetinfo = null;
		for (int i = this._targetList.Count - 1; i >= 0; i--)
		{
			global::PatrolHelicopterAI.targetinfo targetinfo2 = this._targetList[i];
			if (targetinfo2 == null || !targetinfo2.ent.IsValid())
			{
				this.RemoveTargetAt(i);
			}
			else if (global::PatrolHelicopterAI.use_danger_zones && this.IsInNoGoZone(targetinfo2.ply.transform.position))
			{
				this.RemoveTargetAt(i);
			}
			else if (ConVar.AI.ignoreplayers || Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(targetinfo2.ply))
			{
				this.RemoveTargetAt(i);
			}
			else if (global::DeepSeaManager.IsInsideDeepSea(targetinfo2.ply))
			{
				this.RemoveTargetAt(i);
			}
			else
			{
				this.UpdateTargetLineOfSightTime(targetinfo2);
				bool flag2 = targetinfo2.ply ? targetinfo2.ply.IsDead() : (targetinfo2.ent.Health() <= 0f);
				if (targetinfo2.TimeSinceSeen() >= 6f || flag2)
				{
					bool flag3 = UnityEngine.Random.Range(0f, 1f) >= 0f;
					if ((this.CanStrafe() || this.CanUseNapalm()) && this.IsAlive() && !flag && !flag2 && (targetinfo2.ply == this.leftGun._target || targetinfo2.ply == this.rightGun._target) && flag3)
					{
						shouldUseNapalm = (!this.ValidRocketTarget(targetinfo2.ply) || UnityEngine.Random.Range(0f, 1f) > 0.75f);
						flag = true;
						strafeTarget = targetinfo2.ply;
					}
					this.RemoveTargetAt(i);
					if (this.leftGun._target == targetinfo2.ply)
					{
						this.leftGun._target = null;
					}
					if (this.rightGun._target == targetinfo2.ply)
					{
						this.rightGun._target = null;
					}
				}
				global::PatrolHelicopterAI.DangerZone dangerZone;
				if (global::PatrolHelicopterAI.use_danger_zones && !flag && (this.CanStrafe() || this.CanUseNapalm()) && this.IsAlive() && (UnityEngine.Time.realtimeSinceStartup - this.lastNapalmTime > 20f || UnityEngine.Time.realtimeSinceStartup - this.lastStrafeTime > 15f) && this.IsInDangerZone(targetinfo2.ply.transform.position, out dangerZone) && dangerZone != null && dangerZone.Score > num)
				{
					num = dangerZone.Score;
					targetinfo = targetinfo2;
				}
			}
		}
		if (global::PatrolHelicopterAI.use_danger_zones && !flag && targetinfo != null)
		{
			shouldUseNapalm = (!this.ValidRocketTarget(targetinfo.ply) || UnityEngine.Random.Range(0f, 1f) > 0.75f);
			flag = true;
			strafeTarget = targetinfo.ply;
		}
		this.AddNewTargetsToList();
		if (flag && !this.isRetiring && !this.isDead)
		{
			this.ExitCurrentState();
			this.State_Strafe_Enter(strafeTarget, shouldUseNapalm);
		}
	}

	// Token: 0x06004AC4 RID: 19140 RVA: 0x001B4B34 File Offset: 0x001B2D34
	private void UpdateTargetLineOfSightTime(global::PatrolHelicopterAI.targetinfo targ)
	{
		if (UnityEngine.Time.realtimeSinceStartup > targ.nextLOSCheck)
		{
			targ.nextLOSCheck = UnityEngine.Time.realtimeSinceStartup + 1f;
			if (this.PlayerVisible(targ.ply))
			{
				targ.lastSeenTime = UnityEngine.Time.realtimeSinceStartup;
				targ.visibleFor += 1f;
				return;
			}
			targ.visibleFor = 0f;
		}
	}

	// Token: 0x06004AC5 RID: 19141 RVA: 0x001B4B98 File Offset: 0x001B2D98
	private void AddNewTargetsToList()
	{
		using (TimeWarning.New("PatrolHelicoperAI.AddNewTargetsToList", 0))
		{
			if (!ConVar.AI.ignoreplayers)
			{
				using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
				{
					global::BaseEntity.Query.Server.GetPlayersInSphere(base.transform.position, 150f, pooledList, global::BaseEntity.Query.DistanceCheckType.None, false);
					foreach (global::BasePlayer basePlayer in pooledList)
					{
						if (!(basePlayer == null) && !Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer))
						{
							using (TimeWarning.New("PatrolHelicoperAI.SafeZone", 0))
							{
								if (basePlayer.InSafeZone())
								{
									continue;
								}
							}
							if (!basePlayer.IsInTutorial && !global::DeepSeaManager.IsInsideDeepSea(basePlayer))
							{
								using (TimeWarning.New("PatrolHelicoperAI.NoGoZone", 0))
								{
									if (global::PatrolHelicopterAI.use_danger_zones && this.IsInNoGoZone(basePlayer.transform.position))
									{
										continue;
									}
								}
								if (!this.IsAlreadyInTargets(basePlayer) && basePlayer.GetThreatLevel() > 0.5f && this.PlayerVisible(basePlayer))
								{
									this.TryAddTarget(basePlayer);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004AC6 RID: 19142 RVA: 0x001B4D50 File Offset: 0x001B2F50
	private bool TryAddTarget(global::BasePlayer ply)
	{
		if (this.IsAlreadyInTargets(ply))
		{
			return false;
		}
		this._targetList.Add(new global::PatrolHelicopterAI.targetinfo(ply, ply));
		this._targetSet.Add(ply);
		return true;
	}

	// Token: 0x06004AC7 RID: 19143 RVA: 0x001B4D80 File Offset: 0x001B2F80
	private void RemoveTargetAt(int i)
	{
		global::BasePlayer ply = this._targetList[i].ply;
		this._targetSet.Remove(ply);
		this._targetList.RemoveAt(i);
	}

	// Token: 0x06004AC8 RID: 19144 RVA: 0x001B4DB8 File Offset: 0x001B2FB8
	private void ClearTargets()
	{
		this._targetList.Clear();
		this._targetSet.Clear();
	}

	// Token: 0x06004AC9 RID: 19145 RVA: 0x001B4DD0 File Offset: 0x001B2FD0
	private bool IsAlreadyInTargets(global::BasePlayer ply)
	{
		return this._targetSet.Contains(ply);
	}

	// Token: 0x06004ACA RID: 19146 RVA: 0x001B4DE0 File Offset: 0x001B2FE0
	private Vector3? FindTargetWithZones(bool withOffset = true)
	{
		int num = -1;
		float num2 = 0f;
		for (int i = 0; i < this._targetList.Count; i++)
		{
			if (global::PatrolHelicopterAI.use_danger_zones)
			{
				Vector3 position = this._targetList[i].ply.transform.position;
				global::PatrolHelicopterAI.DangerZone dangerZone;
				if (!this.IsInNoGoZone(position) && this.IsInDangerZone(position, out dangerZone) && dangerZone != null && dangerZone.Score > num2)
				{
					num2 = dangerZone.Score;
					num = i;
				}
			}
		}
		if (num == -1)
		{
			return null;
		}
		Vector3 b = Vector3.zero;
		if (withOffset)
		{
			b = this.GetTargetOffset();
		}
		return new Vector3?(this._targetList[num].ply.transform.position + b);
	}

	// Token: 0x06004ACB RID: 19147 RVA: 0x001B4EA4 File Offset: 0x001B30A4
	private Vector3 FindDefaultTarget(bool withOffset = true)
	{
		Vector3 b = Vector3.zero;
		if (withOffset)
		{
			b = this.GetTargetOffset();
		}
		return this._targetList[0].ply.transform.position + b;
	}

	// Token: 0x06004ACC RID: 19148 RVA: 0x001B4EE4 File Offset: 0x001B30E4
	private Vector3 GetTargetOffset()
	{
		return new Vector3(0f, 20f, 0f);
	}

	// Token: 0x06004ACD RID: 19149 RVA: 0x001B4EFC File Offset: 0x001B30FC
	public bool PlayerVisible(global::BasePlayer ply)
	{
		object obj = Interface.CallHook("CanHelicopterTarget", this, ply);
		if (obj is bool)
		{
			return (bool)obj;
		}
		bool result;
		using (TimeWarning.New("PatrolHelicoperAI.PlayerVisible", 0))
		{
			Vector3 position = ply.eyes.position;
			if (ply.eyes.position.y < global::WaterSystem.OceanLevel && Mathf.Abs(global::WaterSystem.OceanLevel - ply.eyes.position.y) > this.oceanDepthTargetCutoff)
			{
				result = false;
			}
			else if (TOD_Sky.Instance.IsNight && Vector3.Distance(position, this.interestZoneOrigin) > 40f)
			{
				result = false;
			}
			else
			{
				Vector3 vector = base.transform.position - Vector3.up * 6f;
				float num = Vector3.Distance(position, vector);
				Vector3 normalized = (position - vector).normalized;
				RaycastHit raycastHit;
				if (global::GamePhysics.Trace(new Ray(vector + normalized * 5f, normalized), 0f, out raycastHit, num * 1.1f, 1218652417, QueryTriggerInteraction.UseGlobal, null) && raycastHit.collider.gameObject.ToBaseEntity(false) == ply)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
		}
		return result;
	}

	// Token: 0x06004ACE RID: 19150 RVA: 0x001B5068 File Offset: 0x001B3268
	public void WasAttacked(global::HitInfo info)
	{
		global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
		if (basePlayer is global::ScientistNPC)
		{
			return;
		}
		if (basePlayer.IsValid())
		{
			this.TryAddTarget(basePlayer);
		}
	}

	// Token: 0x06004ACF RID: 19151 RVA: 0x001B509C File Offset: 0x001B329C
	public void UpdateDangerZones(Vector3 position, float damage, global::BasePlayer ply, global::PatrolHelicopter.weakspot weak = null)
	{
		if (!global::PatrolHelicopterAI.use_danger_zones)
		{
			return;
		}
		if (this.IsInNoGoZone(position))
		{
			if (this.shouldDebug)
			{
				Debug.Log("Inside no go zone - ignoring damage");
			}
			return;
		}
		float num = damage;
		if (weak != null)
		{
			if (this.shouldDebug)
			{
				Debug.Log("Hit weakspot: " + num.ToString());
			}
			num = weak.body.MaxHealth() * weak.healthFractionOnDestroyed * (damage / weak.maxHealth);
			if (this.shouldDebug)
			{
				Debug.Log("Potential Damage: " + num.ToString());
			}
		}
		if (this.dangerZones.Count == 0)
		{
			this.MakeZone(position, num, ply.GetParentEntity());
			return;
		}
		bool flag = false;
		for (int i = this.dangerZones.Count - 1; i >= 0; i--)
		{
			global::PatrolHelicopterAI.DangerZone dangerZone = this.dangerZones[i];
			if (dangerZone.IsStale())
			{
				if (this.shouldDebug)
				{
					Debug.Log("zone is stale");
				}
				this.dangerZones.RemoveAt(i);
			}
			else if (dangerZone.IsPointInside(position))
			{
				if (this.shouldDebug)
				{
					Debug.Log("zone has " + dangerZone.Score.ToString() + " score");
				}
				if (this.leastActiveZone == null || dangerZone.LastActiveTime < this.leastActiveZone.LastActiveTime)
				{
					this.leastActiveZone = dangerZone;
				}
				dangerZone.Score += num;
				flag = true;
				this.UpdateNoGoZones(dangerZone);
				break;
			}
		}
		if (flag && this.shouldDebug)
		{
			Debug.Log("We found a zone");
		}
		if (flag)
		{
			return;
		}
		if (this.shouldDebug)
		{
			Debug.Log("making a new zone ");
		}
		if (this.dangerZones.Count + 1 > 20)
		{
			if (this.leastActiveZone != null && this.dangerZones.Contains(this.leastActiveZone))
			{
				this.dangerZones.Remove(this.leastActiveZone);
			}
			else
			{
				this.dangerZones.RemoveAt(0);
			}
		}
		this.MakeZone(position, num, ply.GetParentEntity());
	}

	// Token: 0x06004AD0 RID: 19152 RVA: 0x001B5298 File Offset: 0x001B3498
	public void MakeZone(Vector3 position, float damage, global::BaseEntity parent = null)
	{
		global::PatrolHelicopterAI.DangerZone dangerZone = new global::PatrolHelicopterAI.DangerZone(position, 20f, parent);
		dangerZone.Score += damage;
		this.dangerZones.Add(dangerZone);
	}

	// Token: 0x06004AD1 RID: 19153 RVA: 0x001B52CC File Offset: 0x001B34CC
	private void UpdateNoGoZones(global::PatrolHelicopterAI.DangerZone zone)
	{
		if (!zone.IsInMonument && zone.Score >= this.helicopterBase.startHealth * global::PatrolHelicopterAI.flee_damage_percentage)
		{
			this.dangerZones.Remove(zone);
			zone.Radius = 250f;
			this.noGoZones.Add(zone);
			this.NoGoZoneAdded(zone);
		}
	}

	// Token: 0x06004AD2 RID: 19154 RVA: 0x001B5328 File Offset: 0x001B3528
	public void ClearStaleZones()
	{
		for (int i = this.dangerZones.Count - 1; i >= 0; i--)
		{
			if (this.dangerZones[i].IsStale())
			{
				this.dangerZones.RemoveAt(i);
			}
		}
	}

	// Token: 0x06004AD3 RID: 19155 RVA: 0x001B536C File Offset: 0x001B356C
	private void RemoveLeastSignificantZone()
	{
		this.dangerZones.Sort((global::PatrolHelicopterAI.DangerZone a, global::PatrolHelicopterAI.DangerZone b) => a.Score.CompareTo(b.Score));
		this.dangerZones.RemoveAt(0);
	}

	// Token: 0x06004AD4 RID: 19156 RVA: 0x001B53A4 File Offset: 0x001B35A4
	public bool IsInNoGoZone(Vector3 position)
	{
		bool result;
		using (TimeWarning.New("PatrolHelicoperAI.IsInNoGoZone", 0))
		{
			bool flag = false;
			using (List<global::PatrolHelicopterAI.DangerZone>.Enumerator enumerator = this.noGoZones.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsPointInside(position))
					{
						flag = true;
					}
				}
			}
			result = flag;
		}
		return result;
	}

	// Token: 0x06004AD5 RID: 19157 RVA: 0x001B5424 File Offset: 0x001B3624
	public bool IsInDangerZone(Vector3 position, out global::PatrolHelicopterAI.DangerZone dangerZone)
	{
		bool result = false;
		dangerZone = null;
		foreach (global::PatrolHelicopterAI.DangerZone dangerZone2 in this.dangerZones)
		{
			if (dangerZone2.IsPointInside(position))
			{
				dangerZone = dangerZone2;
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06004AD6 RID: 19158 RVA: 0x001B5484 File Offset: 0x001B3684
	public void State_Death_Think(float timePassed)
	{
		if (!this.reachedSpinoutLocation)
		{
			if (this.AtDestination())
			{
				this.reachedSpinoutLocation = true;
				this.StartSpinout();
			}
			return;
		}
		float num = UnityEngine.Time.realtimeSinceStartup * 0.25f;
		float x = Mathf.Sin(6.2831855f * num) * 10f;
		float z = Mathf.Cos(6.2831855f * num) * 10f;
		Vector3 b = new Vector3(x, 0f, z);
		this.SetAimTarget(base.transform.position + b, true);
		if (base.transform.position.y - global::WaterSystem.OceanLevel <= 0f)
		{
			this.didImpact = true;
		}
		if (this.didImpact || UnityEngine.Time.realtimeSinceStartup > this.deathTimeout)
		{
			this.KillOfNaturalCauses();
		}
	}

	// Token: 0x06004AD7 RID: 19159 RVA: 0x001B5548 File Offset: 0x001B3748
	public void State_Death_Enter()
	{
		this._currentState = global::PatrolHelicopterAI.aiState.DEATH;
		if (this.collisions == null)
		{
			this.collisions = new Collider[10];
		}
		global::MonumentInfo monumentInfo = null;
		if (global::PatrolHelicopterAI.monument_crash)
		{
			monumentInfo = this.GetCloseMonument(1200f);
		}
		if (monumentInfo == null || global::PatrolHelicopterAI.IsInsideMonument(base.transform.position))
		{
			this.reachedSpinoutLocation = true;
			this.StartSpinout();
			return;
		}
		this.forceTerrainPushback = true;
		Vector3 position = monumentInfo.transform.position;
		position.y = global::TerrainMeta.HeightMap.GetHeight(position) + 200f;
		RaycastHit raycastHit;
		if (global::TransformUtil.GetGroundInfo(position, out raycastHit, 300f, 1235288065, null))
		{
			position.y = raycastHit.point.y;
		}
		position.y += this.GetPlaneHeight();
		this.SetTargetDestination(position, 25f, 30f);
	}

	// Token: 0x06004AD8 RID: 19160 RVA: 0x001B562C File Offset: 0x001B382C
	public void State_Death_Leave()
	{
	}

	// Token: 0x06004AD9 RID: 19161 RVA: 0x001B5630 File Offset: 0x001B3830
	private global::MonumentInfo GetCloseMonument(float maxDistance)
	{
		return global::PatrolHelicopterAI.GetCloseMonument(maxDistance, base.transform.position);
	}

	// Token: 0x06004ADA RID: 19162 RVA: 0x001B5644 File Offset: 0x001B3844
	private static global::MonumentInfo GetCloseMonument(float maxDistance, Vector3 position)
	{
		global::MonumentInfo result = null;
		if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Monuments != null && global::TerrainMeta.Path.Monuments.Count > 0)
		{
			float num = float.MaxValue;
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				if (!monumentInfo.IsSafeZone)
				{
					global::MonumentType type = monumentInfo.Type;
					if (type != global::MonumentType.Mountain && type != global::MonumentType.Lighthouse && type != global::MonumentType.Lake && type != global::MonumentType.WaterWell && type != global::MonumentType.Cave && type != global::MonumentType.Building && monumentInfo.Tier != (global::MonumentTier)0 && monumentInfo.transform.position.y >= global::WaterSystem.OceanLevel && monumentInfo.AllowPatrolHeliCrash)
					{
						float num2 = Vector3Ex.Distance2D(position, monumentInfo.transform.position);
						float num3 = monumentInfo.GetWidest2DBound() * 0.5f;
						float num4 = Mathf.Max(0f, num2 - num3);
						if (num4 < num && num4 <= maxDistance)
						{
							num = num4;
							result = monumentInfo;
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06004ADB RID: 19163 RVA: 0x001B5774 File Offset: 0x001B3974
	private static bool IsInsideMonument(Vector3 position)
	{
		if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Monuments != null && global::TerrainMeta.Path.Monuments.Count > 0)
		{
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				if (!monumentInfo.IsSafeZone)
				{
					global::MonumentType type = monumentInfo.Type;
					if (type != global::MonumentType.Mountain && type != global::MonumentType.Lighthouse && type != global::MonumentType.Lake && type != global::MonumentType.WaterWell && type != global::MonumentType.Cave && type != global::MonumentType.Building && monumentInfo.Tier != (global::MonumentTier)0 && monumentInfo.transform.position.y >= global::WaterSystem.OceanLevel && monumentInfo.AllowPatrolHeliCrash)
					{
						float num = Vector3Ex.Distance2D(position, monumentInfo.transform.position);
						float num2 = monumentInfo.GetWidest2DBound();
						num2 += num2 * 0.1f;
						if (num <= num2)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06004ADC RID: 19164 RVA: 0x001B587C File Offset: 0x001B3A7C
	private void PhysicsDeathCheck()
	{
		if (!this.reachedSpinoutLocation)
		{
			return;
		}
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction",
			"Water"
		});
		this.didImpact = false;
		UnityEngine.Physics.OverlapSphereNonAlloc(base.transform.position, 5f, this.collisions, mask);
		foreach (Collider collider in this.collisions)
		{
			if (!(collider == null) && !(collider.gameObject == base.gameObject))
			{
				this.didImpact = true;
				return;
			}
		}
	}

	// Token: 0x06004ADD RID: 19165 RVA: 0x001B5920 File Offset: 0x001B3B20
	private void KillOfNaturalCauses()
	{
		this.helicopterBase.Hurt(this.helicopterBase.health * 2f, Rust.DamageType.Generic, null, false);
	}

	// Token: 0x06004ADE RID: 19166 RVA: 0x001B5944 File Offset: 0x001B3B44
	private void StartSpinout()
	{
		this.forceTerrainPushback = false;
		this.maxRotationSpeed *= 8f;
		Vector3 randomOffset = this.GetRandomOffset(base.transform.position, 20f, 60f, 0f, 0f);
		int intVal = 1237003025;
		Vector3 targetDest;
		Vector3 vector;
		global::TransformUtil.GetGroundInfo(randomOffset - Vector3.up * 2f, out targetDest, out vector, 500f, intVal, null);
		this.SetTargetDestination(targetDest, 5f, 30f);
		this.targetThrottleSpeed = 0.5f;
		this.deathTimeout = UnityEngine.Time.realtimeSinceStartup + 10f;
	}

	// Token: 0x06004ADF RID: 19167 RVA: 0x001B59EC File Offset: 0x001B3BEC
	public void State_Flee_Think(float timePassed)
	{
		this.UpdateMove(timePassed);
	}

	// Token: 0x06004AE0 RID: 19168 RVA: 0x001B59F8 File Offset: 0x001B3BF8
	public void State_Flee_Enter()
	{
		this._currentState = global::PatrolHelicopterAI.aiState.FLEE;
		if (this.helicopterBase != null)
		{
			this.helicopterBase.DoFlare();
		}
		this.restrictedPatrolSize = true;
		this.timeSinceRestrictedPatrolSize = 0f;
		global::MonumentInfo closeMonument = this.GetCloseMonument(float.PositiveInfinity);
		Vector3 normalized;
		if (closeMonument != null)
		{
			normalized = (closeMonument.transform.position - base.transform.position).normalized;
			normalized.y = 0f;
		}
		else
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			normalized = new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y).normalized;
		}
		Vector3 vector = base.transform.position + normalized * 130f;
		vector.y = this.GetPlaneHeight();
		this.TryMove(vector);
		if (this.helicopterBase != null)
		{
			this.helicopterBase.CreateFleeMarker(vector);
		}
	}

	// Token: 0x06004AE1 RID: 19169 RVA: 0x001B5AF8 File Offset: 0x001B3CF8
	public void State_Flee_Leave()
	{
		if (this.helicopterBase != null)
		{
			this.helicopterBase.DestroyFleeMarker();
		}
	}

	// Token: 0x06004AE2 RID: 19170 RVA: 0x001B5B14 File Offset: 0x001B3D14
	public void State_Idle_Think(float timePassed)
	{
		this.ExitCurrentState();
		this.State_Patrol_Enter();
	}

	// Token: 0x06004AE3 RID: 19171 RVA: 0x001B5B24 File Offset: 0x001B3D24
	public void State_Idle_Enter()
	{
		this._currentState = global::PatrolHelicopterAI.aiState.IDLE;
	}

	// Token: 0x06004AE4 RID: 19172 RVA: 0x001B5B30 File Offset: 0x001B3D30
	public void State_Idle_Leave()
	{
	}

	// Token: 0x06004AE5 RID: 19173 RVA: 0x001B5B34 File Offset: 0x001B3D34
	public void State_Move_Think(float timePassed)
	{
		this.UpdateMove(timePassed);
	}

	// Token: 0x06004AE6 RID: 19174 RVA: 0x001B5B40 File Offset: 0x001B3D40
	public void State_Move_Enter(Vector3 newPos)
	{
		this._currentState = global::PatrolHelicopterAI.aiState.MOVE;
		this.TryMove(newPos);
	}

	// Token: 0x06004AE7 RID: 19175 RVA: 0x001B5B50 File Offset: 0x001B3D50
	public void State_Move_Leave()
	{
	}

	// Token: 0x06004AE8 RID: 19176 RVA: 0x001B5B54 File Offset: 0x001B3D54
	private void TryMove(Vector3 newPos)
	{
		this.destination_min_dist = 10f;
		this.SetTargetDestination(newPos, 5f, 30f);
		float distToTarget = Vector3.Distance(base.transform.position, this.destination);
		this.targetThrottleSpeed = this.GetThrottleForDistance(distToTarget);
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x001B5BA4 File Offset: 0x001B3DA4
	private void UpdateMove(float timePassed)
	{
		float distToTarget = Vector3.Distance(base.transform.position, this.destination);
		this.targetThrottleSpeed = this.GetThrottleForDistance(distToTarget);
		if (this.AtDestination())
		{
			this.ExitCurrentState();
			this.State_Idle_Enter();
		}
	}

	// Token: 0x06004AEA RID: 19178 RVA: 0x001B5BEC File Offset: 0x001B3DEC
	public void State_Orbit_Think(float timePassed)
	{
		this.OrbitUpdate(timePassed, 1f, true);
	}

	// Token: 0x06004AEB RID: 19179 RVA: 0x001B5BFC File Offset: 0x001B3DFC
	public Vector3 GetOrbitPosition(float rate)
	{
		float x = Mathf.Sin(rate) * this.currentOrbitDistance;
		float z = Mathf.Cos(rate) * this.currentOrbitDistance;
		Vector3 b = new Vector3(x, 0f, z);
		Vector3 result = this.interestZoneOrigin + b;
		float y = Mathf.Max(this.interestZoneOrigin.y, this.GetPlaneHeight());
		result.y = y;
		return result;
	}

	// Token: 0x06004AEC RID: 19180 RVA: 0x001B5C64 File Offset: 0x001B3E64
	public void State_Orbit_Enter(float orbitDistance)
	{
		this._currentState = global::PatrolHelicopterAI.aiState.ORBIT;
		this.OrbitInit(orbitDistance, 0f);
	}

	// Token: 0x06004AED RID: 19181 RVA: 0x001B5C7C File Offset: 0x001B3E7C
	public void State_Orbit_Leave()
	{
		this.breakingOrbit = false;
		this.hasEnteredOrbit = false;
		this.currentOrbitTime = 0f;
		this.ClearAimTarget();
	}

	// Token: 0x06004AEE RID: 19182 RVA: 0x001B5CA0 File Offset: 0x001B3EA0
	private void OrbitInit(float orbitDistance, float minDistForFacingRotation = 0f)
	{
		this.orbitPointsReached = 0;
		this.breakingOrbit = false;
		this.hasEnteredOrbit = false;
		this.orbitStartTime = UnityEngine.Time.realtimeSinceStartup;
		Vector3 vector = base.transform.position - this.interestZoneOrigin;
		this.currentOrbitTime = Mathf.Atan2(vector.x, vector.z);
		this.currentOrbitDistance = orbitDistance;
		this.ClearAimTarget();
		float num = Vector3Ex.Distance2D(base.transform.position, this.interestZoneOrigin);
		if (num > orbitDistance && num < 120f)
		{
			this.currentOrbitDistance = num;
		}
		this.SetTargetDestination(this.GetOrbitPosition(this.currentOrbitTime), 20f, minDistForFacingRotation);
		if (this.shouldDebug)
		{
			this.DebugOrbit();
		}
	}

	// Token: 0x06004AEF RID: 19183 RVA: 0x001B5D58 File Offset: 0x001B3F58
	private void OrbitUpdate(float timePassed, float minDistForFacingRotation = 1f, bool canBreak = true)
	{
		if (this.breakingOrbit)
		{
			if (this.AtDestination())
			{
				this.ExitCurrentState();
				this.State_Idle_Enter();
			}
		}
		else
		{
			if (Vector3Ex.Distance2D(base.transform.position, this.destination) > 15f)
			{
				return;
			}
			this.orbitPointsReached++;
			if (!this.hasEnteredOrbit)
			{
				this.hasEnteredOrbit = true;
				this.orbitStartTime = UnityEngine.Time.realtimeSinceStartup;
			}
			if (this._targetList.Count == 0 && !this.isRetiring && canBreak && this.orbitPointsReached > 15)
			{
				this.StartBreakOrbit();
				return;
			}
			float num = 6.2831855f * this.currentOrbitDistance;
			float num2 = 0.5f * this.maxSpeed;
			float num3 = num / num2;
			this.currentOrbitTime += timePassed / num3;
			float rate = this.currentOrbitTime * 30f;
			Vector3 orbitPosition = this.GetOrbitPosition(rate);
			this.ClearAimTarget();
			this.SetTargetDestination(orbitPosition, 2f, minDistForFacingRotation);
			this.targetThrottleSpeed = 0.5f;
		}
		if (UnityEngine.Time.realtimeSinceStartup - this.orbitStartTime > this.maxOrbitDuration && !this.breakingOrbit && canBreak)
		{
			this.StartBreakOrbit();
		}
	}

	// Token: 0x06004AF0 RID: 19184 RVA: 0x001B5E88 File Offset: 0x001B4088
	private void StartBreakOrbit()
	{
		this.breakingOrbit = true;
		Vector3 appropriatePosition = this.GetAppropriatePosition(base.transform.position + base.transform.forward * 75f, 50f, 60f);
		this.SetTargetDestination(appropriatePosition, 15f, 0f);
	}

	// Token: 0x06004AF1 RID: 19185 RVA: 0x001B5EE4 File Offset: 0x001B40E4
	private void DebugOrbit()
	{
	}

	// Token: 0x06004AF2 RID: 19186 RVA: 0x001B5EE8 File Offset: 0x001B40E8
	public void State_OrbitStrafe_Enter()
	{
		this._currentState = global::PatrolHelicopterAI.aiState.ORBITSTRAFE;
		if (this.strafe_target == null)
		{
			this.ExitCurrentState();
			this.State_Patrol_Enter();
			return;
		}
		if (this.strafe_target.GetParentEntity() != null)
		{
			this.ExitCurrentState();
			this.State_Patrol_Enter();
			return;
		}
		this.interestZoneOrigin = this.strafe_target_position;
		this.puttingDistance = true;
		this.didGetToDesination = false;
		Vector3 targetDest = this.interestZoneOrigin + base.transform.forward * 95f;
		targetDest.y = base.transform.position.y;
		this.SetTargetDestination(targetDest, 5f, 30f);
		if (this.strafe_target.IsNearEnemyBase() || UnityEngine.Random.Range(0f, 1f) > 0.75f)
		{
			this.useNapalm = true;
			this.lastNapalmTime = UnityEngine.Time.realtimeSinceStartup;
		}
		this.numRocketsLeft = 12 + UnityEngine.Random.Range(-3, 16);
		this.lastRocketTime = 0f;
	}

	// Token: 0x06004AF3 RID: 19187 RVA: 0x001B5FEC File Offset: 0x001B41EC
	public void State_OrbitStrafe_Think(float timePassed)
	{
		if (this.puttingDistance)
		{
			if (this.AtDestination())
			{
				this.didGetToDesination = true;
			}
			if (this.didGetToDesination)
			{
				this.SetIdealRotation(Quaternion.LookRotation(this.interestZoneOrigin - base.transform.position), 0.8f);
				if (this.AtRotation())
				{
					this.puttingDistance = false;
					float num = Vector3Ex.Distance2D(base.transform.position, this.interestZoneOrigin);
					num = Mathf.Max(70f, num);
					this.OrbitInit(num, 1000f);
				}
			}
			return;
		}
		this.OrbitUpdate(timePassed, 1000f, false);
		if (this.hasEnteredOrbit && !this.breakingOrbit)
		{
			this.SetIdealRotation(Quaternion.LookRotation(this.interestZoneOrigin - base.transform.position), 3.5f);
			if (this.ClipRocketsLeft() > 0 && UnityEngine.Time.realtimeSinceStartup - this.lastRocketTime > this.timeBetweenRocketsOrbit && this.CanSeeForStrafe(this.interestZoneOrigin))
			{
				this.FireRocket(this.interestZoneOrigin);
			}
		}
		if (this.ClipRocketsLeft() <= 0)
		{
			this.ExitCurrentState();
			this.State_Move_Enter(this.GetAppropriatePosition(this.strafe_target_position + base.transform.forward * 120f, 50f, 60f));
		}
	}

	// Token: 0x06004AF4 RID: 19188 RVA: 0x001B613C File Offset: 0x001B433C
	public void State_OrbitStrafe_Leave()
	{
		this.breakingOrbit = false;
		this.hasEnteredOrbit = false;
		this.currentOrbitTime = 0f;
		this.ClearAimTarget();
		this.lastStrafeTime = UnityEngine.Time.realtimeSinceStartup;
		this.strafe_target = null;
	}

	// Token: 0x06004AF5 RID: 19189 RVA: 0x001B6170 File Offset: 0x001B4370
	public Vector3 GetRandomPatrolDestination()
	{
		Vector3 vector = this.FindValidDestination(5);
		if (this.restrictedPatrolSize)
		{
			Vector3 normalized = (vector - base.transform.position).normalized;
			normalized.y = 0f;
			Vector3 result = base.transform.position + normalized * UnityEngine.Random.Range(65f, 130f);
			result.y = this.GetPlaneHeight();
			return result;
		}
		return vector;
	}

	// Token: 0x06004AF6 RID: 19190 RVA: 0x001B61EC File Offset: 0x001B43EC
	private Vector3 FindValidDestination(int maxAttempts = 5)
	{
		if (global::PatrolHelicopterAI.use_danger_zones)
		{
			for (int i = 0; i < maxAttempts; i++)
			{
				Vector3 vector = this.GenerateRandomDestination(false);
				if (!this.IsInNoGoZone(vector))
				{
					return vector;
				}
			}
			Vector3 vector2 = this.GenerateRandomDestination(true);
			if (this.IsInNoGoZone(vector2))
			{
				List<global::PatrolHelicopterAI.DangerZone> list = this.noGoZones;
				if (list != null)
				{
					list.Clear();
				}
			}
			return vector2;
		}
		return this.GenerateRandomDestination(false);
	}

	// Token: 0x06004AF7 RID: 19191 RVA: 0x001B624C File Offset: 0x001B444C
	public Vector3 GenerateRandomDestination(bool forceMonument = false)
	{
		Vector3 vector = Vector3.zero;
		bool flag = UnityEngine.Random.Range(0f, 1f) >= 0.6f;
		if (forceMonument)
		{
			flag = true;
		}
		if (flag)
		{
			if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Monuments != null && global::TerrainMeta.Path.Monuments.Count > 0)
			{
				global::MonumentInfo monumentInfo = null;
				if (this._visitedMonuments.Count > 0)
				{
					foreach (global::MonumentInfo monumentInfo2 in global::TerrainMeta.Path.Monuments)
					{
						if (!monumentInfo2.IsSafeZone)
						{
							bool flag2 = false;
							foreach (global::MonumentInfo y in this._visitedMonuments)
							{
								if (monumentInfo2 == y)
								{
									flag2 = true;
								}
							}
							if (!flag2)
							{
								monumentInfo = monumentInfo2;
								break;
							}
						}
					}
				}
				if (monumentInfo == null)
				{
					this._visitedMonuments.Clear();
					for (int i = 0; i < 5; i++)
					{
						monumentInfo = global::TerrainMeta.Path.Monuments[UnityEngine.Random.Range(0, global::TerrainMeta.Path.Monuments.Count)];
						if (!monumentInfo.IsSafeZone)
						{
							break;
						}
					}
				}
				if (monumentInfo)
				{
					vector = monumentInfo.transform.position;
					this._visitedMonuments.Add(monumentInfo);
					vector.y = global::TerrainMeta.HeightMap.GetHeight(vector) + 200f;
					RaycastHit raycastHit;
					if (global::TransformUtil.GetGroundInfo(vector, out raycastHit, 300f, 1235288065, null))
					{
						vector.y = raycastHit.point.y;
					}
					vector.y += 45f;
				}
			}
			else
			{
				vector = this.GetRandomMapPosition();
			}
		}
		else
		{
			vector = this.GetRandomMapPosition();
		}
		return vector;
	}

	// Token: 0x06004AF8 RID: 19192 RVA: 0x001B6448 File Offset: 0x001B4648
	public void State_Patrol_Think(float timePassed)
	{
		float num = Vector3Ex.Distance2D(base.transform.position, this.destination);
		if (num <= 25f)
		{
			this.targetThrottleSpeed = this.GetThrottleForDistance(num);
		}
		else
		{
			this.targetThrottleSpeed = 0.5f;
		}
		if (this.AtDestination() && this.arrivalTime == 0f)
		{
			this.arrivalTime = UnityEngine.Time.realtimeSinceStartup;
			this.ExitCurrentState();
			this.maxOrbitDuration = 20f;
			this.State_Orbit_Enter(75f);
		}
		if (this._targetList.Count > 0)
		{
			if (!global::PatrolHelicopterAI.use_danger_zones)
			{
				this.interestZoneOrigin = this.FindDefaultTarget(true);
				this.OrbitInterestZone();
				return;
			}
			Vector3? vector = this.FindTargetWithZones(true);
			if (vector != null)
			{
				this.interestZoneOrigin = vector.Value;
				this.OrbitInterestZone();
				return;
			}
		}
		else
		{
			this.interestZoneOrigin = base.transform.position;
		}
	}

	// Token: 0x06004AF9 RID: 19193 RVA: 0x001B652C File Offset: 0x001B472C
	private void OrbitInterestZone()
	{
		this.ExitCurrentState();
		this.maxOrbitDuration = 10f;
		this.State_Orbit_Enter(80f);
	}

	// Token: 0x06004AFA RID: 19194 RVA: 0x001B654C File Offset: 0x001B474C
	public void State_Patrol_Enter()
	{
		this._currentState = global::PatrolHelicopterAI.aiState.PATROL;
		Vector3 randomPatrolDestination = this.GetRandomPatrolDestination();
		this.SetTargetDestination(randomPatrolDestination, 10f, 30f);
		this.interestZoneOrigin = randomPatrolDestination;
		this.arrivalTime = 0f;
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x001B658C File Offset: 0x001B478C
	public void State_Patrol_Leave()
	{
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x001B6590 File Offset: 0x001B4790
	public float GetPlaneHeight()
	{
		return 50f;
	}

	// Token: 0x06004AFD RID: 19197 RVA: 0x001B6598 File Offset: 0x001B4798
	private Vector3 GetRandomMapPosition()
	{
		float x = global::TerrainMeta.Size.x;
		float planeHeight = this.GetPlaneHeight();
		Vector3 vector = Vector3Ex.Range(-0.7f, 0.7f);
		vector.y = 0f;
		vector.Normalize();
		vector *= x * UnityEngine.Random.Range(0f, 0.75f);
		vector.y = planeHeight;
		return vector;
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x001B65FC File Offset: 0x001B47FC
	public int ClipRocketsLeft()
	{
		return this.numRocketsLeft;
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x001B6604 File Offset: 0x001B4804
	public bool CanStrafe()
	{
		object obj = Interface.CallHook("CanHelicopterStrafe", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return UnityEngine.Time.realtimeSinceStartup - this.lastStrafeTime >= UnityEngine.Random.Range(15f, 25f) && this.CanInterruptState();
	}

	// Token: 0x06004B00 RID: 19200 RVA: 0x001B6654 File Offset: 0x001B4854
	public bool CanUseNapalm()
	{
		object obj = Interface.CallHook("CanHelicopterUseNapalm", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return UnityEngine.Time.realtimeSinceStartup - this.lastNapalmTime >= UnityEngine.Random.Range(25f, 35f);
	}

	// Token: 0x06004B01 RID: 19201 RVA: 0x001B66A0 File Offset: 0x001B48A0
	public void State_Strafe_Enter(global::BasePlayer strafeTarget, bool shouldUseNapalm = false)
	{
		this.StartStrafe(strafeTarget, shouldUseNapalm);
	}

	// Token: 0x06004B02 RID: 19202 RVA: 0x001B66AC File Offset: 0x001B48AC
	public void State_Strafe_Think(float timePassed)
	{
		if (this.puttingDistance)
		{
			if (this.AtDestination())
			{
				this.RefreshTargetPosition();
				this.SetIdealRotation(this.GetYawRotationTo(this.strafe_target_position), 1.2f);
				if (this.AtRotation())
				{
					this.puttingDistance = false;
					this.cached_strafe_pos = this.strafe_target_position;
					this.SetTargetDestination(this.strafe_target_position + new Vector3(0f, 40f, 0f), 10f, 30f);
					return;
				}
			}
		}
		else
		{
			this.RefreshTargetPosition();
			this.SetIdealRotation(this.GetYawRotationTo(this.strafe_target_position), -1f);
			float num = Vector3Ex.Distance2D(this.cached_strafe_pos, base.transform.position);
			if (num <= 150f && this.ClipRocketsLeft() > 0 && UnityEngine.Time.realtimeSinceStartup - this.lastRocketTime > this.timeBetweenRockets && this.CanSeeForStrafe(this.strafe_target_position))
			{
				this.FireRocket(this.strafe_target_position);
			}
			if (num <= this.get_out_of_strafe_distance || this.ClipRocketsLeft() <= 0)
			{
				if (UnityEngine.Random.value > 0.6f && this.strafe_target != null)
				{
					this.ExitCurrentState();
					this.State_OrbitStrafe_Enter();
					return;
				}
				this.ExitCurrentState();
				this.State_Move_Enter(this.GetAppropriatePosition(this.strafe_target_position + base.transform.forward * 120f, 50f, 60f));
			}
		}
	}

	// Token: 0x06004B03 RID: 19203 RVA: 0x001B6820 File Offset: 0x001B4A20
	private Vector3 GetPredictedPosition()
	{
		Vector3 b = this.strafe_target_position;
		float num = this.timeSinceRefreshed;
		this.RefreshTargetPosition();
		Vector3 a = this.strafe_target_position;
		return a + (a - b) * (num / UnityEngine.Time.deltaTime);
	}

	// Token: 0x06004B04 RID: 19204 RVA: 0x001B6864 File Offset: 0x001B4A64
	private bool CanSeeForStrafe(Vector3 targetPos)
	{
		float num = Vector3.Distance(targetPos, base.transform.position) - 10f;
		if (num < 0f)
		{
			num = 0f;
		}
		return !UnityEngine.Physics.Raycast(base.transform.position, (targetPos - base.transform.position).normalized, num, LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World"
		}));
	}

	// Token: 0x06004B05 RID: 19205 RVA: 0x001B68E0 File Offset: 0x001B4AE0
	public bool ValidRocketTarget(global::BasePlayer ply)
	{
		object obj = Interface.CallHook("CanHelicopterStrafeTarget", this, ply);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return !(ply == null) && !ply.IsNearEnemyBase();
	}

	// Token: 0x06004B06 RID: 19206 RVA: 0x001B6920 File Offset: 0x001B4B20
	public void State_Strafe_Leave()
	{
		this.lastStrafeTime = UnityEngine.Time.realtimeSinceStartup;
		if (this.useNapalm)
		{
			this.lastNapalmTime = UnityEngine.Time.realtimeSinceStartup;
		}
		this.useNapalm = false;
		this.movementLockingAiming = false;
	}

	// Token: 0x06004B07 RID: 19207 RVA: 0x001B6950 File Offset: 0x001B4B50
	private void StartStrafe(global::BasePlayer strafeTarget, bool shouldUseNapalm = false)
	{
		if (Interface.CallHook("OnHelicopterStrafeEnter", this, strafeTarget.transform.position, strafeTarget) != null)
		{
			return;
		}
		this.strafe_target = strafeTarget;
		this.get_out_of_strafe_distance = UnityEngine.Random.Range(13f, 17f);
		if (this.CanUseNapalm() && shouldUseNapalm)
		{
			this.passNapalm = shouldUseNapalm;
			this.useNapalm = true;
			this.lastNapalmTime = UnityEngine.Time.realtimeSinceStartup;
		}
		this.lastStrafeTime = UnityEngine.Time.realtimeSinceStartup;
		this._currentState = global::PatrolHelicopterAI.aiState.STRAFE;
		this.RefreshTargetPosition();
		this.numRocketsLeft = 12 + UnityEngine.Random.Range(-1, 1);
		this.lastRocketTime = 0f;
		this.movementLockingAiming = true;
		Vector3 randomOffset = this.GetRandomOffset(this.strafe_target_position, 175f, 192.5f, 50f, 60f);
		this.SetTargetDestination(randomOffset, 10f, 30f);
		this.SetIdealRotation(this.GetYawRotationTo(randomOffset), -1f);
		this.puttingDistance = true;
	}

	// Token: 0x06004B08 RID: 19208 RVA: 0x001B6A44 File Offset: 0x001B4C44
	public void FireRocket(Vector3 targetPos)
	{
		this.numRocketsLeft--;
		this.lastRocketTime = UnityEngine.Time.realtimeSinceStartup;
		float num = UnityEngine.Random.Range(3.9f, 4.1f);
		bool flag = this.leftTubeFiredLast;
		this.leftTubeFiredLast = !this.leftTubeFiredLast;
		Transform transform = flag ? this.helicopterBase.rocket_tube_left.transform : this.helicopterBase.rocket_tube_right.transform;
		Vector3 vector = transform.position + transform.forward * 1f;
		Vector3 vector2 = (targetPos - vector).normalized;
		if (num > 0f)
		{
			vector2 = global::AimConeUtil.GetModifiedAimConeDirection(num, vector2, true);
		}
		global::Effect.server.Run(this.helicopterBase.rocket_fire_effect.resourcePath, this.helicopterBase, global::StringPool.Get(flag ? "rocket_tube_left" : "rocket_tube_right"), Vector3.zero, Vector3.forward, null, true, null, 0, global::Effect.Type.Generic);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.useNapalm ? this.rocketProjectile_Napalm.resourcePath : this.rocketProjectile.resourcePath, vector, default(Quaternion), true);
		if (baseEntity == null)
		{
			return;
		}
		global::ServerProjectile component = baseEntity.GetComponent<global::ServerProjectile>();
		if (component)
		{
			component.InitializeVelocity(vector2 * component.speed);
		}
		baseEntity.Spawn();
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x001B6BA8 File Offset: 0x001B4DA8
	private void RefreshTargetPosition()
	{
		if (this.strafe_target == null)
		{
			return;
		}
		this.timeSinceRefreshed = 0f;
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction",
			"Water",
			"Vehicle Large"
		});
		Vector3 vector;
		Vector3 vector2;
		if (global::TransformUtil.GetGroundInfo(this.strafe_target.transform.position, out vector, out vector2, 100f, mask, base.transform))
		{
			this.strafe_target_position = vector;
			return;
		}
		this.strafe_target_position = this.strafe_target.transform.position;
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x001B6C54 File Offset: 0x001B4E54
	public void InitializeAI()
	{
		this._lastThinkTime = UnityEngine.Time.realtimeSinceStartup;
		this.timeSinceRestrictedPatrolSize = 0f;
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x001B6C74 File Offset: 0x001B4E74
	public void OnCurrentStateExit()
	{
		switch (this._currentState)
		{
		default:
			this.State_Idle_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.MOVE:
			this.State_Move_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.ORBIT:
			this.State_Orbit_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.STRAFE:
			this.State_Strafe_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.PATROL:
			this.State_Patrol_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.ORBITSTRAFE:
			this.State_OrbitStrafe_Leave();
			return;
		case global::PatrolHelicopterAI.aiState.FLEE:
			this.State_Flee_Leave();
			return;
		}
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x001B6CE0 File Offset: 0x001B4EE0
	public void ExitCurrentState()
	{
		if (this.isRetiring || this.isDead)
		{
			if (this.shouldDebug)
			{
				Debug.Log("Patrol Helicopter attempting to exit state whilst retiring/dying.");
			}
			return;
		}
		this.OnCurrentStateExit();
		this._currentState = global::PatrolHelicopterAI.aiState.IDLE;
	}

	// Token: 0x06004B0D RID: 19213 RVA: 0x001B6D14 File Offset: 0x001B4F14
	public float GetTime()
	{
		return UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06004B0E RID: 19214 RVA: 0x001B6D1C File Offset: 0x001B4F1C
	public void AIThink()
	{
		float time = this.GetTime();
		float timePassed = time - this._lastThinkTime;
		this._lastThinkTime = time;
		switch (this._currentState)
		{
		default:
			this.State_Idle_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.MOVE:
			this.State_Move_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.ORBIT:
			this.State_Orbit_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.STRAFE:
			this.State_Strafe_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.PATROL:
			this.State_Patrol_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.ORBITSTRAFE:
			this.State_OrbitStrafe_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.FLEE:
			this.State_Flee_Think(timePassed);
			return;
		case global::PatrolHelicopterAI.aiState.DEATH:
			this.State_Death_Think(timePassed);
			return;
		}
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x001B6DB0 File Offset: 0x001B4FB0
	public Vector3 GetRandomOffset(Vector3 origin, float minRange, float maxRange = 0f, float minHeight = 50f, float maxHeight = 60f)
	{
		Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
		onUnitSphere.y = 0f;
		onUnitSphere.Normalize();
		maxRange = Mathf.Max(minRange, maxRange);
		Vector3 origin2 = origin + onUnitSphere * UnityEngine.Random.Range(minRange, maxRange);
		return this.GetAppropriatePosition(origin2, minHeight, maxHeight);
	}

	// Token: 0x06004B10 RID: 19216 RVA: 0x001B6E00 File Offset: 0x001B5000
	public Vector3 GetAppropriatePosition(Vector3 origin, float minHeight = 50f, float maxHeight = 60f)
	{
		float num = 100f;
		Ray ray = new Ray(origin + new Vector3(0f, num, 0f), Vector3.down);
		float num2 = 5f;
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction",
			"Water"
		});
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(ray, num2, out raycastHit, num * 2f - num2, mask))
		{
			origin = raycastHit.point;
		}
		origin.y += UnityEngine.Random.Range(minHeight, maxHeight);
		return origin;
	}

	// Token: 0x06004B11 RID: 19217 RVA: 0x001B6E98 File Offset: 0x001B5098
	public float GetThrottleForDistance(float distToTarget)
	{
		float result;
		if (distToTarget >= 75f)
		{
			result = 1f;
		}
		else if (distToTarget >= 50f)
		{
			result = 0.75f;
		}
		else if (distToTarget >= 25f)
		{
			result = 0.33f;
		}
		else if (distToTarget >= 5f)
		{
			result = 0.05f;
		}
		else
		{
			result = 0.05f * (1f - distToTarget / 5f);
		}
		return result;
	}

	// Token: 0x04003751 RID: 14161
	public Vector3 interestZoneOrigin;

	// Token: 0x04003752 RID: 14162
	public Vector3 destination;

	// Token: 0x04003753 RID: 14163
	public bool hasInterestZone;

	// Token: 0x04003754 RID: 14164
	public float moveSpeed;

	// Token: 0x04003755 RID: 14165
	public float maxSpeed = 25f;

	// Token: 0x04003756 RID: 14166
	public float courseAdjustLerpTime = 2f;

	// Token: 0x04003757 RID: 14167
	public Quaternion targetRotation;

	// Token: 0x04003758 RID: 14168
	public Vector3 windVec;

	// Token: 0x04003759 RID: 14169
	public Vector3 targetWindVec;

	// Token: 0x0400375A RID: 14170
	public float windForce = 5f;

	// Token: 0x0400375B RID: 14171
	public float windFrequency = 1f;

	// Token: 0x0400375C RID: 14172
	public float targetThrottleSpeed;

	// Token: 0x0400375D RID: 14173
	public float throttleSpeed;

	// Token: 0x0400375E RID: 14174
	public float maxRotationSpeed = 90f;

	// Token: 0x0400375F RID: 14175
	public float rotationSpeed;

	// Token: 0x04003760 RID: 14176
	public float terrainPushForce = 100f;

	// Token: 0x04003761 RID: 14177
	public float obstaclePushForce = 100f;

	// Token: 0x04003762 RID: 14178
	public global::HelicopterTurret leftGun;

	// Token: 0x04003763 RID: 14179
	public global::HelicopterTurret rightGun;

	// Token: 0x04003764 RID: 14180
	public static global::PatrolHelicopterAI heliInstance;

	// Token: 0x04003765 RID: 14181
	public global::PatrolHelicopter helicopterBase;

	// Token: 0x04003766 RID: 14182
	public global::PatrolHelicopterAI.aiState _currentState;

	// Token: 0x04003767 RID: 14183
	public float oceanDepthTargetCutoff = 3f;

	// Token: 0x04003768 RID: 14184
	public global::AIHelicopterAnimation anim;

	// Token: 0x04003769 RID: 14185
	private Vector3 _aimTarget;

	// Token: 0x0400376A RID: 14186
	private bool movementLockingAiming;

	// Token: 0x0400376B RID: 14187
	private bool hasAimTarget;

	// Token: 0x0400376C RID: 14188
	private bool aimDoorSide;

	// Token: 0x0400376D RID: 14189
	private Vector3 pushVec = Vector3.zero;

	// Token: 0x0400376E RID: 14190
	private Vector3 _lastPos;

	// Token: 0x0400376F RID: 14191
	private Vector3 _lastMoveDir;

	// Token: 0x04003770 RID: 14192
	public bool isDead;

	// Token: 0x04003771 RID: 14193
	public bool isRetiring;

	// Token: 0x04003772 RID: 14194
	public float spawnTime;

	// Token: 0x04003773 RID: 14195
	public float lastDamageTime;

	// Token: 0x04003774 RID: 14196
	private bool forceTerrainPushback;

	// Token: 0x04003775 RID: 14197
	private bool restrictedPatrolSize;

	// Token: 0x04003776 RID: 14198
	private TimeSince timeSinceRestrictedPatrolSize;

	// Token: 0x04003777 RID: 14199
	[ServerVar]
	public static float flee_damage_percentage = 0.35f;

	// Token: 0x04003778 RID: 14200
	[ServerVar]
	public static bool use_danger_zones = true;

	// Token: 0x04003779 RID: 14201
	[ServerVar]
	public static bool monument_crash = true;

	// Token: 0x0400377A RID: 14202
	private bool shouldDebug;

	// Token: 0x0400377B RID: 14203
	public List<global::PatrolHelicopterAI.targetinfo> _targetList = new List<global::PatrolHelicopterAI.targetinfo>();

	// Token: 0x0400377C RID: 14204
	private HashSet<global::BasePlayer> _targetSet = new HashSet<global::BasePlayer>();

	// Token: 0x0400377D RID: 14205
	public List<global::PatrolHelicopterAI.DangerZone> dangerZones = new List<global::PatrolHelicopterAI.DangerZone>();

	// Token: 0x0400377E RID: 14206
	public List<global::PatrolHelicopterAI.DangerZone> noGoZones = new List<global::PatrolHelicopterAI.DangerZone>();

	// Token: 0x0400377F RID: 14207
	private const int max_zones = 20;

	// Token: 0x04003780 RID: 14208
	private const float no_go_zone_size = 250f;

	// Token: 0x04003781 RID: 14209
	private const float danger_zone_size = 20f;

	// Token: 0x04003782 RID: 14210
	private global::PatrolHelicopterAI.DangerZone leastActiveZone;

	// Token: 0x04003783 RID: 14211
	private float deathTimeout;

	// Token: 0x04003784 RID: 14212
	private bool didImpact;

	// Token: 0x04003785 RID: 14213
	private Collider[] collisions;

	// Token: 0x04003786 RID: 14214
	private bool reachedSpinoutLocation;

	// Token: 0x04003787 RID: 14215
	private const float FleeDistance = 130f;

	// Token: 0x04003788 RID: 14216
	private float destination_min_dist = 2f;

	// Token: 0x04003789 RID: 14217
	private float currentOrbitDistance;

	// Token: 0x0400378A RID: 14218
	private float currentOrbitTime;

	// Token: 0x0400378B RID: 14219
	private bool hasEnteredOrbit;

	// Token: 0x0400378C RID: 14220
	private float orbitStartTime;

	// Token: 0x0400378D RID: 14221
	public float maxOrbitDuration = 30f;

	// Token: 0x0400378E RID: 14222
	private bool breakingOrbit;

	// Token: 0x0400378F RID: 14223
	private int orbitPointsReached;

	// Token: 0x04003790 RID: 14224
	private float timeBetweenRocketsOrbit = 0.5f;

	// Token: 0x04003791 RID: 14225
	private bool didGetToDesination;

	// Token: 0x04003792 RID: 14226
	public List<global::MonumentInfo> _visitedMonuments;

	// Token: 0x04003793 RID: 14227
	public float arrivalTime;

	// Token: 0x04003794 RID: 14228
	public global::GameObjectRef rocketProjectile;

	// Token: 0x04003795 RID: 14229
	public global::GameObjectRef rocketProjectile_Napalm;

	// Token: 0x04003796 RID: 14230
	public bool leftTubeFiredLast;

	// Token: 0x04003797 RID: 14231
	public float lastRocketTime;

	// Token: 0x04003798 RID: 14232
	public float timeBetweenRockets = 0.2f;

	// Token: 0x04003799 RID: 14233
	public int numRocketsLeft = 12;

	// Token: 0x0400379A RID: 14234
	public const int maxRockets = 12;

	// Token: 0x0400379B RID: 14235
	public Vector3 strafe_target_position;

	// Token: 0x0400379C RID: 14236
	[NonSerialized]
	public global::BasePlayer strafe_target;

	// Token: 0x0400379D RID: 14237
	public bool puttingDistance;

	// Token: 0x0400379E RID: 14238
	public const float strafe_approach_range = 175f;

	// Token: 0x0400379F RID: 14239
	public const float strafe_firing_range = 150f;

	// Token: 0x040037A0 RID: 14240
	private float get_out_of_strafe_distance = 15f;

	// Token: 0x040037A1 RID: 14241
	private bool passNapalm;

	// Token: 0x040037A2 RID: 14242
	private Vector3 cached_strafe_pos;

	// Token: 0x040037A3 RID: 14243
	private TimeSince timeSinceRefreshed;

	// Token: 0x040037A4 RID: 14244
	private bool useNapalm;

	// Token: 0x040037A5 RID: 14245
	[NonSerialized]
	public float lastNapalmTime = float.NegativeInfinity;

	// Token: 0x040037A6 RID: 14246
	[NonSerialized]
	public float lastStrafeTime = float.NegativeInfinity;

	// Token: 0x040037A7 RID: 14247
	private float _lastThinkTime;

	// Token: 0x020008A3 RID: 2211
	public class targetinfo
	{
		// Token: 0x06004B14 RID: 19220 RVA: 0x001B7010 File Offset: 0x001B5210
		public targetinfo(global::BaseEntity initEnt, global::BasePlayer initPly = null)
		{
			this.ply = initPly;
			this.ent = initEnt;
			this.lastSeenTime = float.PositiveInfinity;
			this.nextLOSCheck = UnityEngine.Time.realtimeSinceStartup + 1.5f;
		}

		// Token: 0x06004B15 RID: 19221 RVA: 0x001B7050 File Offset: 0x001B5250
		public bool IsVisible()
		{
			return this.TimeSinceSeen() < 1.5f;
		}

		// Token: 0x06004B16 RID: 19222 RVA: 0x001B7060 File Offset: 0x001B5260
		public float TimeSinceSeen()
		{
			return UnityEngine.Time.realtimeSinceStartup - this.lastSeenTime;
		}

		// Token: 0x040037A8 RID: 14248
		public global::BasePlayer ply;

		// Token: 0x040037A9 RID: 14249
		public global::BaseEntity ent;

		// Token: 0x040037AA RID: 14250
		public float lastSeenTime = float.PositiveInfinity;

		// Token: 0x040037AB RID: 14251
		public float visibleFor;

		// Token: 0x040037AC RID: 14252
		public float nextLOSCheck;
	}

	// Token: 0x020008A4 RID: 2212
	public class DangerZone
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06004B17 RID: 19223 RVA: 0x001B7070 File Offset: 0x001B5270
		public Vector3 Centre
		{
			get
			{
				if (this.parent == null)
				{
					return this.centre;
				}
				return this.parent.transform.TransformPoint(this.centre);
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06004B18 RID: 19224 RVA: 0x001B70A0 File Offset: 0x001B52A0
		// (set) Token: 0x06004B19 RID: 19225 RVA: 0x001B70A8 File Offset: 0x001B52A8
		public float Score
		{
			get
			{
				return this.score;
			}
			set
			{
				this.score = value;
				this.lastActiveTime = UnityEngine.Time.realtimeSinceStartup;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06004B1A RID: 19226 RVA: 0x001B70BC File Offset: 0x001B52BC
		public float LastActiveTime
		{
			get
			{
				return this.lastActiveTime;
			}
		}

		// Token: 0x06004B1B RID: 19227 RVA: 0x001B70C4 File Offset: 0x001B52C4
		public DangerZone(Vector3 centre, float radius = 20f, global::BaseEntity parent = null)
		{
			if (parent == null)
			{
				this.centre = centre;
			}
			else
			{
				this.centre = parent.transform.InverseTransformPoint(centre);
			}
			this.parent = parent;
			this.Radius = radius;
			this.IsInMonument = global::PatrolHelicopterAI.IsInsideMonument(this.centre);
		}

		// Token: 0x06004B1C RID: 19228 RVA: 0x001B7128 File Offset: 0x001B5328
		public bool IsPointInside(Vector3 point)
		{
			return Vector3.Distance(point, this.Centre) <= this.Radius;
		}

		// Token: 0x06004B1D RID: 19229 RVA: 0x001B7144 File Offset: 0x001B5344
		public bool IsStale()
		{
			return UnityEngine.Time.realtimeSinceStartup - this.lastActiveTime > 5f;
		}

		// Token: 0x06004B1E RID: 19230 RVA: 0x001B715C File Offset: 0x001B535C
		public Vector3 GetNearestEdge(Vector3 point)
		{
			Vector3 normalized = (point - this.Centre).normalized;
			normalized.y = 0f;
			return this.Centre + normalized * this.Radius;
		}

		// Token: 0x040037AD RID: 14253
		public float Radius;

		// Token: 0x040037AE RID: 14254
		public bool IsInMonument;

		// Token: 0x040037AF RID: 14255
		private float score;

		// Token: 0x040037B0 RID: 14256
		private float lastActiveTime = UnityEngine.Time.realtimeSinceStartup;

		// Token: 0x040037B1 RID: 14257
		private const float isStaleTime = 5f;

		// Token: 0x040037B2 RID: 14258
		private Vector3 centre;

		// Token: 0x040037B3 RID: 14259
		private global::BaseEntity parent;
	}

	// Token: 0x020008A5 RID: 2213
	public enum aiState
	{
		// Token: 0x040037B5 RID: 14261
		IDLE,
		// Token: 0x040037B6 RID: 14262
		MOVE,
		// Token: 0x040037B7 RID: 14263
		ORBIT,
		// Token: 0x040037B8 RID: 14264
		STRAFE,
		// Token: 0x040037B9 RID: 14265
		PATROL,
		// Token: 0x040037BA RID: 14266
		ORBITSTRAFE,
		// Token: 0x040037BB RID: 14267
		GUARD,
		// Token: 0x040037BC RID: 14268
		FLEE,
		// Token: 0x040037BD RID: 14269
		DEATH
	}
}
