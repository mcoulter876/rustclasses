using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Rust;
using Rust.Ai;
using Rust.Assertions;
using Rust.Safety;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000539 RID: 1337
public class BoatAI : global::BaseEntity
{
	// Token: 0x06003D5E RID: 15710 RVA: 0x00176558 File Offset: 0x00174758
	private void FillRaycastCommands(NativeArray<RaycastCommand> allRaycasts)
	{
		Vector3 position = this._boat.transform.position;
		QueryParameters queryParameters = new QueryParameters(1218781441, false, QueryTriggerInteraction.UseGlobal, false);
		for (int i = 0; i < global::BoatAI._contextMap.Count; i++)
		{
			Vector3 direction = global::BoatAI._contextMap[i];
			allRaycasts[i] = new RaycastCommand(position, direction, queryParameters, this._awarenessDistance);
		}
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x001765BC File Offset: 0x001747BC
	private void ProcessHits(NativeArray<RaycastHit> hits, in global::BoatAI.FeelerResult[] results, int rayCount)
	{
		Rust.Assertions.Assert.That(results.Length == rayCount, "Assertion failed");
		this._closestObstacle = null;
		for (int i = 0; i < rayCount; i++)
		{
			int num = i * 8;
			RaycastHit? hit = null;
			for (int j = 0; j < 8; j++)
			{
				RaycastHit raycastHit = hits[num + j];
				if (!(raycastHit.collider == null) && (!raycastHit.collider.IsOnLayer(Rust.Layer.Trigger) || raycastHit.collider.CompareTag("BoatAIAvoid")))
				{
					global::BaseEntity entity = raycastHit.GetEntity();
					if (!(entity == this) && !(raycastHit.collider.transform.root == this._boat.transform) && (!Rust.Safety.Check.EntityValid(entity) || !Rust.Safety.Check.EntityIsClient(entity)) && (hit == null || raycastHit.distance < hit.Value.distance))
					{
						hit = new RaycastHit?(raycastHit);
					}
				}
			}
			results[i] = new global::BoatAI.FeelerResult
			{
				direction = global::BoatAI._contextMap[i],
				hit = hit
			};
			if (hit != null && (this._closestObstacle == null || hit.Value.distance < this._closestObstacle.Value))
			{
				this._closestObstacle = new float?(hit.Value.distance);
			}
		}
	}

	// Token: 0x06003D60 RID: 15712 RVA: 0x00176744 File Offset: 0x00174944
	private void AvoidObstacles(global::BoatAI.Context ctx)
	{
		using (TimeWarning.New("BoatAI.AvoidObstacles", 0))
		{
			if (this.timeSinceAvoidanceUpdate >= global::BoatAI.avoidance_update_interval + UnityEngine.Random.Range(-0.1f, 0.1f))
			{
				this.timeSinceAvoidanceUpdate = 0f;
				this._closestObstacle = null;
				int count = global::BoatAI._contextMap.Count;
				if (this.feelers == null || this.feelers.Length != count)
				{
					this.feelers = new global::BoatAI.FeelerResult[count];
				}
				using (NativeArray<RaycastCommand> nativeArray = new NativeArray<RaycastCommand>(count, Allocator.TempJob, NativeArrayOptions.ClearMemory))
				{
					this.FillRaycastCommands(nativeArray);
					using (NativeArray<RaycastHit> hits = new NativeArray<RaycastHit>(count * 8, Allocator.TempJob, NativeArrayOptions.ClearMemory))
					{
						global::GamePhysics.TraceRaysUnordered(nativeArray, hits, 8, false, default(ReadOnlySpan<global::BaseEntity>));
						this.ProcessHits(hits, this.feelers, count);
					}
				}
			}
			foreach (global::BoatAI.FeelerResult feelerResult in this.feelers)
			{
				if (feelerResult.hit != null)
				{
					float strength = Mathf.Clamp01(1f - feelerResult.hit.Value.distance / this._awarenessDistance);
					this.AddContextDanger(ctx, feelerResult.direction, strength, 0);
				}
			}
		}
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x001768EC File Offset: 0x00174AEC
	public void MoveTo(Vector3 pos, float stopRadius = 80f, Action onArrived = null)
	{
		this.SetMoveCommand(new global::PointTarget(pos, stopRadius));
	}

	// Token: 0x06003D62 RID: 15714 RVA: 0x001768FC File Offset: 0x00174AFC
	public void MoveTo(Transform t, float stopRadius = 3f)
	{
		this.SetMoveCommand(new global::TransformTarget(t, stopRadius));
	}

	// Token: 0x06003D63 RID: 15715 RVA: 0x0017690C File Offset: 0x00174B0C
	private void SetMoveCommand(global::IAITarget t)
	{
		this.ActiveTarget = t;
		this.EnableScientistBrains();
		this.RefreshSleeping();
		global::PlayerTarget playerTarget = t as global::PlayerTarget;
		if (playerTarget != null)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log("Found target - " + playerTarget.Player.displayName);
			}
			this.GiveMountedWeaponsExtraTarget(playerTarget.Player);
			if (playerTarget.StayClose && UnityEngine.Random.value >= 0.8f)
			{
				this.SwitchState(this._ramState);
				return;
			}
		}
		this.SwitchState(this._seekState);
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x00176998 File Offset: 0x00174B98
	private bool HasValidPursuit()
	{
		return this.ActiveTarget != null && this.ActiveTarget.IsValid(this);
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x001769B0 File Offset: 0x00174BB0
	public void SetProtectionArea(Vector3 center, float radius)
	{
		this.ProtectionCenter = center;
		this.ProtectionRadius = radius;
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x06003D66 RID: 15718 RVA: 0x001769C0 File Offset: 0x00174BC0
	public bool HasProtectionArea
	{
		get
		{
			return this.ProtectionRadius > 0f;
		}
	}

	// Token: 0x06003D67 RID: 15719 RVA: 0x001769D0 File Offset: 0x00174BD0
	private void ClearCurrentTarget()
	{
		if (global::BoatAI.PRINT_DEBUGS)
		{
			Debug.Log("attempt to release target");
		}
		if (this.ActiveTarget != null)
		{
			global::PlayerTarget playerTarget = this.ActiveTarget as global::PlayerTarget;
			if (playerTarget != null)
			{
				global::BoatAICoordination.ReleaseClaim(this, playerTarget.Player);
			}
		}
		this._timeSinceSleepy = 0f;
		this.ActiveTarget = null;
		this.DisableScientistBrains();
		this.GiveMountedWeaponsExtraTarget(null);
	}

	// Token: 0x06003D68 RID: 15720 RVA: 0x00176A38 File Offset: 0x00174C38
	private void ResetContext(global::BoatAI.Context ctx)
	{
		for (int i = 0; i < ctx.InterestMap.Length; i++)
		{
			ctx.InterestMap[i] = 0f;
			ctx.DangerMap[i] = 0f;
		}
	}

	// Token: 0x06003D69 RID: 15721 RVA: 0x00176A74 File Offset: 0x00174C74
	private void InitialiseContextMaps()
	{
		if (global::BoatAI._contextMap.Count != 8)
		{
			global::BoatAI._contextMap.Clear();
			float num = 45f;
			for (int i = 0; i < 8; i++)
			{
				Vector3 item = Quaternion.AngleAxis((float)i * num, Vector3.up) * Vector3.forward;
				global::BoatAI._contextMap.Add(item);
			}
		}
		this._bufferContext = new global::BoatAI.Context(8);
	}

	// Token: 0x06003D6A RID: 15722 RVA: 0x00176ADC File Offset: 0x00174CDC
	private int GetContextIndex(Vector3 worldDirection)
	{
		Vector3 normalized = worldDirection.normalized;
		normalized.y = 0f;
		int result = 0;
		float num = float.NegativeInfinity;
		for (int i = 0; i < global::BoatAI._contextMap.Count; i++)
		{
			float num2 = Vector3.Dot(normalized, global::BoatAI._contextMap[i]);
			if (num2 > num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x00176B38 File Offset: 0x00174D38
	private void BlurContext(global::BoatAI.Context ctx, int iterations = 1)
	{
		int num = ctx.InterestMap.Length;
		BufferList<float> bufferList = Facepunch.Pool.Get<BufferList<float>>();
		BufferList<float> bufferList2 = Facepunch.Pool.Get<BufferList<float>>();
		bufferList.Clear();
		bufferList2.Clear();
		for (int i = 0; i < num; i++)
		{
			bufferList.Add(0f);
			bufferList2.Add(0f);
		}
		for (int j = 0; j < iterations; j++)
		{
			for (int k = 0; k < num; k++)
			{
				int num2 = (k - 1 + num) % num;
				int num3 = (k + 1) % num;
				bufferList[k] = (ctx.InterestMap[num2] + ctx.InterestMap[k] + ctx.InterestMap[num3]) / 3f;
				bufferList2[k] = (ctx.DangerMap[num2] + ctx.DangerMap[k] + ctx.DangerMap[num3]) / 3f;
			}
			for (int l = 0; l < num; l++)
			{
				ctx.InterestMap[l] = bufferList[l];
				ctx.DangerMap[l] = bufferList2[l];
			}
		}
		Facepunch.Pool.FreeUnmanaged<float>(ref bufferList);
		Facepunch.Pool.FreeUnmanaged<float>(ref bufferList2);
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x00176C58 File Offset: 0x00174E58
	private Vector3 GetContextDirection(int index)
	{
		return global::BoatAI._contextMap[index];
	}

	// Token: 0x06003D6D RID: 15725 RVA: 0x00176C68 File Offset: 0x00174E68
	private Vector3 GetBestContextDirection()
	{
		Vector3 result;
		using (TimeWarning.New("BoatAI.Context.GetBestContextDirection", 0))
		{
			if (global::BoatAI._contextMap.Count == 0)
			{
				result = base.transform.forward;
			}
			else
			{
				this.BlurContext(this._bufferContext, 1);
				int num = -1;
				float num2 = float.MinValue;
				for (int i = 0; i < this._bufferContext.InterestMap.Length; i++)
				{
					float num3 = this._bufferContext.InterestMap[i];
					float num4 = this._bufferContext.DangerMap[i];
					float num5 = num3 - num4;
					if ((double)num5 > (double)num2 + 0.05)
					{
						num2 = num5;
						num = i;
					}
				}
				if (num == -1 || num2 <= 0.01f)
				{
					result = Vector3.zero;
				}
				else
				{
					int lastBestIndex = this._lastBestIndex;
					this._lastBestIndex = num;
					result = global::BoatAI._contextMap[num];
				}
			}
		}
		return result;
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x00176D54 File Offset: 0x00174F54
	private void AddContextInterest(global::BoatAI.Context context, Vector3 worldDirection, float strength, int spread = 1)
	{
		int contextIndex = this.GetContextIndex(worldDirection);
		for (int i = -spread; i <= spread; i++)
		{
			int num = (contextIndex + i + context.InterestMap.Length) % context.InterestMap.Length;
			if (num >= 0 && num < context.InterestMap.Length)
			{
				float num2 = 1f - (float)Mathf.Abs(i) / (float)(spread + 1);
				float num3 = strength * num2;
				context.InterestMap[num] += num3;
			}
		}
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x00176DC8 File Offset: 0x00174FC8
	private void AddContextDanger(global::BoatAI.Context context, Vector3 worldDirection, float strength, int spread = 1)
	{
		int contextIndex = this.GetContextIndex(worldDirection);
		for (int i = -spread; i <= spread; i++)
		{
			int num = (contextIndex + i + context.DangerMap.Length) % context.DangerMap.Length;
			if (num >= 0 && num < context.DangerMap.Length)
			{
				float num2 = 1f - (float)Mathf.Abs(i) / (float)(spread + 1);
				float num3 = strength * num2;
				context.DangerMap[num] += num3;
			}
		}
	}

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x06003D70 RID: 15728 RVA: 0x00176E3C File Offset: 0x0017503C
	// (set) Token: 0x06003D71 RID: 15729 RVA: 0x00176E44 File Offset: 0x00175044
	[global::Sync(Autosave = true)]
	private NetworkableId BoatID
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_BoatID;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<NetworkableId>(this.__sync_BoatID, value))
			{
				return;
			}
			this.__sync_BoatID = value;
			byte nameID = this.__GetWeaverID("BoatID");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x06003D72 RID: 15730 RVA: 0x00176E88 File Offset: 0x00175088
	// (set) Token: 0x06003D73 RID: 15731 RVA: 0x00176E90 File Offset: 0x00175090
	[global::Sync(Autosave = true)]
	private int LoadModeSync
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_LoadModeSync;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_LoadModeSync, value))
			{
				return;
			}
			this.__sync_LoadModeSync = value;
			byte nameID = this.__GetWeaverID("LoadModeSync");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x06003D74 RID: 15732 RVA: 0x00176ED4 File Offset: 0x001750D4
	// (set) Token: 0x06003D75 RID: 15733 RVA: 0x00176EDC File Offset: 0x001750DC
	public global::BoatAI.AILoadMode LoadMode
	{
		get
		{
			return (global::BoatAI.AILoadMode)this.LoadModeSync;
		}
		set
		{
			this.LoadModeSync = (int)value;
		}
	}

	// Token: 0x06003D76 RID: 15734 RVA: 0x00176EE8 File Offset: 0x001750E8
	private void SetupAI(global::BaseBoat boat)
	{
		if (boat == null)
		{
			return;
		}
		if (this._setupRan)
		{
			return;
		}
		base.Invoke(delegate()
		{
			this.SetupInternal(boat);
		}, 1f);
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x00176F38 File Offset: 0x00175138
	private void SetupInternal(global::BaseBoat boat)
	{
		this._setupRan = true;
		this._boat = boat;
		this.Boat = (boat as global::MotorRowboat);
		this._timeSinceSpawned = 0f;
		this._timeSinceSleepy = global::BoatAI.seconds_until_sleep;
		global::BoatAICoordination.Register(this);
		this.InitialiseContextMaps();
		this.SetupStateCache();
		this._provider = new global::BoatAI.InputProvider(this);
		this._boat.AddAIDriver(this._provider);
		this.BoatID = this._boat.net.ID;
		if (this._debugMoveTo)
		{
			this._autoPursue = false;
			this.SetMoveCommand(new global::TransformTarget(this._debugMoveTo, 0.5f));
		}
		base.Invoke(new Action(this.NightCheck), 1f);
		base.InvokeRandomized(new Action(this.NightCheck), 0f, 30f, 0.05f);
		base.InvokeRandomized(new Action(this.TargetCheck), 0f, 5f, 0.1f);
		this.SwitchState(this._idleState);
		this.RefreshSleeping();
	}

	// Token: 0x06003D78 RID: 15736 RVA: 0x0017705C File Offset: 0x0017525C
	private void TargetCheck()
	{
		using (TimeWarning.New("BoatAi.TargetCheck", 0))
		{
			if (this.ActiveTarget != null && !this.ActiveTarget.IsValid(this))
			{
				this.ClearCurrentTarget();
			}
		}
	}

	// Token: 0x06003D79 RID: 15737 RVA: 0x001770B0 File Offset: 0x001752B0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		if (info.forDisk && this.LoadMode == global::BoatAI.AILoadMode.KillAi)
		{
			return;
		}
		base.Save(info);
	}

	// Token: 0x06003D7A RID: 15738 RVA: 0x001770D4 File Offset: 0x001752D4
	public void OnTargetClaimAvailable(global::BasePlayer ply)
	{
		if (Rust.Safety.Check.EntityValid(ply))
		{
			global::PlayerTarget playerTarget = this.ActiveTarget as global::PlayerTarget;
			if (playerTarget != null && ply.userID.Get() == playerTarget.Player.userID.Get())
			{
				this.PursuePlayer(ply, true);
			}
		}
	}

	// Token: 0x06003D7B RID: 15739 RVA: 0x00177120 File Offset: 0x00175320
	public void OnGroupChanged(int groupId)
	{
		this.GroupId = groupId;
	}

	// Token: 0x06003D7C RID: 15740 RVA: 0x0017712C File Offset: 0x0017532C
	public override void ServerInit()
	{
		base.ServerInit();
		if (!this._autoInit)
		{
			return;
		}
		this.SetupAI(this._boat);
	}

	// Token: 0x06003D7D RID: 15741 RVA: 0x0017714C File Offset: 0x0017534C
	public override void OnKilled()
	{
		this.RemoveAI();
		base.OnKilled();
	}

	// Token: 0x06003D7E RID: 15742 RVA: 0x0017715C File Offset: 0x0017535C
	public void SetOilRigManager(global::ScientistBoatOilrigManager manager)
	{
		this._oilrigManager = manager;
	}

	// Token: 0x06003D7F RID: 15743 RVA: 0x00177168 File Offset: 0x00175368
	private void OnAttached()
	{
		if (this._autoFillWithScientists)
		{
			base.StartCoroutine(this.SpawnAllScientists());
		}
	}

	// Token: 0x06003D80 RID: 15744 RVA: 0x00177180 File Offset: 0x00175380
	private void RefreshSleeping()
	{
		this._isSleeping = (global::BoatAI.allow_sleeping && this.ActiveTarget == null && this._timeSinceSleepy > global::BoatAI.seconds_until_sleep);
		if (this._isSleeping && UnityEngine.Random.Range(0f, 1f) < 0.01f)
		{
			this._isSleeping = false;
			this.SwitchState(this._wanderState);
			this._timeSinceSleepy = 0f;
		}
	}

	// Token: 0x06003D81 RID: 15745 RVA: 0x001771F8 File Offset: 0x001753F8
	private void NightCheck()
	{
		bool flag = TOD_Sky.Instance != null && (TOD_Sky.Instance.Cycle.Hour > 19f || TOD_Sky.Instance.Cycle.Hour < 8f);
		if (this._boat.HasFlag(global::BaseEntity.Flags.Reserved5) != flag)
		{
			this._boat.SetFlag(global::BaseEntity.Flags.Reserved5, flag, false, true);
		}
	}

	// Token: 0x06003D82 RID: 15746 RVA: 0x0017726C File Offset: 0x0017546C
	private void RemoveAI()
	{
		if (this._boat == null)
		{
			return;
		}
		this.StopEngine(this.Boat);
		this.LoadMode = global::BoatAI.AILoadMode.KillAi;
		if (this.ActiveTarget != null)
		{
			this.ClearCurrentTarget();
		}
		this.ExitState();
		this._boat.RemoveAIDriver(false);
		global::BoatAICoordination.Unregister(this);
		if (this.InGroup)
		{
			global::BoatAICoordination.RemoveFromGroup(this, this.GroupId);
		}
		if (this._oilrigManager != null)
		{
			this._oilrigManager.AIDestroyed(this._boat as global::RHIB);
		}
		this.Boat = null;
	}

	// Token: 0x06003D83 RID: 15747 RVA: 0x00177300 File Offset: 0x00175500
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		global::BaseBoat baseBoat = global::BaseNetworkable.serverEntities.Find(this.BoatID) as global::BaseBoat;
		if (baseBoat != null)
		{
			if (this.LoadMode == global::BoatAI.AILoadMode.LoadAi)
			{
				this.SetupAI(baseBoat);
			}
			if (this.LoadMode == global::BoatAI.AILoadMode.KillAi)
			{
				this.KillAllRemainingScientists(true);
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			if (this.LoadMode == global::BoatAI.AILoadMode.KillBoat)
			{
				global::RHIB rhib = baseBoat as global::RHIB;
				if (rhib != null)
				{
					rhib.AdminKillNoLoot(false);
				}
				else
				{
					baseBoat.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				this.KillAllRemainingScientists(true);
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06003D84 RID: 15748 RVA: 0x0017738C File Offset: 0x0017558C
	public void OnAdd(global::BaseVehicle vehicle)
	{
		this.SetupAI(vehicle as global::BaseBoat);
	}

	// Token: 0x06003D85 RID: 15749 RVA: 0x0017739C File Offset: 0x0017559C
	public void OnTick(global::BaseVehicle vehicle, float delta, ref float steering, ref float gasPedal)
	{
		if (this._boat == null)
		{
			return;
		}
		using (TimeWarning.New("BoatAI.OnTick", 0))
		{
			if (this.IsScientistDriverDead())
			{
				this.RemoveAI();
			}
			else
			{
				gasPedal = 0f;
				if (this._timeSinceSpawned >= 5f)
				{
					if ((this._isSleeping || !global::BaseNetworkable.HasCloseConnections(base.transform.position, global::BoatAI.enable_mount_sync_distance)) && !this.HasValidPursuit())
					{
						this._boat.DisableMountedSyncForAllSeats();
					}
					else
					{
						this._boat.EnableMountedSyncForAllSeats();
						if (ConVar.AI.move)
						{
							this.ResetContext(this._bufferContext);
							this.RunGlobalMethods();
							if (!this.Boat.IsOn())
							{
								this.StartEngine(this.Boat);
							}
							using (TimeWarning.New("BoatAI.OnTick.CurrentState.Update", 0))
							{
								global::BoatAI.BoatState currentState = this._currentState;
								if (currentState != null)
								{
									currentState.Update(this._bufferContext, this, delta);
								}
								Vector3 bestContextDirection = this.GetBestContextDirection();
								Vector3 targetPosition = this._boat.transform.position + bestContextDirection.normalized * 10f;
								float steerToTarget = this.GetSteerToTarget(targetPosition);
								steering = steerToTarget;
								float num = Vector3.Dot(this._boat.transform.forward, bestContextDirection.normalized);
								float magnitude = bestContextDirection.magnitude;
								if (this._driveLockTimer <= 0f)
								{
									if (this._driveDirection == 1 && num < -0.4f)
									{
										this._driveDirection = -1;
										this._driveLockTimer = 0.4f;
									}
									else if (this._driveDirection == -1 && num > -0.15f)
									{
										this._driveDirection = 1;
										this._driveLockTimer = 0.4f;
									}
								}
								else
								{
									this._driveLockTimer -= delta;
								}
								if (bestContextDirection == Vector3.zero)
								{
									gasPedal = 0f;
								}
								else
								{
									float value = magnitude * (float)this._driveDirection;
									gasPedal = Mathf.Clamp(value, -global::BoatAI.max_speed_percentage, global::BoatAI.max_speed_percentage);
								}
								if (this._driveDirection < 0)
								{
									steering *= -1f;
								}
								if (this.ActiveTarget != null && Vector3Ex.Distance2D(this._boat.transform.position, this.ActiveTarget.Position.Value) < 5f)
								{
									gasPedal = 0f;
								}
								if (global::BoatAI.DRAW_DEBUGS)
								{
									Vector3 pos = base.transform.position + Vector3.up * 5f;
									global::BoatAI.BoatState currentState2 = this._currentState;
									UnityEngine.DDraw.BroadcastText(pos, ((currentState2 != null) ? currentState2.GetStateName() : null) ?? "No State", Color.white, 0.05f, true, true);
									UnityEngine.DDraw.BroadcastText(base.transform.position + Vector3.up * 3.5f, string.Format("Speed {0}", gasPedal), Color.white, 0.05f, true, true);
									UnityEngine.DDraw.BroadcastText(base.transform.position + Vector3.up * 0f, string.Format("GROUP {0}", this.GroupId), Color.white, 0.05f, true, true);
									UnityEngine.DDraw.BroadcastLine(this._boat.transform.position, this._boat.transform.position + bestContextDirection, Color.green, 0.05f, false, false);
									UnityEngine.DDraw.BroadcastSphere(this._boat.transform.position + bestContextDirection, 0.5f, Color.green, 0.05f, false, false);
									if (this.ActiveTarget != null && this.ActiveTarget.IsValid(this))
									{
										Vector3 normalized = (this.ActiveTarget.Position.Value - this._boat.transform.position).normalized;
										normalized.y = 0f;
										UnityEngine.DDraw.BroadcastLine(this._boat.transform.position, this._boat.transform.position + normalized * 10f, Color.magenta, 0.05f, false, false);
										UnityEngine.DDraw.BroadcastLine(this._boat.transform.position, this.ActiveTarget.Position.Value, Color.white, 0.05f, false, true);
									}
									if (this.ActiveTarget != null && this.ActiveTarget.IsValid(this) && this.ActiveTarget.Position != null)
									{
										global::PlayerTarget playerTarget = this.ActiveTarget as global::PlayerTarget;
										if (playerTarget != null)
										{
											UnityEngine.DDraw.BroadcastText(base.transform.position + Vector3.up * 2f, string.Format("STAY CLOSE {0}", playerTarget.StayClose), Color.white, 0.05f, true, true);
										}
										UnityEngine.DDraw.BroadcastSphere(this.ActiveTarget.Position.Value, 0.5f, Color.magenta, 0.05f, false, false);
									}
									UnityEngine.DDraw.BroadcastLine(this._boat.transform.position, this._boat.transform.position + bestContextDirection * 5f, Color.magenta, 0.05f, false, false);
									UnityEngine.DDraw.BroadcastSphere(this._boat.transform.position + bestContextDirection * 5f, 0.5f, Color.magenta, 0.05f, false, false);
									for (int i = 0; i < global::BoatAI._contextMap.Count; i++)
									{
										float num2 = this._bufferContext.DangerMap[i];
										float num3 = this._bufferContext.InterestMap[i];
										UnityEngine.DDraw.BroadcastText(this._boat.transform.position + global::BoatAI._contextMap[i] * 5f, string.Format("INDEX {0}, Dgr {1}, Int {2}", i, num2.ToString("F2"), num3.ToString("F2")), Color.black, 0.05f, false, false);
									}
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06003D86 RID: 15750 RVA: 0x00177A1C File Offset: 0x00175C1C
	public void OnRemove(global::BaseVehicle vehicle)
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003D87 RID: 15751 RVA: 0x00177A28 File Offset: 0x00175C28
	private void RunGlobalMethods()
	{
		using (TimeWarning.New("BoatAI.GlobalMethods", 0))
		{
			this.EnsureHasFuel();
			this.Boat.DriverHeartbeat();
			this.AvoidObstacles(this._bufferContext);
			this.RunThink();
		}
	}

	// Token: 0x06003D88 RID: 15752 RVA: 0x00177A80 File Offset: 0x00175C80
	private void RunThink()
	{
		if (this._timeSinceThought < this._thinkTime)
		{
			return;
		}
		using (TimeWarning.New("BoatAI.RunThink", 0))
		{
			this._timeSinceThought = 0f;
			if (this._autoPursue && (!this.HasValidPursuit() || !(this.ActiveTarget is global::PlayerTarget)))
			{
				global::BasePlayer basePlayer = this.FindClosestPlayerTarget();
				if (basePlayer != null)
				{
					this.PursuePlayer(basePlayer, true);
				}
			}
		}
	}

	// Token: 0x06003D89 RID: 15753 RVA: 0x00177B10 File Offset: 0x00175D10
	private void EnsureHasFuel()
	{
		global::IFuelSystem fuelSystem = this.Boat.GetFuelSystem();
		int fuelAmount = fuelSystem.GetFuelAmount();
		if (fuelAmount < 50)
		{
			int amount = 50 - fuelAmount;
			fuelSystem.AddFuel(amount);
		}
	}

	// Token: 0x06003D8A RID: 15754 RVA: 0x00177B44 File Offset: 0x00175D44
	private void PursuePlayer(global::BasePlayer ply, bool applyToGroup = true)
	{
		if (ply == null)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning(base.name + ": PursuePlayer called with null player");
			}
			return;
		}
		if (this._boat == null)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning(base.name + ": PursuePlayer called before Setup() � _boat is null");
			}
			return;
		}
		if (this._seekState == null)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning(base.name + ": PursuePlayer called before SetupStateCache()");
			}
			return;
		}
		if (!this.IsPlayerTargetValid(ply))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log("Player isnt valid");
			}
			return;
		}
		if (!this.IsPlayerInRange(ply, this._searchRange))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log("Player isnt in range");
			}
			return;
		}
		global::PlayerTarget playerTarget = this.ActiveTarget as global::PlayerTarget;
		if (playerTarget != null)
		{
			global::BoatAICoordination.ReleaseClaim(this, playerTarget.Player);
		}
		bool stayClose = global::BoatAICoordination.TryClaimTarget(this, ply);
		global::PlayerTarget moveCommand = new global::PlayerTarget(ply, UnityEngine.Time.time, this._boat.transform)
		{
			StayClose = stayClose
		};
		this.SetMoveCommand(moveCommand);
		this.PursuitTargetAcquireTime = UnityEngine.Time.time;
		if (this.InGroup && applyToGroup)
		{
			ListHashSet<global::BoatAI> groupMembers = global::BoatAICoordination.GetGroupMembers(this.GroupId);
			if (groupMembers == null)
			{
				return;
			}
			foreach (global::BoatAI boatAI in groupMembers)
			{
				if (!(boatAI == null) && !(boatAI == this))
				{
					boatAI.PursuePlayer(ply, false);
				}
			}
		}
	}

	// Token: 0x06003D8B RID: 15755 RVA: 0x00177CCC File Offset: 0x00175ECC
	private global::BasePlayer FindClosestPlayerTarget()
	{
		global::BasePlayer result;
		using (TimeWarning.New("BoatAI.FindTarget", 0))
		{
			using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
			{
				global::BaseEntity.Query.Server.GetPlayersInSphere(this._boat.transform.position, this._searchRange, pooledList, global::BaseEntity.Query.DistanceCheckType.OnlyCenter, false);
				global::BasePlayer basePlayer = null;
				float num = float.MaxValue;
				foreach (global::BasePlayer basePlayer2 in pooledList)
				{
					if (this.IsPlayerTargetValid(basePlayer2) && this.IsPlayerInRange(basePlayer2, this._searchRange) && !global::BoatAICoordination.IsTargetClaimedByAnotherGroup(this, basePlayer2))
					{
						float num2 = Vector3.SqrMagnitude(basePlayer2.transform.position - this._boat.transform.position);
						if (num2 < num)
						{
							num = num2;
							basePlayer = basePlayer2;
						}
					}
				}
				result = basePlayer;
			}
		}
		return result;
	}

	// Token: 0x06003D8C RID: 15756 RVA: 0x00177DDC File Offset: 0x00175FDC
	private void BoatAttacked(global::HitInfo info)
	{
		if (info.InitiatorPlayer != null)
		{
			global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
			if (!this.IsPlayerTargetValid(initiatorPlayer))
			{
				return;
			}
			if (!this.HasLineOfSightToPlayer(initiatorPlayer))
			{
				return;
			}
			this.PursuePlayer(info.InitiatorPlayer, true);
		}
	}

	// Token: 0x06003D8D RID: 15757 RVA: 0x00177E20 File Offset: 0x00176020
	private void BoatDied()
	{
		if (this._hasSpawnedScientists)
		{
			this.KillAllRemainingScientists();
		}
	}

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x06003D8E RID: 15758 RVA: 0x00177E30 File Offset: 0x00176030
	public float SearchRange
	{
		get
		{
			return this._searchRange;
		}
	}

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x06003D8F RID: 15759 RVA: 0x00177E38 File Offset: 0x00176038
	// (set) Token: 0x06003D90 RID: 15760 RVA: 0x00177E40 File Offset: 0x00176040
	public global::MotorRowboat Boat { get; private set; }

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x06003D91 RID: 15761 RVA: 0x00177E4C File Offset: 0x0017604C
	// (set) Token: 0x06003D92 RID: 15762 RVA: 0x00177E54 File Offset: 0x00176054
	public float PursuitTargetAcquireTime { get; set; }

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x06003D93 RID: 15763 RVA: 0x00177E60 File Offset: 0x00176060
	public bool InGroup
	{
		get
		{
			return this.GroupId != -1;
		}
	}

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06003D94 RID: 15764 RVA: 0x00177E70 File Offset: 0x00176070
	// (set) Token: 0x06003D95 RID: 15765 RVA: 0x00177E78 File Offset: 0x00176078
	[global::Sync(Autosave = true)]
	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_GroupId;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_GroupId, value))
			{
				return;
			}
			this.__sync_GroupId = value;
			byte nameID = this.__GetWeaverID("GroupId");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x06003D96 RID: 15766 RVA: 0x00177EBC File Offset: 0x001760BC
	private IEnumerator SpawnAllScientists()
	{
		yield return new WaitForSeconds(1f);
		int num = 0;
		for (int i = 0; i < this._boat.mountPoints.Count; i++)
		{
			global::BaseMountable mountable = this._boat.mountPoints[i].mountable;
			if (mountable is global::RHIBDriver || mountable is global::MountedWeaponSeat)
			{
				this.SpawnScientist(mountable);
			}
			else
			{
				if (num <= 0)
				{
					this.SpawnScientist(mountable);
				}
				else if (UnityEngine.Random.value <= 0.5f)
				{
					this.SpawnScientist(mountable);
				}
				num++;
			}
		}
		yield return new WaitForEndOfFrame();
		this.CacheImportantScientists();
		this._hasSpawnedScientists = true;
		this.DisableScientistBrains();
		this._mountedWeaponControllers = new List<global::AiMountedWeaponController>();
		this._mountedWeaponControllers = (from seat in this._turretNpcs.Values
		select seat.MountedWeaponGameObject.GetComponent<global::AiMountedWeaponController>() into controller
		where controller != null
		select controller).ToList<global::AiMountedWeaponController>();
		yield break;
	}

	// Token: 0x06003D97 RID: 15767 RVA: 0x00177ECC File Offset: 0x001760CC
	public void GiveMountedWeaponsExtraTarget(global::BasePlayer ply)
	{
		if (this._mountedWeaponControllers == null)
		{
			return;
		}
		foreach (global::AiMountedWeaponController aiMountedWeaponController in this._mountedWeaponControllers)
		{
			aiMountedWeaponController.SetExtraTarget(ply);
		}
	}

	// Token: 0x06003D98 RID: 15768 RVA: 0x00177F28 File Offset: 0x00176128
	public bool IsScientistDriverDead()
	{
		return this._hasSpawnedScientists && (this._driverNpc == null || (this._driverNpc != null && !this._driverNpc.IsAlive()));
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x00177F64 File Offset: 0x00176164
	private void CacheImportantScientists()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this._boat.allMountPoints)
		{
			global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
			if (mountPointInfo.mountable is global::RHIBDriver)
			{
				mounted.inventory.containerBelt.Clear();
				mounted.inventory.containerMain.Clear();
				this._driverNpc = (mounted as global::HumanNPC);
			}
			if (mountPointInfo.mountable is global::MountedWeaponSeat)
			{
				mounted.inventory.containerBelt.Clear();
				mounted.inventory.containerMain.Clear();
				this._turretNpcs.Add(mounted as global::HumanNPC, mountPointInfo.mountable as global::MountedWeaponSeat);
			}
		}
	}

	// Token: 0x06003D9A RID: 15770 RVA: 0x0017804C File Offset: 0x0017624C
	private void KillAllRemainingScientists()
	{
		this.KillAllRemainingScientists(false);
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x00178058 File Offset: 0x00176258
	private void KillAllRemainingScientists(bool skipLoot = false)
	{
		if (this._hasSpawnedScientists && !this._hasKilledScientists)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this._boat.mountPoints)
			{
				global::HumanNPC humanNPC = mountPointInfo.mountable.GetMounted() as global::HumanNPC;
				if (humanNPC != null && !humanNPC.IsDestroyed)
				{
					if (skipLoot)
					{
						humanNPC.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					else
					{
						humanNPC.Die(null);
					}
				}
			}
		}
		this._hasKilledScientists = true;
	}

	// Token: 0x06003D9C RID: 15772 RVA: 0x001780F0 File Offset: 0x001762F0
	private void SpawnScientist(global::BaseMountable mountable)
	{
		global::HumanNPC humanNPC;
		if (this._scientistPrefab.GetEntity().Is(out humanNPC))
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this._scientistPrefab.resourcePath, this._boat.mountAnchor.position, Quaternion.identity, true);
			baseEntity.Spawn();
			global::HumanNPC humanNPC2 = baseEntity as global::HumanNPC;
			mountable.AttemptMount(humanNPC2, false);
			if (humanNPC2.Brain != null && humanNPC2.Brain.Senses != null)
			{
				humanNPC2.Brain.Senses.ignoreTutorialPlayers = true;
			}
		}
	}

	// Token: 0x06003D9D RID: 15773 RVA: 0x0017817C File Offset: 0x0017637C
	private void EnableScientistBrains()
	{
		for (int i = 0; i < this._boat.mountPoints.Count; i++)
		{
			global::BaseMountable mountable = this._boat.mountPoints[i].mountable;
			if (mountable == null)
			{
				Debug.LogError("Mountable was null, skipping enabling boat scientist brain");
			}
			else
			{
				global::BasePlayer mounted = mountable.GetMounted();
				if (mounted != null)
				{
					global::HumanNPC humanNPC = mounted as global::HumanNPC;
					if (humanNPC != null && humanNPC != null)
					{
						humanNPC.Brain.SetThinkMode(global::AIThinkMode.Interval);
					}
				}
			}
		}
	}

	// Token: 0x06003D9E RID: 15774 RVA: 0x00178200 File Offset: 0x00176400
	private void DisableScientistBrains()
	{
		for (int i = 0; i < this._boat.mountPoints.Count; i++)
		{
			global::BasePlayer mounted = this._boat.mountPoints[i].mountable.GetMounted();
			if (mounted != null)
			{
				global::HumanNPC humanNPC = mounted as global::HumanNPC;
				if (humanNPC != null && humanNPC != null)
				{
					humanNPC.Brain.SetThinkMode(global::AIThinkMode.None);
				}
			}
		}
	}

	// Token: 0x06003D9F RID: 15775 RVA: 0x0017826C File Offset: 0x0017646C
	private void SwitchState(global::BoatAI.BoatState newState)
	{
		global::BoatAI.BoatState currentState = this._currentState;
		if (currentState != null)
		{
			currentState.Exit(this);
		}
		if (newState == null)
		{
			return;
		}
		this._currentState = newState;
		this._currentState.Enter(this);
	}

	// Token: 0x06003DA0 RID: 15776 RVA: 0x00178298 File Offset: 0x00176498
	private void ExitState()
	{
		if (this._currentState == null)
		{
			return;
		}
		this._currentState.Exit(this);
		this._currentState = null;
	}

	// Token: 0x06003DA1 RID: 15777 RVA: 0x001782B8 File Offset: 0x001764B8
	private bool IsInState(global::BoatAI.BoatState state)
	{
		return this._currentState == state;
	}

	// Token: 0x06003DA2 RID: 15778 RVA: 0x001782C4 File Offset: 0x001764C4
	private void SetupStateCache()
	{
		if (this._idleState == null)
		{
			this._idleState = new global::BoatAI.IdleState();
		}
		if (this._wanderState == null)
		{
			this._wanderState = new global::BoatAI.WanderState();
		}
		if (this._waitState == null)
		{
			this._waitState = new global::BoatAI.WaitState();
		}
		if (this._seekState == null)
		{
			this._seekState = new global::BoatAI.SeekState();
		}
		if (this._driveByState == null)
		{
			this._driveByState = new global::BoatAI.DriveByState();
		}
		if (this._ramState == null)
		{
			this._ramState = new global::BoatAI.RamState();
		}
		if (this._orbitState == null)
		{
			this._orbitState = new global::BoatAI.OrbitState();
		}
	}

	// Token: 0x06003DA3 RID: 15779 RVA: 0x00178358 File Offset: 0x00176558
	private float GetSteerToTarget(Vector3 targetPosition)
	{
		Vector3 vector = this._boat.transform.InverseTransformPoint(targetPosition);
		float num = Mathf.Clamp(-vector.x, -1f, 1f);
		if (vector.z < 0f)
		{
			num = ((num >= 0f) ? 1f : -1f);
		}
		return Mathf.Clamp(num, -1f, 1f);
	}

	// Token: 0x06003DA4 RID: 15780 RVA: 0x001783C0 File Offset: 0x001765C0
	private void MaintainGroupCohesion(global::BoatAI.Context ctx)
	{
		if (!this.InGroup)
		{
			return;
		}
		ListHashSet<global::BoatAI> groupMembers = global::BoatAICoordination.GetGroupMembers(this.GroupId);
		if (groupMembers == null || groupMembers.Count <= 1)
		{
			return;
		}
		Vector3 vector = Vector3.zero;
		int num = 0;
		foreach (global::BoatAI boatAI in groupMembers.Values)
		{
			if (!(boatAI == null) && !(boatAI == this))
			{
				vector += boatAI.transform.position;
				num++;
			}
		}
		if (num == 0)
		{
			return;
		}
		vector /= (float)num;
		if (Vector3Ex.Distance2D(base.transform.position, vector) > 30f)
		{
			Vector3 normalized = (vector - base.transform.position).normalized;
			normalized.y = 0f;
			this.AddContextInterest(ctx, normalized, 0.25f, 1);
		}
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x001784C0 File Offset: 0x001766C0
	private void StartEngine(global::MotorRowboat boat)
	{
		if (!boat.EngineOn())
		{
			boat.EngineToggle(true);
		}
	}

	// Token: 0x06003DA6 RID: 15782 RVA: 0x001784D4 File Offset: 0x001766D4
	private void StopEngine(global::MotorRowboat boat)
	{
		if (boat == null)
		{
			return;
		}
		if (boat.EngineOn())
		{
			boat.EngineToggle(false);
		}
	}

	// Token: 0x06003DA7 RID: 15783 RVA: 0x001784F0 File Offset: 0x001766F0
	public bool IsPlayerTargetValid(global::BasePlayer ply)
	{
		if (ply == null)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning("[BoatAI] Invalid target: player was null");
			}
			return false;
		}
		if (ply.isClient)
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning(string.Format("[BoatAI] Invalid target: {0} is client-side", ply));
			}
			return false;
		}
		if (Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(ply))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning("[BoatAI] Invalid target: " + ply.displayName + " is in ignore list");
			}
			return false;
		}
		if (!Rust.Safety.Check.IsValidAttackTarget(ply))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning("[BoatAI] Invalid target: " + ply.displayName + " not valid attack target");
			}
			return false;
		}
		if (Rust.Safety.Check.SimplyOnTerrainAt(ply.transform.position))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.LogWarning("[BoatAI] Invalid target: " + ply.displayName + " standing on terrain (excluded)");
			}
			return false;
		}
		return true;
	}

	// Token: 0x06003DA8 RID: 15784 RVA: 0x001785CC File Offset: 0x001767CC
	public bool HasLineOfSightToPlayer(global::BasePlayer ply)
	{
		return global::GamePhysics.LineOfSight(this._boat.transform.position, ply.transform.position, 153092352, null);
	}

	// Token: 0x06003DA9 RID: 15785 RVA: 0x001785F4 File Offset: 0x001767F4
	public bool IsPlayerInRange(global::BasePlayer ply, float range)
	{
		return Vector3.SqrMagnitude(ply.transform.position - this._boat.transform.position) <= range * range;
	}

	// Token: 0x06003DAA RID: 15786 RVA: 0x00178624 File Offset: 0x00176824
	public bool IsSameAsActiveTarget(global::BasePlayer ply)
	{
		global::PlayerTarget playerTarget = this.ActiveTarget as global::PlayerTarget;
		return playerTarget != null && playerTarget.Player.userID == ply.userID;
	}

	// Token: 0x06003DAB RID: 15787 RVA: 0x00178660 File Offset: 0x00176860
	public static void SpawnBoatGroup(Vector2 pos, Quaternion rot, HashSet<global::RHIB> ActiveRHIBS = null, bool registerWithDeepSea = false, bool spawnsPT = true)
	{
		using (PooledHashSet<global::RHIB> pooledHashSet = Facepunch.Pool.Get<PooledHashSet<global::RHIB>>())
		{
			Vector3 vector = new Vector3(pos.x, 0f, pos.y);
			Vector3 a = rot * Vector3.forward;
			Vector3 a2 = rot * Vector3.right;
			Vector3[] array = new Vector3[]
			{
				a * 10f,
				-a * 5f - a2 * 7.5f,
				-a * 5f + a2 * 7.5f
			};
			int nextGroupId = global::BoatAICoordination.GetNextGroupId();
			bool flag = false;
			foreach (Vector3 b in array)
			{
				Vector3 a3 = vector;
				a3.y = 0f;
				global::RHIB rhib = global::BoatAI.SpawnEntityAt((spawnsPT && !flag) ? "assets/content/vehicles/boats/ptboat/ptboat.deepsea.prefab" : "assets/content/vehicles/boats/rhib/rhib.deepsea.prefab", a3 + b, rot) as global::RHIB;
				if (rhib != null && ActiveRHIBS != null)
				{
					ActiveRHIBS.Add(rhib);
				}
				if (rhib != null)
				{
					pooledHashSet.Add(rhib);
				}
				global::BoatAICoordination.AddToGroup(rhib.GetComponentInChildren<global::BoatAI>(), nextGroupId);
				global::LootFill component = rhib.GetComponent<global::LootFill>();
				if (component != null)
				{
					component.FillLoot();
				}
				flag = true;
			}
			if (registerWithDeepSea && global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				global::PointEntity<global::DeepSeaManager>.ServerInstance.RegisterRHIBs(pooledHashSet);
			}
		}
	}

	// Token: 0x06003DAC RID: 15788 RVA: 0x00178808 File Offset: 0x00176A08
	private static global::BaseEntity SpawnEntityAt(string prefabPath, Vector3 position, Quaternion rotation)
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefabPath, position, rotation, true);
		if (baseEntity == null)
		{
			return null;
		}
		baseEntity.Spawn();
		baseEntity.UpdateNetworkGroup();
		return baseEntity;
	}

	// Token: 0x06003DAD RID: 15789 RVA: 0x0017883C File Offset: 0x00176A3C
	public static bool FindBoatSpawnPositionInRadius(Vector2 centre, float radius, out Vector2 position)
	{
		position = default(Vector2);
		int layerMask = 1218652417;
		int i = 0;
		float f = UnityEngine.Random.Range(0f, 6.2831855f);
		while (i < 10)
		{
			Vector2 vector = centre + new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * radius;
			if (!global::GamePhysics.CheckSphere(new Vector3(vector.x, 0f, vector.y), 4f, layerMask, QueryTriggerInteraction.UseGlobal))
			{
				position = vector;
				return true;
			}
			f = UnityEngine.Random.Range(0f, 6.2831855f);
			i++;
		}
		return false;
	}

	// Token: 0x06003DAE RID: 15790 RVA: 0x001788D0 File Offset: 0x00176AD0
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		switch (id)
		{
		case 0:
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: BoatID for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_BoatID);
			return true;
		case 1:
			if (ConVar.Global.developer > 2)
			{
				string str2 = "SyncVar Writing: LoadModeSync for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str2 + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_LoadModeSync);
			return true;
		case 2:
			if (ConVar.Global.developer > 2)
			{
				string str3 = "SyncVar Writing: GroupId for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str3 + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_GroupId);
			return true;
		default:
			return base.WriteSyncVar(id, writer);
		}
	}

	// Token: 0x06003DAF RID: 15791 RVA: 0x001789BC File Offset: 0x00176BBC
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		switch (id)
		{
		case 0:
			try
			{
				NetworkableId _sync_BoatID = this.__sync_BoatID;
				NetworkableId _sync_BoatID2 = reader.EntityID();
				this.__sync_BoatID = _sync_BoatID2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		case 1:
			try
			{
				int _sync_LoadModeSync = this.__sync_LoadModeSync;
				int _sync_LoadModeSync2 = reader.Int32();
				this.__sync_LoadModeSync = _sync_LoadModeSync2;
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
			return true;
		case 2:
			try
			{
				int _sync_GroupId = this.__sync_GroupId;
				int _sync_GroupId2 = reader.Int32();
				this.__sync_GroupId = _sync_GroupId2;
			}
			catch (Exception exception3)
			{
				Debug.LogException(exception3);
			}
			return true;
		default:
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
	}

	// Token: 0x06003DB0 RID: 15792 RVA: 0x00178A78 File Offset: 0x00176C78
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "BoatID")
		{
			return 0;
		}
		if (propertyName == "LoadModeSync")
		{
			return 1;
		}
		if (!(propertyName == "GroupId"))
		{
			return byte.MaxValue;
		}
		return 2;
	}

	// Token: 0x06003DB1 RID: 15793 RVA: 0x00178AB0 File Offset: 0x00176CB0
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
		this.WriteSyncVar(1, writer);
		this.WriteSyncVar(2, writer);
	}

	// Token: 0x06003DB2 RID: 15794 RVA: 0x00178AD4 File Offset: 0x00176CD4
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
		this.OnSyncVar(1, reader, true);
		this.OnSyncVar(2, reader, true);
	}

	// Token: 0x06003DB3 RID: 15795 RVA: 0x00178AFC File Offset: 0x00176CFC
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x06003DB4 RID: 15796 RVA: 0x00178BA8 File Offset: 0x00176DA8
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x06003DB5 RID: 15797 RVA: 0x00178C10 File Offset: 0x00176E10
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_BoatID = default(NetworkableId);
		this.__sync_LoadModeSync = 0;
		this.__sync_GroupId = 0;
	}

	// Token: 0x06003DB6 RID: 15798 RVA: 0x00178C34 File Offset: 0x00176E34
	protected override bool ShouldInvalidateCache(byte id)
	{
		switch (id)
		{
		case 0:
			return true;
		case 1:
			return true;
		case 2:
			return true;
		default:
			return base.ShouldInvalidateCache(id);
		}
	}

	// Token: 0x0400285B RID: 10331
	private float? _closestObstacle;

	// Token: 0x0400285C RID: 10332
	private global::BoatAI.FeelerResult[] feelers = new global::BoatAI.FeelerResult[8];

	// Token: 0x0400285D RID: 10333
	private TimeSince timeSinceAvoidanceUpdate;

	// Token: 0x0400285E RID: 10334
	private const int MAX_HITS_PER_TRACE = 8;

	// Token: 0x0400285F RID: 10335
	private static readonly List<Vector3> _contextMap = new List<Vector3>();

	// Token: 0x04002860 RID: 10336
	private global::BoatAI.Context _bufferContext;

	// Token: 0x04002861 RID: 10337
	private int _lastBestIndex;

	// Token: 0x04002862 RID: 10338
	[Header("Boat AI")]
	[SerializeField]
	private global::BaseBoat _boat;

	// Token: 0x04002863 RID: 10339
	[Header("Boat AI - General")]
	[SerializeField]
	private bool _autoInit;

	// Token: 0x04002864 RID: 10340
	[SerializeField]
	private bool _autoPursue;

	// Token: 0x04002865 RID: 10341
	[SerializeField]
	private float _thinkTime = 5f;

	// Token: 0x04002866 RID: 10342
	[SerializeField]
	private float _searchRange = 50f;

	// Token: 0x04002867 RID: 10343
	[SerializeField]
	[Header("Boat AI - Collision Avoidance")]
	private float _awarenessAngle;

	// Token: 0x04002868 RID: 10344
	[SerializeField]
	private float _awarenessDistance;

	// Token: 0x04002869 RID: 10345
	[Header("Boat AI - Debug")]
	[SerializeField]
	private Transform _debugMoveTo;

	// Token: 0x0400286A RID: 10346
	[ServerVar]
	public static bool DRAW_DEBUGS = false;

	// Token: 0x0400286B RID: 10347
	[ServerVar]
	public static bool PRINT_DEBUGS = false;

	// Token: 0x0400286C RID: 10348
	[ServerVar(Help = "Distance players need to be to start syncing mounted seats")]
	public static float enable_mount_sync_distance = 750f;

	// Token: 0x0400286D RID: 10349
	[ServerVar(Help = "How often to update the avoidance cache. Lower number means a more accurate cache at the expensive of performance.", ShowInAdminUI = true)]
	public static float avoidance_update_interval = 0.8f;

	// Token: 0x0400286E RID: 10350
	[ServerVar(Help = "How long per frame to spend on boat ai", Saved = true, ShowInAdminUI = true)]
	public static float boat_ai_frame_budget_ms = 0.3f;

	// Token: 0x0400286F RID: 10351
	[ServerVar(Saved = true, ShowInAdminUI = true)]
	public static float max_speed_percentage = 0.9f;

	// Token: 0x04002870 RID: 10352
	private int _driveDirection = 1;

	// Token: 0x04002871 RID: 10353
	private float _driveLockTimer;

	// Token: 0x04002872 RID: 10354
	[ServerVar]
	public static bool allow_sleeping = false;

	// Token: 0x04002873 RID: 10355
	[ServerVar]
	public static float seconds_until_sleep = 30f;

	// Token: 0x04002874 RID: 10356
	private const float AI_SPAWN_DELAY = 5f;

	// Token: 0x04002875 RID: 10357
	private global::BoatAI.InputProvider _provider;

	// Token: 0x04002876 RID: 10358
	private TimeSince _timeSinceThought;

	// Token: 0x04002877 RID: 10359
	private TimeSince _timeSinceSleepy;

	// Token: 0x04002878 RID: 10360
	private TimeSince _timeSinceSpawned;

	// Token: 0x04002879 RID: 10361
	private bool _isSleeping;

	// Token: 0x0400287A RID: 10362
	private bool _setupRan;

	// Token: 0x0400287B RID: 10363
	private global::ScientistBoatOilrigManager _oilrigManager;

	// Token: 0x0400287E RID: 10366
	public static global::BoatAI.BoatAIWorkQueue BoatWorkQueue = new global::BoatAI.BoatAIWorkQueue();

	// Token: 0x0400287F RID: 10367
	private const float LEAVE_WANDER_TIME_MIN = 120f;

	// Token: 0x04002880 RID: 10368
	private const float LEAVE_WANDER_TIME_MAX = 320f;

	// Token: 0x04002881 RID: 10369
	private const float SMALL_WANDER_CHANGE_INTERVAL = 0.5f;

	// Token: 0x04002882 RID: 10370
	private const float WANDER_ANGLE_CHANGE = 5f;

	// Token: 0x04002883 RID: 10371
	private const float MACRO_TARGET_INTERVAL_MIN = 60f;

	// Token: 0x04002884 RID: 10372
	private const float MACRO_TARGET_INTERVAL_MAX = 150f;

	// Token: 0x04002885 RID: 10373
	private const float MACRO_TARGET_PULL_STRENGTH = 0.3f;

	// Token: 0x04002886 RID: 10374
	private const float DEEPSEA_CENTER_PULL_START = 3000f;

	// Token: 0x04002887 RID: 10375
	private const float DEEPSEA_CENTER_PULL_STRENGTH = 0.75f;

	// Token: 0x04002888 RID: 10376
	private const float PROTECTION_AREA_CENTER_PULL_START = 20f;

	// Token: 0x04002889 RID: 10377
	private const float PROTECTION_AREA_PULL_STRENGTH = 0.75f;

	// Token: 0x0400288A RID: 10378
	private const float GROUP_COHESION_RADIUS = 30f;

	// Token: 0x0400288B RID: 10379
	private const float GROUP_PULL_STRENGTH = 0.25f;

	// Token: 0x0400288C RID: 10380
	private const int CONTEXT_RESOLUTION = 8;

	// Token: 0x0400288E RID: 10382
	public global::IAITarget ActiveTarget;

	// Token: 0x04002891 RID: 10385
	public Vector3 ProtectionCenter;

	// Token: 0x04002892 RID: 10386
	public float ProtectionRadius;

	// Token: 0x04002893 RID: 10387
	[SerializeField]
	[Header("Boat AI - Scientists")]
	private bool _autoFillWithScientists;

	// Token: 0x04002894 RID: 10388
	[SerializeField]
	private global::GameObjectRef _scientistPrefab;

	// Token: 0x04002895 RID: 10389
	private global::HumanNPC _driverNpc;

	// Token: 0x04002896 RID: 10390
	private Dictionary<global::HumanNPC, global::MountedWeaponSeat> _turretNpcs = new Dictionary<global::HumanNPC, global::MountedWeaponSeat>();

	// Token: 0x04002897 RID: 10391
	private bool _hasSpawnedScientists;

	// Token: 0x04002898 RID: 10392
	private bool _hasKilledScientists;

	// Token: 0x04002899 RID: 10393
	private List<global::AiMountedWeaponController> _mountedWeaponControllers;

	// Token: 0x0400289A RID: 10394
	private global::BoatAI.BoatState _currentState;

	// Token: 0x0400289B RID: 10395
	private global::BoatAI.IdleState _idleState;

	// Token: 0x0400289C RID: 10396
	private global::BoatAI.WanderState _wanderState;

	// Token: 0x0400289D RID: 10397
	private global::BoatAI.WaitState _waitState;

	// Token: 0x0400289E RID: 10398
	private global::BoatAI.SeekState _seekState;

	// Token: 0x0400289F RID: 10399
	private global::BoatAI.DriveByState _driveByState;

	// Token: 0x040028A0 RID: 10400
	private global::BoatAI.RamState _ramState;

	// Token: 0x040028A1 RID: 10401
	private global::BoatAI.OrbitState _orbitState;

	// Token: 0x040028A2 RID: 10402
	public const string DeepSeaRHIBPath = "assets/content/vehicles/boats/rhib/rhib.deepsea.prefab";

	// Token: 0x040028A3 RID: 10403
	public const string DeepSeaPTBoatPath = "assets/content/vehicles/boats/ptboat/ptboat.deepsea.prefab";

	// Token: 0x040028A4 RID: 10404
	private NetworkableId __sync_BoatID;

	// Token: 0x040028A5 RID: 10405
	private int __sync_LoadModeSync;

	// Token: 0x040028A6 RID: 10406
	private int __sync_GroupId;

	// Token: 0x0200053A RID: 1338
	private struct FeelerResult
	{
		// Token: 0x040028A7 RID: 10407
		public Vector3 direction;

		// Token: 0x040028A8 RID: 10408
		public RaycastHit? hit;
	}

	// Token: 0x0200053B RID: 1339
	public struct Context
	{
		// Token: 0x06003DB9 RID: 15801 RVA: 0x00178CFC File Offset: 0x00176EFC
		public Context(int resolution)
		{
			this.InterestMap = new float[resolution];
			this.DangerMap = new float[resolution];
		}

		// Token: 0x040028A9 RID: 10409
		public float[] InterestMap;

		// Token: 0x040028AA RID: 10410
		public float[] DangerMap;
	}

	// Token: 0x0200053C RID: 1340
	public enum AILoadMode
	{
		// Token: 0x040028AC RID: 10412
		LoadAi,
		// Token: 0x040028AD RID: 10413
		KillAi,
		// Token: 0x040028AE RID: 10414
		KillBoat
	}

	// Token: 0x0200053D RID: 1341
	private class InputProvider : global::IAiInputProvider
	{
		// Token: 0x06003DBA RID: 15802 RVA: 0x00178D18 File Offset: 0x00176F18
		public InputProvider(global::BoatAI boatAI)
		{
			this._boatAI = boatAI;
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x00178D28 File Offset: 0x00176F28
		public void OnAdd(global::BaseVehicle vehicle)
		{
			this._boatAI.OnAdd(vehicle);
			vehicle.BeenAttacked += this._boatAI.BoatAttacked;
			vehicle.Died += this._boatAI.BoatDied;
			vehicle.OnDismountAll += this._boatAI.KillAllRemainingScientists;
			this._boatAI.OnAttached();
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x00178D94 File Offset: 0x00176F94
		public void OnTick(global::BaseVehicle vehicle, float delta, ref float steering, ref float gasPedal)
		{
			global::BoatAI.BoatWorkQueue.Add(new global::BoatAI.BoatAIInstruction
			{
				AI = this._boatAI,
				Delta = delta
			});
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x00178DCC File Offset: 0x00176FCC
		public void OnRemove(global::BaseVehicle vehicle)
		{
			this._boatAI.OnRemove(vehicle);
			vehicle.BeenAttacked -= this._boatAI.BoatAttacked;
			vehicle.Died -= this._boatAI.BoatDied;
			vehicle.OnDismountAll -= this._boatAI.KillAllRemainingScientists;
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x00178E2C File Offset: 0x0017702C
		public void OnTick(global::BaseVehicle vehicle, float delta)
		{
		}

		// Token: 0x040028AF RID: 10415
		private global::BoatAI _boatAI;
	}

	// Token: 0x0200053E RID: 1342
	public struct BoatAIInstruction : IEquatable<global::BoatAI.BoatAIInstruction>
	{
		// Token: 0x06003DBF RID: 15807 RVA: 0x00178E30 File Offset: 0x00177030
		public bool Equals(global::BoatAI.BoatAIInstruction other)
		{
			return this.AI == other.AI;
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x00178E40 File Offset: 0x00177040
		public override bool Equals(object obj)
		{
			if (obj is global::BoatAI.BoatAIInstruction)
			{
				global::BoatAI.BoatAIInstruction other = (global::BoatAI.BoatAIInstruction)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x00178E68 File Offset: 0x00177068
		public override int GetHashCode()
		{
			if (!(this.AI != null))
			{
				return 0;
			}
			return this.AI.GetHashCode();
		}

		// Token: 0x040028B0 RID: 10416
		public global::BoatAI AI;

		// Token: 0x040028B1 RID: 10417
		public float Delta;
	}

	// Token: 0x0200053F RID: 1343
	public class BoatAIWorkQueue : ObjectWorkQueue<global::BoatAI.BoatAIInstruction>
	{
		// Token: 0x06003DC2 RID: 15810 RVA: 0x00178E88 File Offset: 0x00177088
		protected override void RunJob(global::BoatAI.BoatAIInstruction instruction)
		{
			if (this.ShouldAdd(instruction))
			{
				instruction.AI.OnTick(instruction.AI.Boat, instruction.Delta, ref instruction.AI._boat.steering, ref instruction.AI._boat.gasPedal);
			}
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x00178EDC File Offset: 0x001770DC
		protected override bool ShouldAdd(global::BoatAI.BoatAIInstruction instruction)
		{
			return base.ShouldAdd(instruction) && instruction.AI.IsValid();
		}
	}

	// Token: 0x02000540 RID: 1344
	public abstract class BoatState
	{
		// Token: 0x06003DC5 RID: 15813
		public abstract void Enter(global::BoatAI boatAI);

		// Token: 0x06003DC6 RID: 15814
		public abstract void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta);

		// Token: 0x06003DC7 RID: 15815
		public abstract void Exit(global::BoatAI boatAI);

		// Token: 0x06003DC8 RID: 15816
		public abstract string GetStateName();
	}

	// Token: 0x02000541 RID: 1345
	public class IdleState : global::BoatAI.BoatState
	{
		// Token: 0x06003DCA RID: 15818 RVA: 0x00178F04 File Offset: 0x00177104
		public override void Enter(global::BoatAI boatAI)
		{
			boatAI.StartEngine(boatAI.Boat);
			boatAI.SwitchState(boatAI._wanderState);
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x00178F20 File Offset: 0x00177120
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x00178F24 File Offset: 0x00177124
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x00178F28 File Offset: 0x00177128
		public override string GetStateName()
		{
			return "Idle";
		}
	}

	// Token: 0x02000542 RID: 1346
	public class WaitState : global::BoatAI.BoatState
	{
		// Token: 0x06003DCF RID: 15823 RVA: 0x00178F38 File Offset: 0x00177138
		public override void Enter(global::BoatAI boatAI)
		{
			this._timeSinceEntered = 0f;
			this._timeToWait = UnityEngine.Random.Range(10f, 60f);
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x00178F60 File Offset: 0x00177160
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			if (this._timeSinceEntered >= this._timeToWait)
			{
				boatAI.SwitchState(boatAI._wanderState);
			}
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x00178F84 File Offset: 0x00177184
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x00178F88 File Offset: 0x00177188
		public override string GetStateName()
		{
			return "Wait";
		}

		// Token: 0x040028B2 RID: 10418
		private const float MAX_WAIT_TIME = 60f;

		// Token: 0x040028B3 RID: 10419
		private const float MIN_WAIT_TIME = 10f;

		// Token: 0x040028B4 RID: 10420
		private TimeSince _timeSinceEntered;

		// Token: 0x040028B5 RID: 10421
		private float _timeToWait;
	}

	// Token: 0x02000543 RID: 1347
	public class WanderState : global::BoatAI.BoatState
	{
		// Token: 0x06003DD4 RID: 15828 RVA: 0x00178F98 File Offset: 0x00177198
		public override void Enter(global::BoatAI boatAI)
		{
			this._timeSinceEntered = 0f;
			this._timeToWait = UnityEngine.Random.Range(120f, 320f);
			this._wanderAngle = UnityEngine.Random.Range(-5f, 5f);
			this._targetAngle = this._wanderAngle;
			this._timeSinceLastAngleChange = 0f;
			this._nextMacroInterval = UnityEngine.Random.Range(60f, 150f);
			this._timeSinceNewTarget = this._nextMacroInterval + 1f;
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				this._isInDeepsea = global::DeepSeaManager.IsInsideDeepSea(boatAI.transform.position);
			}
		}

		// Token: 0x06003DD5 RID: 15829 RVA: 0x0017904C File Offset: 0x0017724C
		private void CheckLeaveState(global::BoatAI boatAI)
		{
			if (this._timeSinceEntered >= this._timeToWait)
			{
				boatAI.SwitchState(boatAI._waitState);
			}
			if (boatAI.HasProtectionArea)
			{
				boatAI.SwitchState(boatAI._orbitState);
			}
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x00179084 File Offset: 0x00177284
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			this.CheckLeaveState(boatAI);
			boatAI.MaintainGroupCohesion(ctx);
			if (this._timeSinceNewTarget > this._nextMacroInterval)
			{
				this.PickNewMacroTarget(boatAI);
			}
			if (this._timeSinceLastAngleChange > 0.5f)
			{
				this._targetAngle = UnityEngine.Random.Range(-5f, 5f);
				this._timeSinceLastAngleChange = 0f;
			}
			this._wanderAngle = Mathf.Lerp(this._wanderAngle, this._targetAngle, delta * 0.5f);
			Vector3 vector = Quaternion.AngleAxis(this._wanderAngle, Vector3.up) * boatAI._boat.transform.forward;
			Vector3 worldDirection = Vector3.zero;
			if (this._macroTarget != Vector3.zero)
			{
				worldDirection = this._macroTarget - boatAI.transform.position;
				worldDirection.y = 0f;
				if (worldDirection.sqrMagnitude > 100f)
				{
					worldDirection.Normalize();
					boatAI.AddContextInterest(ctx, worldDirection, 0.3f, 1);
				}
			}
			boatAI.AddContextInterest(ctx, vector, 0.15f, 2);
			if (this._isInDeepsea && global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				Vector3 vector2 = global::DeepSeaManager.DeepSeaBounds.center - boatAI.transform.position;
				vector2.y = 0f;
				if (vector2.magnitude > 3000f)
				{
					Vector3 normalized = vector2.normalized;
					Vector3 worldDirection2 = Vector3.Lerp(vector, normalized, 0.75f);
					boatAI.AddContextInterest(ctx, worldDirection2, 0.5f, 0);
				}
			}
			if (boatAI.HasProtectionArea)
			{
				Vector3 vector3 = boatAI.ProtectionCenter - boatAI.transform.position;
				vector3.y = 0f;
				if (vector3.magnitude > 20f)
				{
					Vector3 normalized2 = vector3.normalized;
					Vector3 worldDirection3 = Vector3.Lerp(vector, normalized2, 0.75f);
					boatAI.AddContextInterest(ctx, worldDirection3, 0.5f, 0);
				}
			}
			if (this._macroTarget != Vector3.zero && Vector3Ex.Distance2D(boatAI.transform.position, this._macroTarget) < 25f)
			{
				this.PickNewMacroTarget(boatAI);
			}
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x001792A8 File Offset: 0x001774A8
		private void PickNewMacroTarget(global::BoatAI boatAI)
		{
			this._timeSinceNewTarget = 0f;
			this._nextMacroInterval = UnityEngine.Random.Range(60f, 150f);
			if (boatAI.HasProtectionArea)
			{
				Vector3 protectionCenter = boatAI.ProtectionCenter;
				this._macroTarget = protectionCenter + new Vector3(UnityEngine.Random.Range(-boatAI.ProtectionRadius, boatAI.ProtectionRadius), 0f, UnityEngine.Random.Range(-boatAI.ProtectionRadius, boatAI.ProtectionRadius));
				return;
			}
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
			{
				this._macroTarget = boatAI.transform.position + boatAI._boat.transform.forward * 100f;
				return;
			}
			Bounds deepSeaBounds = global::DeepSeaManager.DeepSeaBounds;
			Vector3 min = deepSeaBounds.min;
			Vector3 max = deepSeaBounds.max;
			this._macroTarget = new Vector3(UnityEngine.Random.Range(min.x, max.x), boatAI.transform.position.y, UnityEngine.Random.Range(min.z, max.z));
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x001793B8 File Offset: 0x001775B8
		public override void Exit(global::BoatAI boatAI)
		{
			this._macroTarget = Vector3.zero;
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x001793C8 File Offset: 0x001775C8
		public override string GetStateName()
		{
			return "Wander";
		}

		// Token: 0x040028B6 RID: 10422
		private float _wanderAngle;

		// Token: 0x040028B7 RID: 10423
		private float _targetAngle;

		// Token: 0x040028B8 RID: 10424
		private TimeSince _timeSinceLastAngleChange;

		// Token: 0x040028B9 RID: 10425
		private Vector3 _macroTarget;

		// Token: 0x040028BA RID: 10426
		private TimeSince _timeSinceNewTarget;

		// Token: 0x040028BB RID: 10427
		private float _nextMacroInterval;

		// Token: 0x040028BC RID: 10428
		private bool _isInDeepsea;

		// Token: 0x040028BD RID: 10429
		private TimeSince _timeSinceEntered;

		// Token: 0x040028BE RID: 10430
		private float _timeToWait;
	}

	// Token: 0x02000544 RID: 1348
	public class SeekState : global::BoatAI.BoatState
	{
		// Token: 0x06003DDB RID: 15835 RVA: 0x001793D8 File Offset: 0x001775D8
		public override void Enter(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x001793DC File Offset: 0x001775DC
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			if (boatAI._boat == null)
			{
				return;
			}
			global::IAITarget activeTarget = boatAI.ActiveTarget;
			if (activeTarget == null)
			{
				boatAI.SwitchState(boatAI._wanderState);
				return;
			}
			if (activeTarget.Position == null)
			{
				boatAI.ClearCurrentTarget();
				boatAI.SwitchState(boatAI._wanderState);
				return;
			}
			if (activeTarget.IsReached(boatAI))
			{
				boatAI.ClearCurrentTarget();
				boatAI.SwitchState(boatAI._wanderState);
				return;
			}
			Vector3 normalized = (activeTarget.Position.Value - boatAI._boat.transform.position).normalized;
			normalized.y = 0f;
			boatAI.AddContextInterest(ctx, normalized, 1f, 5);
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x00179494 File Offset: 0x00177694
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x00179498 File Offset: 0x00177698
		public override string GetStateName()
		{
			return "Seek";
		}
	}

	// Token: 0x02000545 RID: 1349
	public class DriveByState : global::BoatAI.BoatState
	{
		// Token: 0x06003DE0 RID: 15840 RVA: 0x001794A8 File Offset: 0x001776A8
		public override void Enter(global::BoatAI boatAI)
		{
			this._beenClose = false;
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x001794B4 File Offset: 0x001776B4
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			if (boatAI._boat == null)
			{
				return;
			}
			global::PlayerTarget playerTarget = boatAI.ActiveTarget as global::PlayerTarget;
			if (playerTarget == null)
			{
				boatAI.SwitchState(boatAI._wanderState);
				return;
			}
			if (playerTarget.Position == null)
			{
				return;
			}
			Vector3 position = playerTarget.Player.transform.position;
			Vector3 vector = position - boatAI._boat.transform.position;
			Vector3 normalized = vector.normalized;
			Vector3 a = position + normalized * 15f;
			Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
			Vector3 b = ((Vector3.Dot(boatAI._boat.transform.forward, normalized2) > 0f) ? normalized2 : (-normalized2)) * 25f;
			Vector3 vector2 = a + b;
			Vector3 normalized3 = (vector2 - boatAI._boat.transform.position).normalized;
			normalized3.y = 0f;
			boatAI.AddContextInterest(ctx, normalized3, 1f, 2);
			float num = Vector3Ex.Distance2D(boatAI._boat.transform.position, vector2);
			if (this._beenClose)
			{
				if (Vector3.Dot(boatAI._boat.transform.forward, vector.normalized) < 0f)
				{
					boatAI.SwitchState(boatAI._seekState);
					return;
				}
				if (num > 20f)
				{
					boatAI.SwitchState(boatAI._seekState);
					return;
				}
			}
			else if (num < 10f)
			{
				this._beenClose = true;
			}
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x00179644 File Offset: 0x00177844
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x00179648 File Offset: 0x00177848
		public override string GetStateName()
		{
			return "DriveBy";
		}

		// Token: 0x040028BF RID: 10431
		private bool _beenClose;

		// Token: 0x040028C0 RID: 10432
		private const float PASS_DISTANCE = 25f;

		// Token: 0x040028C1 RID: 10433
		private const float AIM_AHEAD = 15f;
	}

	// Token: 0x02000546 RID: 1350
	public class RamState : global::BoatAI.BoatState
	{
		// Token: 0x06003DE5 RID: 15845 RVA: 0x00179658 File Offset: 0x00177858
		public override void Enter(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x0017965C File Offset: 0x0017785C
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			if (boatAI._boat == null)
			{
				return;
			}
			global::PlayerTarget playerTarget = boatAI.ActiveTarget as global::PlayerTarget;
			bool flag = playerTarget != null && playerTarget.IsValid(boatAI) && playerTarget.Position != null && Mathf.Abs(playerTarget.Position.Value.y - boatAI._boat.transform.position.y) > 15f;
			if (playerTarget == null || flag)
			{
				if (global::BoatAI.PRINT_DEBUGS)
				{
					Debug.Log("Leaving ram state");
				}
				boatAI.SwitchState(boatAI._seekState);
				return;
			}
			if (playerTarget.Position == null)
			{
				return;
			}
			Vector3 rhs = playerTarget.Position.Value - boatAI._boat.transform.position;
			Vector3 normalized = rhs.normalized;
			normalized.y = 0f;
			boatAI.AddContextInterest(ctx, normalized, 1f, 0);
			if (Vector3Ex.Distance2D(boatAI._boat.transform.position, playerTarget.Position.Value) < 2f && Vector3.Dot(boatAI._boat.transform.forward, rhs) < 0f)
			{
				boatAI.SwitchState(boatAI._seekState);
				return;
			}
		}

		// Token: 0x06003DE7 RID: 15847 RVA: 0x001797B0 File Offset: 0x001779B0
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DE8 RID: 15848 RVA: 0x001797B4 File Offset: 0x001779B4
		public override string GetStateName()
		{
			return "Ram";
		}

		// Token: 0x040028C2 RID: 10434
		private TimeSince _timeSinceStartedRam;

		// Token: 0x040028C3 RID: 10435
		private const float RAM_DURATION = 20f;
	}

	// Token: 0x02000547 RID: 1351
	public class OrbitState : global::BoatAI.BoatState
	{
		// Token: 0x06003DEA RID: 15850 RVA: 0x001797C4 File Offset: 0x001779C4
		public override void Enter(global::BoatAI boatAI)
		{
			this.orbitPercent = 0f;
			this.currentOrbitTargetPoint = this.GetRandomPointOnCircle(boatAI.ProtectionCenter, 80f);
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x001797E8 File Offset: 0x001779E8
		public override void Update(global::BoatAI.Context ctx, global::BoatAI boatAI, float delta)
		{
			if (boatAI._boat == null)
			{
				return;
			}
			if (!boatAI.HasProtectionArea)
			{
				boatAI.SwitchState(boatAI._wanderState);
			}
			if (Vector3.Distance(boatAI.transform.position, this.currentOrbitTargetPoint) < 60f)
			{
				this.orbitPercent += 0.022222223f;
				if (this.orbitPercent > 1f)
				{
					this.orbitPercent -= 1f;
				}
				float radAngle = this.orbitPercent * 6.2831855f;
				this.currentOrbitTargetPoint = this.GetPointOnCircle(boatAI.ProtectionCenter, 80f, radAngle);
			}
			Vector3 normalized = (this.currentOrbitTargetPoint - boatAI.transform.position).normalized;
			boatAI.AddContextInterest(ctx, normalized, 0.5f, 2);
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x001798B8 File Offset: 0x00177AB8
		private Vector3 GetRandomPointOnCircle(Vector3 centre, float radius)
		{
			float radAngle = UnityEngine.Random.Range(0f, 6.2831855f);
			return this.GetPointOnCircle(centre, radius, radAngle);
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x001798E0 File Offset: 0x00177AE0
		private Vector3 GetPointOnCircle(Vector3 centre, float radius, float radAngle)
		{
			float x = Mathf.Cos(radAngle) * radius;
			float z = Mathf.Sin(radAngle) * radius;
			return centre + new Vector3(x, 0f, z);
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x00179914 File Offset: 0x00177B14
		public override void Exit(global::BoatAI boatAI)
		{
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x00179918 File Offset: 0x00177B18
		public override string GetStateName()
		{
			return "Orbit";
		}

		// Token: 0x040028C4 RID: 10436
		private const float TAU = 6.2831855f;

		// Token: 0x040028C5 RID: 10437
		private const float CIRCLE_RESOLUTION = 45f;

		// Token: 0x040028C6 RID: 10438
		private const float ORBIT_RADIUS = 30f;

		// Token: 0x040028C7 RID: 10439
		private const float ORBIT_STEP = 0.022222223f;

		// Token: 0x040028C8 RID: 10440
		private float orbitPercent;

		// Token: 0x040028C9 RID: 10441
		private Vector3 currentOrbitTargetPoint;
	}
}
