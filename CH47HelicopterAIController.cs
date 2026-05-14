using System;
using System.Collections.Generic;
using Oxide.Core;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000980 RID: 2432
public class CH47HelicopterAIController : global::CH47Helicopter
{
	// Token: 0x06004F62 RID: 20322 RVA: 0x001CC6B8 File Offset: 0x001CA8B8
	[ServerVar]
	public static void dropCrate()
	{
		foreach (global::CH47HelicopterAIController ch47HelicopterAIController in UnityEngine.Object.FindObjectsByType<global::CH47HelicopterAIController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			if (ch47HelicopterAIController.isServer)
			{
				ch47HelicopterAIController.DropCrate();
			}
		}
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x001CC6F0 File Offset: 0x001CA8F0
	public void DropCrate()
	{
		if (this.numCrates <= 0)
		{
			return;
		}
		Vector3 pos = base.transform.position + Vector3.down * 5f;
		Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.lockedCratePrefab.resourcePath, pos, rot, true);
		if (baseEntity)
		{
			Interface.CallHook("OnHelicopterDropCrate", this);
			baseEntity.SendMessage("SetWasDropped");
			baseEntity.Spawn();
		}
		this.numCrates--;
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x001CC794 File Offset: 0x001CA994
	public bool OutOfCrates()
	{
		object obj = Interface.CallHook("OnHelicopterOutOfCrates", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.numCrates <= 0;
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x001CC7CC File Offset: 0x001CA9CC
	public bool CanDropCrate()
	{
		object obj = Interface.CallHook("CanHelicopterDropCrate", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.numCrates > 0;
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x001CC800 File Offset: 0x001CAA00
	public bool IsDropDoorOpen()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x06004F67 RID: 20327 RVA: 0x001CC810 File Offset: 0x001CAA10
	public void SetDropDoorOpen(bool open)
	{
		if (Interface.CallHook("OnHelicopterDropDoorOpen", this) != null)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved8, open, false, true);
	}

	// Token: 0x06004F68 RID: 20328 RVA: 0x001CC830 File Offset: 0x001CAA30
	public bool ShouldLand()
	{
		return this.shouldLand;
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x001CC838 File Offset: 0x001CAA38
	public void SetLandingTarget(Vector3 target)
	{
		this.shouldLand = true;
		this.landingTarget = target;
		this.numCrates = 0;
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x001CC850 File Offset: 0x001CAA50
	public void ClearLandingTarget()
	{
		this.shouldLand = false;
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x001CC85C File Offset: 0x001CAA5C
	public void TriggeredEventSpawn()
	{
		Vector3 vector = global::TerrainMeta.RandomPointOffshore(false, true);
		vector.y = global::WaterLevel.GetWaterSurface(vector, false, false, null) + 30f;
		base.transform.position = vector;
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x001CC894 File Offset: 0x001CAA94
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (Interface.CallHook("CanUseHelicopter", player, this) != null)
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06004F6D RID: 20333 RVA: 0x001CC8B0 File Offset: 0x001CAAB0
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.CheckSpawnScientists), 0.25f);
		this.SetMoveTarget(base.transform.position);
	}

	// Token: 0x06004F6E RID: 20334 RVA: 0x001CC8E0 File Offset: 0x001CAAE0
	public void SpawnPassenger(Vector3 spawnPos)
	{
		this.SpawnInternal(spawnPos, this.dismountablePrefab);
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x001CC8F0 File Offset: 0x001CAAF0
	public void SpawnScientist(Vector3 spawnPos)
	{
		this.SpawnInternal(spawnPos, this.scientistPrefab);
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x001CC900 File Offset: 0x001CAB00
	private void SpawnInternal(Vector3 spawnPos, global::GameObjectRef prefab)
	{
		global::HumanNPC humanNPC;
		if (prefab.GetEntity().Is(out humanNPC))
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefab.resourcePath, spawnPos, Quaternion.identity, true);
			baseEntity.Spawn();
			global::HumanNPC humanNPC2 = baseEntity as global::HumanNPC;
			this.AttemptMount(humanNPC2, true);
			if (prefab == this.scientistPrefab)
			{
				humanNPC2.Brain.SetEnabled(false);
			}
			this.OnSpawnedHuman(humanNPC2);
			return;
		}
		Rust.Ai.Gen2.BaseNPC2 baseNPC;
		if (prefab.GetEntity().Is(out baseNPC))
		{
			global::BaseMountable baseMountable = null;
			float num = float.MaxValue;
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
			{
				if (!mountPointInfo.mountable.AnyMounted())
				{
					bool flag = false;
					using (List<Rust.Ai.Gen2.BaseNPC2>.Enumerator enumerator2 = this.parentedNpcs.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (Vector3.Distance(enumerator2.Current.transform.position, mountPointInfo.mountable.mountAnchor.position) < 0.5f)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						float num2 = Vector3.Distance(mountPointInfo.mountable.mountAnchor.position, spawnPos);
						if (num2 < num)
						{
							baseMountable = mountPointInfo.mountable;
							num = num2;
						}
					}
				}
			}
			if (baseMountable != null)
			{
				global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(prefab.resourcePath, spawnPos, Quaternion.identity, true);
				baseEntity2.Spawn();
				this.parentedNpcs.Add(baseEntity2 as Rust.Ai.Gen2.BaseNPC2);
				baseEntity2.SetParent(this, false, false);
				baseEntity2.transform.position = baseMountable.mountAnchor.position;
				baseEntity2.transform.rotation = baseMountable.mountAnchor.rotation;
				baseEntity2.GetComponent<NavMeshAgent>().enabled = false;
			}
		}
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x001CCAF4 File Offset: 0x001CACF4
	public bool TryDismountOne()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable && mountPointInfo.mountable.AnyMounted())
			{
				mountPointInfo.mountable.DismountAllPlayers();
				return true;
			}
		}
		foreach (Rust.Ai.Gen2.BaseNPC2 baseNPC in this.parentedNpcs)
		{
			Transform transform = null;
			float num = float.MaxValue;
			foreach (Transform transform2 in this.dismountPositions)
			{
				bool flag = false;
				using (List<Rust.Ai.Gen2.BaseNPC2>.Enumerator enumerator3 = this.parentedNpcs.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (Vector3.Distance(enumerator3.Current.transform.position, transform2.position) < 0.5f)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					float num2 = Vector3.Distance(baseNPC.transform.position, transform2.position);
					if (num2 < num)
					{
						num = num2;
						transform = transform2;
					}
				}
			}
			if (transform != null)
			{
				baseNPC.SetParent(null, true, false);
				baseNPC.GetComponent<NavMeshAgent>().enabled = true;
				this.parentedNpcs.Remove(baseNPC);
				baseNPC.transform.position = transform.position;
				baseNPC.transform.rotation = transform.rotation;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004F72 RID: 20338 RVA: 0x001CCCEC File Offset: 0x001CAEEC
	private void OnSpawnedHuman(global::HumanNPC human)
	{
		if (human == null)
		{
			return;
		}
		if (human.Brain != null && human.Brain.Senses != null)
		{
			human.Brain.Senses.ignoreTutorialPlayers = true;
		}
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x001CCD24 File Offset: 0x001CAF24
	public void CheckSpawnScientists()
	{
		if (global::ValidBounds.Test(this, base.transform.position))
		{
			base.Invoke(new Action(this.SpawnScientists), 2f);
			return;
		}
		base.Invoke(new Action(this.CheckSpawnScientists), 2f);
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x001CCD74 File Offset: 0x001CAF74
	public void SpawnScientists()
	{
		if (this.shouldLand)
		{
			float dropoffScale = global::CH47LandingZone.GetClosest(this.landingTarget).dropoffScale;
			int num = Mathf.FloorToInt((float)(this.mountPoints.Count - 2) * dropoffScale);
			for (int i = 0; i < num; i++)
			{
				Vector3 spawnPos = base.transform.position + base.transform.forward * 10f;
				this.SpawnPassenger(spawnPos);
			}
			Vector3 spawnPos2 = base.transform.position - base.transform.forward * 15f;
			this.SpawnPassenger(spawnPos2);
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			Vector3 spawnPos3 = base.transform.position + base.transform.forward * 10f;
			this.SpawnScientist(spawnPos3);
		}
		Vector3 spawnPos4 = base.transform.position - base.transform.forward * 15f;
		this.SpawnScientist(spawnPos4);
	}

	// Token: 0x06004F75 RID: 20341 RVA: 0x001CCE8C File Offset: 0x001CB08C
	public void EnableFacingOverride(bool enabled)
	{
		this.aimDirOverride = enabled;
	}

	// Token: 0x06004F76 RID: 20342 RVA: 0x001CCE98 File Offset: 0x001CB098
	public void SetMoveTarget(Vector3 position)
	{
		this._moveTarget = position;
	}

	// Token: 0x06004F77 RID: 20343 RVA: 0x001CCEA4 File Offset: 0x001CB0A4
	public Vector3 GetMoveTarget()
	{
		return this._moveTarget;
	}

	// Token: 0x06004F78 RID: 20344 RVA: 0x001CCEAC File Offset: 0x001CB0AC
	public void SetAimDirection(Vector3 dir)
	{
		this._aimDirection = dir;
	}

	// Token: 0x06004F79 RID: 20345 RVA: 0x001CCEB8 File Offset: 0x001CB0B8
	public Vector3 GetAimDirectionOverride()
	{
		return this._aimDirection;
	}

	// Token: 0x06004F7A RID: 20346 RVA: 0x001CCEC0 File Offset: 0x001CB0C0
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x001CCED0 File Offset: 0x001CB0D0
	public override void MounteeTookDamage(global::BasePlayer mountee, global::HitInfo info)
	{
		this.InitiateAnger();
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x001CCED8 File Offset: 0x001CB0D8
	public void CancelAnger()
	{
		if (base.SecondsSinceAttacked > 120f)
		{
			this.UnHostile();
			base.CancelInvoke(new Action(this.UnHostile));
		}
	}

	// Token: 0x06004F7D RID: 20349 RVA: 0x001CCF00 File Offset: 0x001CB100
	public void InitiateAnger()
	{
		base.CancelInvoke(new Action(this.UnHostile));
		base.Invoke(new Action(this.UnHostile), 120f);
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (mounted)
				{
					global::ScientistNPC scientistNPC = mounted as global::ScientistNPC;
					if (scientistNPC != null)
					{
						scientistNPC.Brain.SetEnabled(true);
					}
				}
			}
		}
	}

	// Token: 0x06004F7E RID: 20350 RVA: 0x001CCFB4 File Offset: 0x001CB1B4
	public void UnHostile()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (mounted)
				{
					global::ScientistNPC scientistNPC = mounted as global::ScientistNPC;
					if (scientistNPC != null)
					{
						scientistNPC.Brain.SetEnabled(false);
					}
				}
			}
		}
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x001CD040 File Offset: 0x001CB240
	public override void OnDied(global::HitInfo info)
	{
		if (Interface.CallHook("OnEntityDestroy", this) != null)
		{
			return;
		}
		if (!this.OutOfCrates())
		{
			this.DropCrate();
		}
		base.OnDied(info);
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x001CD068 File Offset: 0x001CB268
	public override void OnAttacked(global::HitInfo info)
	{
		if (Interface.CallHook("OnHelicopterAttack", this, info) != null)
		{
			return;
		}
		base.OnAttacked(info);
		this.InitiateAnger();
		base.SetFlag(global::BaseEntity.Flags.Reserved9, base.healthFraction <= 0.8f, false, true);
		base.SetFlag(global::BaseEntity.Flags.OnFire, base.healthFraction <= 0.33f, false, true);
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x001CD0C8 File Offset: 0x001CB2C8
	public void DelayedKill()
	{
		this.DismountAllPlayers();
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x001CD0D8 File Offset: 0x001CB2D8
	public override void DismountAllPlayers()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (mounted && mounted.IsAlive())
				{
					mounted.Hurt(10000f, Rust.DamageType.Explosion, this, false);
				}
			}
		}
		foreach (Rust.Ai.Gen2.BaseNPC2 baseNPC in this.parentedNpcs)
		{
			if (baseNPC.IsAlive())
			{
				baseNPC.Hurt(10000f, Rust.DamageType.Explosion, this, false);
			}
		}
		this.parentedNpcs.Clear();
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x001CD1C0 File Offset: 0x001CB3C0
	public override void AdminKill()
	{
		this.DismountAllPlayers();
		base.AdminKill();
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x001CD1D0 File Offset: 0x001CB3D0
	public void SetAltitudeProtection(bool on)
	{
		this.altitudeProtection = on;
	}

	// Token: 0x06004F85 RID: 20357 RVA: 0x001CD1DC File Offset: 0x001CB3DC
	public void CalculateDesiredAltitude()
	{
		this.CalculateOverrideAltitude();
		if (this.altOverride > this.currentDesiredAltitude)
		{
			this.currentDesiredAltitude = this.altOverride;
			return;
		}
		this.currentDesiredAltitude = Mathf.MoveTowards(this.currentDesiredAltitude, this.altOverride, Time.fixedDeltaTime * 5f);
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x001CD230 File Offset: 0x001CB430
	public void SetMinHoverHeight(float newHeight)
	{
		this.hoverHeight = newHeight;
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x001CD23C File Offset: 0x001CB43C
	public float CalculateOverrideAltitude()
	{
		if (Time.frameCount == this.lastAltitudeCheckFrame)
		{
			return this.altOverride;
		}
		this.lastAltitudeCheckFrame = Time.frameCount;
		float y = this.GetMoveTarget().y;
		float waterOrTerrainSurface = global::WaterLevel.GetWaterOrTerrainSurface(this.GetMoveTarget(), false, false, null);
		float num = Mathf.Max(y, waterOrTerrainSurface + this.hoverHeight);
		if (this.altitudeProtection)
		{
			Vector3 rhs = (this.rigidBody.velocity.magnitude < 0.1f) ? base.transform.forward : this.rigidBody.velocity.normalized;
			Vector3 normalized = (Vector3.Cross(Vector3.Cross(base.transform.up, rhs), Vector3.up) + Vector3.down * 0.3f).normalized;
			RaycastHit raycastHit;
			RaycastHit raycastHit2;
			if (Physics.SphereCast(base.transform.position - normalized * 20f, 20f, normalized, out raycastHit, 75f, 1218511105) && Physics.SphereCast(raycastHit.point + Vector3.up * 200f, 20f, Vector3.down, out raycastHit2, 200f, 1218511105))
			{
				num = raycastHit2.point.y + this.hoverHeight;
			}
		}
		this.altOverride = num;
		return this.altOverride;
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x001CD3A4 File Offset: 0x001CB5A4
	public override void SetDefaultInputState()
	{
		this.currentInputState.Reset();
		Vector3 moveTarget = this.GetMoveTarget();
		Vector3 vector = Vector3.Cross(base.transform.right, Vector3.up);
		Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
		float num = -Vector3.Dot(Vector3.up, base.transform.right);
		float num2 = Vector3.Dot(Vector3.up, base.transform.forward);
		float num3 = Vector3Ex.Distance2D(base.transform.position, moveTarget);
		float y = base.transform.position.y;
		float num4 = this.currentDesiredAltitude;
		(base.transform.position + base.transform.forward * 10f).y = num4;
		Vector3 lhs = Vector3Ex.Direction2D(moveTarget, base.transform.position);
		float num5 = -Vector3.Dot(lhs, vector2);
		float num6 = Vector3.Dot(lhs, vector);
		float num7 = Mathf.InverseLerp(0f, 25f, num3);
		if (num6 > 0f)
		{
			float num8 = Mathf.InverseLerp(-this.maxTiltAngle, 0f, num2);
			this.currentInputState.pitch = 1f * num6 * num8 * num7;
		}
		else
		{
			float num9 = 1f - Mathf.InverseLerp(0f, this.maxTiltAngle, num2);
			this.currentInputState.pitch = 1f * num6 * num9 * num7;
		}
		if (num5 > 0f)
		{
			float num10 = Mathf.InverseLerp(-this.maxTiltAngle, 0f, num);
			this.currentInputState.roll = 1f * num5 * num10 * num7;
		}
		else
		{
			float num11 = 1f - Mathf.InverseLerp(0f, this.maxTiltAngle, num);
			this.currentInputState.roll = 1f * num5 * num11 * num7;
		}
		float value = Mathf.Abs(num4 - y);
		float num12 = 1f - Mathf.InverseLerp(10f, 30f, value);
		this.currentInputState.pitch *= num12;
		this.currentInputState.roll *= num12;
		float num13 = this.maxTiltAngle;
		float num14 = Mathf.InverseLerp(0f + Mathf.Abs(this.currentInputState.pitch) * num13, num13 + Mathf.Abs(this.currentInputState.pitch) * num13, Mathf.Abs(num2));
		this.currentInputState.pitch += num14 * ((num2 < 0f) ? -1f : 1f);
		float num15 = Mathf.InverseLerp(0f + Mathf.Abs(this.currentInputState.roll) * num13, num13 + Mathf.Abs(this.currentInputState.roll) * num13, Mathf.Abs(num));
		this.currentInputState.roll += num15 * ((num < 0f) ? -1f : 1f);
		if (this.aimDirOverride || num3 > 30f)
		{
			Vector3 rhs = this.aimDirOverride ? this.GetAimDirectionOverride() : Vector3Ex.Direction2D(this.GetMoveTarget(), base.transform.position);
			Vector3 to = this.aimDirOverride ? this.GetAimDirectionOverride() : Vector3Ex.Direction2D(this.GetMoveTarget(), base.transform.position);
			float num16 = Vector3.Dot(vector2, rhs);
			float f = Vector3.Angle(vector, to);
			float num17 = Mathf.InverseLerp(0f, 70f, Mathf.Abs(f));
			this.currentInputState.yaw = ((num16 > 0f) ? 1f : 0f);
			this.currentInputState.yaw -= ((num16 < 0f) ? 1f : 0f);
			this.currentInputState.yaw *= num17;
		}
		float throttle = Mathf.InverseLerp(5f, 30f, num3);
		this.currentInputState.throttle = throttle;
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x001CD7A8 File Offset: 0x001CB9A8
	public void MaintainAIAltutide()
	{
		ref Vector3 ptr = base.transform.position + this.rigidBody.velocity;
		float num = this.currentDesiredAltitude;
		float y = ptr.y;
		float value = Mathf.Abs(num - y);
		bool flag = num > y;
		float d = Mathf.InverseLerp(0f, 10f, value) * this.AiAltitudeForce * (flag ? 1f : -1f);
		this.rigidBody.AddForce(Vector3.up * d, ForceMode.Force);
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x001CD82C File Offset: 0x001CBA2C
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("CH47HeliAI.VehicleFixedUpdate", 0))
		{
			this.hoverForceScale = 1f;
			base.VehicleFixedUpdate();
			base.SetFlag(global::BaseEntity.Flags.Reserved5, TOD_Sky.Instance.IsNight, false, true);
			this.CalculateDesiredAltitude();
			this.MaintainAIAltutide();
		}
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x001CD898 File Offset: 0x001CBA98
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
			{
				if (mountPointInfo.mountable != null)
				{
					global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
					if (mounted && mounted.transform != null && !mounted.IsDestroyed && !mounted.IsDead() && mounted.IsNpc)
					{
						mounted.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
			}
		}
		base.DestroyShared();
	}

	// Token: 0x04003D21 RID: 15649
	[Tooltip("Prefab for the NPCs that will be spawned in the helicopter IF it doesn't land and just drops a crate.")]
	public global::GameObjectRef scientistPrefab;

	// Token: 0x04003D22 RID: 15650
	[Tooltip("Prefab for the NPCs that will be spawned in the helicopter IF it lands.")]
	public global::GameObjectRef dismountablePrefab;

	// Token: 0x04003D23 RID: 15651
	public float maxTiltAngle = 0.3f;

	// Token: 0x04003D24 RID: 15652
	public float AiAltitudeForce = 10000f;

	// Token: 0x04003D25 RID: 15653
	public global::GameObjectRef lockedCratePrefab;

	// Token: 0x04003D26 RID: 15654
	public const global::BaseEntity.Flags Flag_Damaged = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04003D27 RID: 15655
	public const global::BaseEntity.Flags Flag_NearDeath = global::BaseEntity.Flags.OnFire;

	// Token: 0x04003D28 RID: 15656
	public const global::BaseEntity.Flags Flag_DropDoorOpen = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04003D29 RID: 15657
	public Vector3 landingTarget;

	// Token: 0x04003D2A RID: 15658
	private List<Rust.Ai.Gen2.BaseNPC2> parentedNpcs = new List<Rust.Ai.Gen2.BaseNPC2>();

	// Token: 0x04003D2B RID: 15659
	public int numCrates = 1;

	// Token: 0x04003D2C RID: 15660
	private bool shouldLand;

	// Token: 0x04003D2D RID: 15661
	public bool aimDirOverride;

	// Token: 0x04003D2E RID: 15662
	public Vector3 _aimDirection = Vector3.forward;

	// Token: 0x04003D2F RID: 15663
	public Vector3 _moveTarget = Vector3.zero;

	// Token: 0x04003D30 RID: 15664
	public int lastAltitudeCheckFrame;

	// Token: 0x04003D31 RID: 15665
	public float altOverride;

	// Token: 0x04003D32 RID: 15666
	public float currentDesiredAltitude;

	// Token: 0x04003D33 RID: 15667
	private bool altitudeProtection = true;

	// Token: 0x04003D34 RID: 15668
	public float hoverHeight = 30f;
}
