using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using VacuumBreather;

// Token: 0x02000953 RID: 2387
public class BaseBoat : global::BaseVehicle
{
	// Token: 0x06004E42 RID: 20034 RVA: 0x001C5404 File Offset: 0x001C3604
	[ServerVar]
	[Help("Seconds until boat starts drifting to shore if there's nobody around")]
	public static int seconds_until_shore_drift(ConsoleSystem.Arg arg)
	{
		global::BaseBoat.secondsUntilShoreDrift = arg.GetInt(0, global::BaseBoat.secondsUntilShoreDrift);
		global::BaseBoat.UpdateShoreDriftInvokeOnAll();
		return global::BaseBoat.secondsUntilShoreDrift;
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x001C5424 File Offset: 0x001C3624
	[ServerVar]
	[Help("Seconds between shore drift teleport ticks")]
	public static int seconds_between_shore_drift(ConsoleSystem.Arg arg)
	{
		global::BaseBoat.secondsBetweenShoreDrift = arg.GetInt(0, global::BaseBoat.secondsBetweenShoreDrift);
		global::BaseBoat.UpdateShoreDriftInvokeOnAll();
		return global::BaseBoat.secondsBetweenShoreDrift;
	}

	// Token: 0x06004E44 RID: 20036 RVA: 0x001C5444 File Offset: 0x001C3644
	public virtual bool DriftDelayed()
	{
		return UnityEngine.Time.realtimeSinceStartup < this.driftDelayedUntil;
	}

	// Token: 0x06004E45 RID: 20037 RVA: 0x001C5454 File Offset: 0x001C3654
	public void SetDriftDelayAmount(float delayAmount)
	{
		this.driftDelayedUntil = UnityEngine.Time.realtimeSinceStartup + delayAmount;
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x001C5464 File Offset: 0x001C3664
	public bool InDryDock()
	{
		return base.GetParentEntity() != null;
	}

	// Token: 0x06004E47 RID: 20039 RVA: 0x001C5474 File Offset: 0x001C3674
	public override float AntiHackVelocity()
	{
		return 25f;
	}

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x06004E48 RID: 20040 RVA: 0x001C547C File Offset: 0x001C367C
	protected virtual bool AllowKinematicDrift
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E49 RID: 20041 RVA: 0x001C5480 File Offset: 0x001C3680
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.isKinematic = false;
		if (this.rigidBody == null)
		{
			Debug.LogWarning("Boat rigidbody null");
			return;
		}
		if (this.centerOfMass == null)
		{
			Debug.LogWarning("boat COM null");
			return;
		}
		this.rigidBody.centerOfMass = this.centerOfMass.localPosition;
		if (this.planeFitPoints == null || this.planeFitPoints.Length != 3)
		{
			Debug.LogWarning("Boats require 3 plane fit points");
			return;
		}
		this.worldAnchors = new Vector3[3];
		this.pidController = new VacuumBreather.PidQuaternionController(this.wavePID.x, this.wavePID.y, this.wavePID.z);
		if (Rust.Application.isLoadingSave)
		{
			base.InvokeRandomized(new Action(this.CheckDriftToShore), (float)global::BaseBoat.secondsBetweenShoreDrift, (float)global::BaseBoat.secondsBetweenShoreDrift, (float)global::BaseBoat.secondsBetweenShoreDrift * 0.1f);
			return;
		}
		this.shoreDriftTimer = 0f;
		base.InvokeRandomized(new Action(this.CheckDriftToShore), (float)global::BaseBoat.secondsUntilShoreDrift, (float)global::BaseBoat.secondsBetweenShoreDrift, (float)global::BaseBoat.secondsBetweenShoreDrift * 0.1f);
	}

	// Token: 0x06004E4A RID: 20042 RVA: 0x001C55AC File Offset: 0x001C37AC
	public override void RunAIDriverTick()
	{
		if (this.aiInputProvider == null)
		{
			this.RemoveAIDriver(true);
			return;
		}
		this.aiInputProvider.OnTick(this, base.TimeSinceLastAIUpdate, ref this.steering, ref this.gasPedal);
	}

	// Token: 0x06004E4B RID: 20043 RVA: 0x001C55E4 File Offset: 0x001C37E4
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		if (base.IsDriver(player))
		{
			this.DriverInput(inputState, player);
		}
	}

	// Token: 0x06004E4C RID: 20044 RVA: 0x001C55F8 File Offset: 0x001C37F8
	public virtual void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			this.gasPedal = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			this.gasPedal = -0.5f;
		}
		else
		{
			this.gasPedal = 0f;
		}
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			this.steering = 1f;
			return;
		}
		if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.steering = -1f;
			return;
		}
		this.steering = 0f;
	}

	// Token: 0x06004E4D RID: 20045 RVA: 0x001C5674 File Offset: 0x001C3874
	public void OnPoolDestroyed()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06004E4E RID: 20046 RVA: 0x001C5680 File Offset: 0x001C3880
	public void WakeUp()
	{
		if (this.rigidBody != null)
		{
			this.rigidBody.WakeUp();
			this.rigidBody.AddForce(Vector3.up * 0.1f, ForceMode.Impulse);
		}
	}

	// Token: 0x06004E4F RID: 20047 RVA: 0x001C56B8 File Offset: 0x001C38B8
	protected override void OnServerWake()
	{
		if (this.buoyancy != null)
		{
			this.buoyancy.Wake();
		}
	}

	// Token: 0x06004E50 RID: 20048 RVA: 0x001C56D4 File Offset: 0x001C38D4
	public virtual bool EngineOn()
	{
		return base.HasDriver() && !base.IsFlipped();
	}

	// Token: 0x06004E51 RID: 20049 RVA: 0x001C56EC File Offset: 0x001C38EC
	public virtual bool EngineOnEligible()
	{
		return this.EngineOn() && !base.IsFlipped() && base.healthFraction > 0f;
	}

	// Token: 0x06004E52 RID: 20050 RVA: 0x001C5710 File Offset: 0x001C3910
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseBoat.VehicleFixedUpdate", 0))
		{
			if (!this.EngineOn())
			{
				this.gasPedal = 0f;
				this.steering = 0f;
			}
			base.VehicleFixedUpdate();
			if (!this.SkipBoatForcedUpdate)
			{
				if (!this.IsDead())
				{
					this.ApplyCorrectionForces();
				}
				if (this.gasPedal != 0f && this.buoyancy.submergedFraction > 0.3f && global::WaterLevel.Test(this.thrustPoint.position, true, true, this))
				{
					Vector3 force = (base.transform.forward + base.transform.right * (this.steering * this.steeringScale)).normalized * (this.gasPedal * this.engineThrust);
					this.rigidBody.AddForceAtPosition(force, this.thrustPoint.position, ForceMode.Force);
				}
				if (this.AnyMounted() && base.IsFlipped())
				{
					if (global::BaseBoat.debug_eject_ai)
					{
						Debug.LogWarning(string.Format("Ejecting players from flipped boat {0}", this));
						Debug.LogWarning(string.Format("Boat was in state / pos {0} / rot {1}", base.transform.position, base.transform.rotation.eulerAngles));
					}
					this.DismountAllPlayers();
				}
			}
		}
	}

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x06004E53 RID: 20051 RVA: 0x001C588C File Offset: 0x001C3A8C
	protected virtual bool SkipBoatForcedUpdate
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E54 RID: 20052 RVA: 0x001C5890 File Offset: 0x001C3A90
	protected void ApplyCorrectionForces()
	{
		using (TimeWarning.New("ApplyCorrectionForces", 0))
		{
			if (this.applyCorrectionForces)
			{
				if (this.planeFitPoints != null && this.planeFitPoints.Length == 3)
				{
					if (this.EngineOn())
					{
						if (this.buoyancy.submergedFraction >= 0.5f)
						{
							Vector3 vector;
							Quaternion currentOrientation;
							base.transform.GetPositionAndRotation(out vector, out currentOrientation);
							Vector3 eulerAngles = currentOrientation.eulerAngles;
							Matrix4x4 matrix4x = Matrix4x4.TRS(vector, Quaternion.Euler(0f, eulerAngles.y, 0f), Vector3.one);
							for (int i = 0; i < this.planeFitPoints.Length; i++)
							{
								Vector3 vector2 = matrix4x.MultiplyPoint(this.planeFitPoints[i].localPosition);
								vector2.y = global::WaterLevel.GetWaterLevel(vector2, true);
								this.worldAnchors[i] = vector2;
							}
							float y = this.planeFitPoints[0].localPosition.y;
							float num = (this.worldAnchors[0].y + this.worldAnchors[1].y + this.worldAnchors[2].y) / 3f - y;
							float y2 = vector.y;
							float x = this.correctionRange.x;
							float y3 = this.correctionRange.y;
							if (y2 > num + x && y2 < num + y3)
							{
								float num2 = num - y2;
								Vector3 velocity = this.rigidBody.velocity;
								float num3 = num2 * this.correctionSpringForce;
								float num4 = -velocity.y * this.correctionSpringDamping;
								this.rigidBody.AddForce(0f, num3 + num4, 0f, (ForceMode)this.correctionForceMode);
							}
							if (y2 > num + y3)
							{
								Quaternion desiredOrientation = Quaternion.Euler(this.inAirDesiredPitch, eulerAngles.y, 0f);
								this.pidController.Kp = this.inAirPID.x;
								this.pidController.Ki = this.inAirPID.y;
								this.pidController.Kd = this.inAirPID.z;
								Vector3 torque = this.pidController.ComputeRequiredAngularAcceleration(currentOrientation, desiredOrientation, this.rigidBody.angularVelocity, UnityEngine.Time.fixedDeltaTime);
								this.rigidBody.AddTorque(torque, ForceMode.Acceleration);
							}
							else if (y2 > num + x)
							{
								Vector3 vector3 = Vector3.Cross(this.worldAnchors[1] - this.worldAnchors[0], this.worldAnchors[2] - this.worldAnchors[0]);
								Vector3 rhs = this.worldAnchors[2] - this.worldAnchors[1];
								Quaternion desiredOrientation2 = Quaternion.LookRotation(Vector3.Cross(vector3, rhs), vector3);
								this.pidController.Kp = this.wavePID.x;
								this.pidController.Ki = this.wavePID.y;
								this.pidController.Kd = this.wavePID.z;
								Vector3 torque2 = this.pidController.ComputeRequiredAngularAcceleration(currentOrientation, desiredOrientation2, this.rigidBody.angularVelocity, UnityEngine.Time.fixedDeltaTime);
								torque2.y = 0f;
								this.rigidBody.AddTorque(torque2, ForceMode.Acceleration);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004E55 RID: 20053 RVA: 0x001C5C08 File Offset: 0x001C3E08
	public static void WaterVehicleDecay(global::BaseCombatEntity entity, float decayTickRate, float timeSinceLastUsed, float outsideDecayMinutes, float deepWaterDecayMinutes, float decayStartDelayMinutes, bool preventDecayIndoors)
	{
		if (entity.healthFraction == 0f)
		{
			return;
		}
		if (timeSinceLastUsed < 60f * decayStartDelayMinutes)
		{
			return;
		}
		float overallWaterDepth = global::WaterLevel.GetOverallWaterDepth(entity.transform.position, true, false, null);
		float num = outsideDecayMinutes;
		if (preventDecayIndoors && !entity.IsOutside())
		{
			num = float.PositiveInfinity;
		}
		if (overallWaterDepth > 12f)
		{
			float t = Mathf.InverseLerp(12f, 16f, overallWaterDepth);
			float num2 = Mathf.Lerp(0.1f, 1f, t);
			num = Mathf.Min(num, deepWaterDecayMinutes / num2);
		}
		if (!float.IsPositiveInfinity(num))
		{
			float num3 = decayTickRate / 60f / num;
			entity.Hurt(entity.MaxHealth() * num3, Rust.DamageType.Decay, entity, false);
		}
	}

	// Token: 0x06004E56 RID: 20054 RVA: 0x001C5CB4 File Offset: 0x001C3EB4
	private void CheckDriftToShore()
	{
		if (!global::BaseBoat.do_shore_drift)
		{
			return;
		}
		if (this.DriftDelayed())
		{
			this.lastDriftCheckStatus = "Drift delay active";
			return;
		}
		if (this.shoreDriftTimer < (float)global::BaseBoat.secondsUntilShoreDrift - 1f)
		{
			this.lastDriftCheckStatus = "Was too soon";
			return;
		}
		if (!this.AllowKinematicDrift && this.rigidBody.isKinematic)
		{
			this.lastDriftCheckStatus = "Was kinematic";
			return;
		}
		if (base.IsOn())
		{
			this.lastDriftCheckStatus = "Was on";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (this.AnyPlayersOnBoat())
		{
			this.lastDriftCheckStatus = "Players were on boat";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (base.HasParent())
		{
			this.lastDriftCheckStatus = "Was parented";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (this.IsDead())
		{
			this.lastDriftCheckStatus = "Is dead";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (this.WaterFactor() < 0.1f)
		{
			this.lastDriftCheckStatus = "Not in water";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (global::TerrainTexturing.Instance == null)
		{
			this.lastDriftCheckStatus = "No terrain tex";
			this.shoreDriftTimer = 0f;
			return;
		}
		if (global::BaseNetworkable.HasConnections(base.transform.position))
		{
			this.lastDriftCheckStatus = "Players were nearby";
			return;
		}
		if (!ConVar.DeepSea.boat_drift_deep_sea && global::DeepSeaManager.IsInsideDeepSea(this))
		{
			return;
		}
		float num = this.bounds.MaxExtent() + 2f;
		float num2 = global::BaseBoat.drift_speed * (float)global::BaseBoat.secondsBetweenShoreDrift;
		ValueTuple<Vector3, float> coarseVectorToShore = global::TerrainTexturing.Instance.GetCoarseVectorToShore(base.transform.position);
		Vector3 item = coarseVectorToShore.Item1;
		float item2 = coarseVectorToShore.Item2;
		float num3 = 2f * num;
		if (item2 < num3)
		{
			this.shoreDriftTimer = 0f;
			this.lastDriftCheckStatus = "Was near shore already";
			return;
		}
		float maxDistance = num2 - num;
		Vector3 origin = base.transform.position + this.bounds.center + item * (num + 1f);
		Vector3 a = base.transform.position + this.bounds.center + item * num2;
		Ray ray = new Ray(origin, item);
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(ray, num, list, maxDistance, 1235583233, QueryTriggerInteraction.Ignore, this);
		if (list.Count > 0)
		{
			foreach (RaycastHit raycastHit in list)
			{
				if (raycastHit.collider != null)
				{
					global::BaseEntity baseEntity = raycastHit.collider.ToBaseEntity(false);
					if (baseEntity != null && baseEntity.HasEntityInParents(this))
					{
						continue;
					}
				}
				if (raycastHit.distance <= num3)
				{
					this.lastDriftCheckStatus = string.Format("Was blocked by {0}:{1} at {2}", (raycastHit.transform.parent != null) ? raycastHit.transform.parent.name : "", raycastHit.transform.name, raycastHit.transform.position);
					Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
					return;
				}
				a = raycastHit.point - item * num3;
				a.y = base.transform.position.y + this.bounds.center.y;
				break;
			}
		}
		Vector3 position = base.transform.position;
		base.transform.position = a - this.bounds.center;
		if (!this.rigidBody.isKinematic)
		{
			this.rigidBody.velocity = Vector3.zero;
			this.rigidBody.angularVelocity = Vector3.zero;
		}
		this.lastDriftCheckStatus = string.Format("Drifted {0:F0}m", Vector3.Distance(position, base.transform.position));
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		base.Invoke(new Action(this.GoToSleep), 0f);
	}

	// Token: 0x06004E57 RID: 20055 RVA: 0x001C60E8 File Offset: 0x001C42E8
	private void GoToSleep()
	{
		this.rigidBody.Sleep();
	}

	// Token: 0x06004E58 RID: 20056 RVA: 0x001C60F8 File Offset: 0x001C42F8
	public virtual bool AnyPlayersOnBoat()
	{
		return this.AnyMounted();
	}

	// Token: 0x06004E59 RID: 20057 RVA: 0x001C6100 File Offset: 0x001C4300
	public virtual void GetPlayersOnBoat(List<global::BasePlayer> players)
	{
		base.GetMountedPlayers(players);
	}

	// Token: 0x06004E5A RID: 20058 RVA: 0x001C610C File Offset: 0x001C430C
	public string GetDriftStatus()
	{
		return this.lastDriftCheckStatus;
	}

	// Token: 0x06004E5B RID: 20059 RVA: 0x001C6114 File Offset: 0x001C4314
	public static void UpdateShoreDriftInvokeOnAll()
	{
		foreach (global::BaseBoat baseBoat in global::BaseEntity.Util.FindAll<global::BaseBoat>())
		{
			if (baseBoat.IsValid())
			{
				baseBoat.UpdateShoreDriftInvoke();
			}
		}
	}

	// Token: 0x06004E5C RID: 20060 RVA: 0x001C6148 File Offset: 0x001C4348
	private void UpdateShoreDriftInvoke()
	{
		float time = Mathf.Max(0f, (float)global::BaseBoat.secondsUntilShoreDrift - this.shoreDriftTimer);
		base.InvokeRandomized(new Action(this.CheckDriftToShore), time, (float)global::BaseBoat.secondsBetweenShoreDrift, (float)global::BaseBoat.secondsBetweenShoreDrift * 0.1f);
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x001C6198 File Offset: 0x001C4398
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseBoat = Facepunch.Pool.Get<ProtoBuf.BaseBoat>();
		info.msg.baseBoat.shoreDriftTimerValue = this.shoreDriftTimer;
	}

	// Token: 0x06004E5E RID: 20062 RVA: 0x001C61CC File Offset: 0x001C43CC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseBoat != null && base.isServer)
		{
			this.shoreDriftTimer = info.msg.baseBoat.shoreDriftTimerValue;
		}
	}

	// Token: 0x06004E5F RID: 20063 RVA: 0x001C6208 File Offset: 0x001C4408
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		info = global::WaterLevel.GetWaterInfo(player.eyes.position, true, true, null);
		if (!info.isValid)
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x001C6238 File Offset: 0x001C4438
	public static List<Vector3> GenerateOceanPatrolPath(float minDistanceFromShore = 50f, float minWaterDepth = 8f)
	{
		object obj = Interface.CallHook("OnBoatPathGenerate");
		if (obj is List<Vector3>)
		{
			return (List<Vector3>)obj;
		}
		float x = global::TerrainMeta.Size.x;
		float num = x * 2f * 3.1415927f;
		float num2 = 30f;
		int num3 = Mathf.CeilToInt(num / num2);
		List<Vector3> list = new List<Vector3>();
		float num4 = x;
		float y = 0f;
		for (int i = 0; i < num3; i++)
		{
			float num5 = (float)i / (float)num3 * 360f;
			list.Add(new Vector3(Mathf.Sin(num5 * 0.017453292f) * num4, y, Mathf.Cos(num5 * 0.017453292f) * num4));
		}
		float d = 4f;
		float num6 = 200f;
		bool flag = true;
		int num7 = 0;
		while (num7 < ConVar.AI.ocean_patrol_path_iterations && flag)
		{
			flag = false;
			for (int j = 0; j < num3; j++)
			{
				Vector3 vector = list[j];
				int index = (j == 0) ? (num3 - 1) : (j - 1);
				int index2 = (j == num3 - 1) ? 0 : (j + 1);
				Vector3 b = list[index2];
				Vector3 b2 = list[index];
				Vector3 origin = vector;
				Vector3 normalized = (Vector3.zero - vector).normalized;
				Vector3 vector2 = vector + normalized * d;
				if (Vector3.Distance(vector2, b) <= num6 && Vector3.Distance(vector2, b2) <= num6)
				{
					bool flag2 = true;
					int num8 = 16;
					for (int k = 0; k < num8; k++)
					{
						float num9 = (float)k / (float)num8 * 360f;
						Vector3 normalized2 = new Vector3(Mathf.Sin(num9 * 0.017453292f), y, Mathf.Cos(num9 * 0.017453292f)).normalized;
						Vector3 vector3 = vector2 + normalized2 * 1f;
						Vector3 direction = normalized;
						if (vector3 != Vector3.zero)
						{
							direction = (vector3 - vector2).normalized;
						}
						RaycastHit raycastHit;
						if (UnityEngine.Physics.SphereCast(origin, 3f, direction, out raycastHit, minDistanceFromShore, 1084293377))
						{
							Collider collider = raycastHit.collider;
							if (collider != null && !collider.IsOnLayer(Rust.Layer.Terrain))
							{
								global::MonumentInfo monument = collider.GetMonument(true);
								if (monument != null && monument.IsOilRig())
								{
									goto IL_225;
								}
							}
							flag2 = false;
							break;
						}
						IL_225:;
					}
					if (flag2)
					{
						flag = true;
						list[j] = vector2;
					}
				}
			}
			num7++;
		}
		if (flag)
		{
			Debug.LogWarning("Failed to generate ocean patrol path");
			return null;
		}
		List<int> list2 = new List<int>();
		LineUtility.Simplify(list, 5f, list2);
		List<Vector3> list3 = list;
		list = new List<Vector3>();
		foreach (int index3 in list2)
		{
			list.Add(list3[index3]);
		}
		Debug.Log("Generated ocean patrol path with node count: " + list.Count.ToString());
		return list;
	}

	// Token: 0x04003BA4 RID: 15268
	[Header("Boat")]
	public float engineThrust = 10f;

	// Token: 0x04003BA5 RID: 15269
	public float steeringScale = 0.1f;

	// Token: 0x04003BA6 RID: 15270
	public Transform thrustPoint;

	// Token: 0x04003BA7 RID: 15271
	public Transform centerOfMass;

	// Token: 0x04003BA8 RID: 15272
	public global::Buoyancy buoyancy;

	// Token: 0x04003BA9 RID: 15273
	public bool preventDecayIndoors = true;

	// Token: 0x04003BAA RID: 15274
	[Header("Correction Forces")]
	public bool applyCorrectionForces = true;

	// Token: 0x04003BAB RID: 15275
	public Transform[] planeFitPoints;

	// Token: 0x04003BAC RID: 15276
	public Vector3 inAirPID;

	// Token: 0x04003BAD RID: 15277
	public float inAirDesiredPitch = -15f;

	// Token: 0x04003BAE RID: 15278
	public Vector3 wavePID;

	// Token: 0x04003BAF RID: 15279
	public global::MinMax correctionRange;

	// Token: 0x04003BB0 RID: 15280
	public global::BaseBoat.CorrectionForceMode correctionForceMode;

	// Token: 0x04003BB1 RID: 15281
	public float correctionSpringForce;

	// Token: 0x04003BB2 RID: 15282
	public float correctionSpringDamping;

	// Token: 0x04003BB3 RID: 15283
	private Vector3[] worldAnchors;

	// Token: 0x04003BB4 RID: 15284
	private VacuumBreather.PidQuaternionController pidController;

	// Token: 0x04003BB5 RID: 15285
	[ServerVar]
	public static bool generate_paths = true;

	// Token: 0x04003BB6 RID: 15286
	[ServerVar]
	public static bool do_shore_drift = true;

	// Token: 0x04003BB7 RID: 15287
	public static int secondsUntilShoreDrift = 7200;

	// Token: 0x04003BB8 RID: 15288
	public static int secondsBetweenShoreDrift = 120;

	// Token: 0x04003BB9 RID: 15289
	[ServerVar]
	[Help("Shore drift speed in metres per second")]
	public static float drift_speed = 1f;

	// Token: 0x04003BBA RID: 15290
	[ServerVar]
	public static bool debug_eject_ai = false;

	// Token: 0x04003BBB RID: 15291
	private float driftDelayedUntil;

	// Token: 0x04003BBC RID: 15292
	[NonSerialized]
	public float gasPedal;

	// Token: 0x04003BBD RID: 15293
	[NonSerialized]
	public float steering;

	// Token: 0x04003BBE RID: 15294
	private TimeSince shoreDriftTimer;

	// Token: 0x04003BBF RID: 15295
	private string lastDriftCheckStatus = "Never checked";

	// Token: 0x02000954 RID: 2388
	public enum CorrectionForceMode
	{
		// Token: 0x04003BC1 RID: 15297
		Force,
		// Token: 0x04003BC2 RID: 15298
		Acceleration = 5
	}
}
