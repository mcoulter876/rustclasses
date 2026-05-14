using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Development.Attributes;
using Facepunch;
using Facepunch.Extend;
using ProtoBuf;
using ProtoBuf.Nexus;
using Rust;
using Rust.UI;
using UnityEngine;

// Token: 0x02000045 RID: 69
[Development.Attributes.ResetStaticFields]
public class NexusFerry : global::BaseEntity
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x06000109 RID: 265 RVA: 0x00006014 File Offset: 0x00004214
	public string OwnerZone
	{
		get
		{
			return this._ownerZone;
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x0600010A RID: 266 RVA: 0x0000601C File Offset: 0x0000421C
	public bool IsRetiring
	{
		get
		{
			return this._isRetiring;
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x0600010B RID: 267 RVA: 0x00006024 File Offset: 0x00004224
	public string NextZone
	{
		get
		{
			int? num = this.TryGetNextScheduleIndex();
			if (num == null)
			{
				return null;
			}
			return this._schedule[num.Value];
		}
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00006058 File Offset: 0x00004258
	public void Initialize(string ownerZone, List<string> schedule)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(ownerZone))
			{
				throw new ArgumentNullException("ownerZone");
			}
			if (schedule == null)
			{
				throw new ArgumentNullException("schedule");
			}
			if (schedule.Count <= 1 || !schedule.Contains(ownerZone, StringComparer.InvariantCultureIgnoreCase))
			{
				throw new ArgumentException("Ferry schedule is invalid", "schedule");
			}
			this._timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			this._ownerZone = ownerZone;
			this._schedule = schedule;
			this._scheduleIndex = schedule.FindIndex(ownerZone, StringComparer.InvariantCultureIgnoreCase);
			this._state = global::NexusFerry.State.Stopping;
			this._departureHornPlayed = false;
			if (this._scheduleIndex < 0)
			{
				throw new InvalidOperationException("Ferry couldn't find the owner zone in its schedule");
			}
			this.EnsureInitialized();
			Transform targetTransform = this.GetTargetTransform(this._state);
			base.transform.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
		}
		catch
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			throw;
		}
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00006148 File Offset: 0x00004348
	private void EnsureInitialized()
	{
		this._targetDock = SingletonComponent<global::NexusDock>.Instance;
		if (this._targetDock == null)
		{
			throw new InvalidOperationException("Ferry has no dock to go to!");
		}
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00006170 File Offset: 0x00004370
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			if (!global::NexusServer.Started)
			{
				Debug.LogError("NexusFerry will not work without being connected to a nexus - destroying.");
				base.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
			if (string.IsNullOrWhiteSpace(this._ownerZone) || this._schedule == null || this._schedule.Count <= 1 || !this._schedule.Contains(this._ownerZone))
			{
				Debug.LogError("NexusFerry has not been initialized (you can't spawn them manually) - destroying.");
				base.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
		}
		this.EnsureInitialized();
		global::NexusFerry.All.Add(this);
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000061FC File Offset: 0x000043FC
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::NexusFerry.All.Remove(this);
		}
		if (this._transferredIds != null)
		{
			Pool.FreeUnmanaged<NetworkableId>(ref this._transferredIds);
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x0000622C File Offset: 0x0000442C
	public void FixedUpdate()
	{
		if (!base.isServer)
		{
			return;
		}
		if (this._sinceLastNextIndexUpdate > 10f)
		{
			this._sinceLastNextIndexUpdate = 0f;
			int num = this.TryGetNextScheduleIndex() ?? -1;
			if (num != this._nextScheduleIndex)
			{
				this._nextScheduleIndex = num;
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		if (this._state == global::NexusFerry.State.Waiting)
		{
			this.EnsureInitialized();
			if (!this._departureHornPlayed && this._targetDock.WaitTime - this._sinceStartedWaiting < this.departureHornLeadTime)
			{
				this.PlayDepartureHornEffect();
			}
			if (this._sinceStartedWaiting < this._targetDock.WaitTime)
			{
				return;
			}
			this.SwitchToNextState();
		}
		if (this.MoveTowardsTarget())
		{
			this.SwitchToNextState();
		}
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00006304 File Offset: 0x00004504
	public FerryStatus GetStatus()
	{
		FerryStatus ferryStatus = Pool.Get<FerryStatus>();
		ferryStatus.entityId = this.net.ID;
		ferryStatus.timestamp = this._timestamp;
		ferryStatus.ownerZone = this._ownerZone;
		ferryStatus.schedule = this._schedule.ShallowClonePooled<string>();
		ferryStatus.scheduleIndex = this._scheduleIndex;
		ferryStatus.state = (int)this._state;
		ferryStatus.isRetiring = this._isRetiring;
		return ferryStatus;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00006374 File Offset: 0x00004574
	public void Retire()
	{
		this._isRetiring = true;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00006380 File Offset: 0x00004580
	public void UpdateSchedule(List<string> schedule)
	{
		if (this._schedule != null)
		{
			Pool.FreeUnmanaged<string>(ref this._schedule);
		}
		this._schedule = schedule.ShallowClonePooled<string>();
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000063A4 File Offset: 0x000045A4
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x06000115 RID: 277 RVA: 0x000063AC File Offset: 0x000045AC
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000063B0 File Offset: 0x000045B0
	private void SwitchToNextState()
	{
		if (this._state == global::NexusFerry.State.SailingOut)
		{
			if (!this._isTransferring && this._sinceLastTransferAttempt >= 5f)
			{
				this._sinceLastTransferAttempt = 0f;
				this.TransferToNextZone();
			}
			return;
		}
		if (this._state == global::NexusFerry.State.Departure && this._targetDock != null)
		{
			this._targetDock.Depart(this);
		}
		global::NexusFerry.State nextState = global::NexusFerry.GetNextState(this._state);
		this._state = nextState;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (this._state == global::NexusFerry.State.Waiting)
		{
			this._sinceStartedWaiting = 0f;
			this._departureHornPlayed = false;
		}
		if (this._state == global::NexusFerry.State.CastingOff)
		{
			this.EjectInactiveEntities(this._isRetiring);
			if (this._isRetiring)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000647C File Offset: 0x0000467C
	private static global::NexusFerry.State GetNextState(global::NexusFerry.State currentState)
	{
		global::NexusFerry.State state = currentState + 1;
		if (state >= global::NexusFerry.State.SailingOut)
		{
			state = global::NexusFerry.State.SailingOut;
		}
		return state;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00006498 File Offset: 0x00004698
	private static global::NexusFerry.State GetPreviousState(global::NexusFerry.State currentState)
	{
		if (currentState <= global::NexusFerry.State.Arrival || currentState - global::NexusFerry.State.SailingOut <= 1)
		{
			return global::NexusFerry.State.Invalid;
		}
		return currentState - 1;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000064AC File Offset: 0x000046AC
	private void TransferToNextZone()
	{
		global::NexusFerry.<TransferToNextZone>d__56 <TransferToNextZone>d__;
		<TransferToNextZone>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<TransferToNextZone>d__.<>4__this = this;
		<TransferToNextZone>d__.<>1__state = -1;
		<TransferToNextZone>d__.<>t__builder.Start<global::NexusFerry.<TransferToNextZone>d__56>(ref <TransferToNextZone>d__);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000064E4 File Offset: 0x000046E4
	private int? TryGetNextScheduleIndex()
	{
		string zoneKey = global::NexusServer.ZoneKey;
		int num = (this._scheduleIndex + 1) % this._schedule.Count;
		for (int i = 0; i < this._schedule.Count; i++)
		{
			string text = this._schedule[num];
			global::ServerStatus serverStatus;
			if (!string.Equals(text, zoneKey, StringComparison.InvariantCultureIgnoreCase) && global::NexusServer.TryGetZoneStatus(text, out serverStatus) && serverStatus.IsOnline)
			{
				return new int?(num);
			}
			num++;
			if (num >= this._schedule.Count)
			{
				num = 0;
			}
		}
		return null;
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00006574 File Offset: 0x00004774
	private void EjectInactiveEntities(bool forceAll = false)
	{
		HashSet<NetworkableId> hashSet = Pool.Get<HashSet<NetworkableId>>();
		hashSet.Clear();
		if (this._transferredIds != null)
		{
			foreach (NetworkableId item in this._transferredIds)
			{
				hashSet.Add(item);
			}
		}
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (!(baseEntity is global::NPCAutoTurret) && (hashSet.Contains(baseEntity.net.ID) || forceAll) && (!global::NexusFerry.IsEntityActive(baseEntity) || forceAll))
			{
				list.Add(baseEntity);
			}
		}
		foreach (global::BaseEntity entity in list)
		{
			this.EjectEntity(entity);
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		hashSet.Clear();
		Pool.FreeUnmanaged<NetworkableId>(ref hashSet);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000066AC File Offset: 0x000048AC
	private void EjectEntity(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return;
		}
		Vector3 serverPosition;
		if (this._targetDock != null && this._targetDock.TryFindEjectionPosition(out serverPosition, 5f))
		{
			entity.SetParent(null, false, false);
			entity.ServerPosition = serverPosition;
			entity.SendNetworkUpdateImmediate();
			return;
		}
		Debug.LogWarning(string.Format("Couldn't find an ejection point for {0}", entity), entity);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00006710 File Offset: 0x00004910
	private static bool IsEntityActive(global::BaseEntity entity)
	{
		bool result = false;
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null)
		{
			result = global::NexusFerry.IsPlayerReady(basePlayer);
		}
		else
		{
			global::BaseVehicle baseVehicle = entity as global::BaseVehicle;
			if (baseVehicle != null)
			{
				List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
				baseVehicle.GetMountedPlayers(list);
				using (List<global::BasePlayer>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (global::NexusFerry.IsPlayerReady(enumerator.Current))
						{
							result = true;
							break;
						}
					}
				}
				Pool.FreeUnmanaged<global::BasePlayer>(ref list);
			}
		}
		return result;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00006798 File Offset: 0x00004998
	private static bool IsPlayerReady(global::BasePlayer player)
	{
		return player != null && player.IsConnected && !player.IsLoadingAfterTransfer();
	}

	// Token: 0x0600011F RID: 287 RVA: 0x000067B8 File Offset: 0x000049B8
	private void PlayDepartureHornEffect()
	{
		if (this.hornEffect.isValid)
		{
			global::Effect.server.Run(this.hornEffect.resourcePath, this, 0U, this.hornEffectTransform.localPosition, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		this._departureHornPlayed = true;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00006800 File Offset: 0x00004A00
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.Invoke(base.DisableTransferProtectionAction, 0.1f);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0000681C File Offset: 0x00004A1C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.nexusFerry = Pool.Get<ProtoBuf.NexusFerry>();
		info.msg.nexusFerry.timestamp = this._timestamp;
		info.msg.nexusFerry.ownerZone = this._ownerZone;
		info.msg.nexusFerry.schedule = this._schedule.ShallowClonePooled<string>();
		info.msg.nexusFerry.scheduleIndex = this._scheduleIndex;
		info.msg.nexusFerry.state = (int)this._state;
		info.msg.nexusFerry.isRetiring = this._isRetiring;
		info.msg.nexusFerry.nextScheduleIndex = this._nextScheduleIndex;
		if (info.forTransfer)
		{
			List<NetworkableId> list = Pool.Get<List<NetworkableId>>();
			foreach (global::BaseEntity baseEntity in this.children)
			{
				list.Add(baseEntity.net.ID);
			}
			info.msg.nexusFerry.transferredIds = list;
			return;
		}
		info.msg.nexusFerry.transferredIds = (this._transferredIds.ShallowClonePooled<NetworkableId>() ?? Pool.Get<List<NetworkableId>>());
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00006974 File Offset: 0x00004B74
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.nexusFerry != null)
		{
			this._timestamp = info.msg.nexusFerry.timestamp;
			this._ownerZone = info.msg.nexusFerry.ownerZone;
			if (this._schedule != null)
			{
				Pool.FreeUnmanaged<string>(ref this._schedule);
			}
			this._schedule = info.msg.nexusFerry.schedule.ShallowClonePooled<string>();
			this._scheduleIndex = info.msg.nexusFerry.scheduleIndex;
			this._state = (global::NexusFerry.State)info.msg.nexusFerry.state;
			this._isRetiring = info.msg.nexusFerry.isRetiring;
			this._nextScheduleIndex = info.msg.nexusFerry.nextScheduleIndex;
			if (base.isServer)
			{
				if (this._transferredIds != null)
				{
					Pool.FreeUnmanaged<NetworkableId>(ref this._transferredIds);
				}
				this._transferredIds = info.msg.nexusFerry.transferredIds.ShallowClonePooled<NetworkableId>();
				if (this._state == global::NexusFerry.State.Transferring)
				{
					this._state = global::NexusFerry.State.SailingIn;
				}
			}
		}
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00006A94 File Offset: 0x00004C94
	public static global::NexusFerry Get(NetworkableId entityId, long timestamp)
	{
		global::NexusFerry nexusFerry = global::BaseNetworkable.serverEntities.Find(entityId) as global::NexusFerry;
		if (nexusFerry != null && nexusFerry._timestamp == timestamp)
		{
			return nexusFerry;
		}
		return null;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00006AC4 File Offset: 0x00004CC4
	private bool MoveTowardsTarget()
	{
		this.EnsureInitialized();
		global::NexusFerry.State state = this._state;
		if (state <= global::NexusFerry.State.Queued)
		{
			if (state == global::NexusFerry.State.SailingIn)
			{
				return this.MoveTowardsPositionAvoidObstacles(this._targetDock.FerryWaypoint.position);
			}
			if (state == global::NexusFerry.State.Queued)
			{
				bool flag;
				Transform entryPoint = this._targetDock.GetEntryPoint(this, out flag);
				return this.MoveTowardsPositionAvoidObstacles(entryPoint.position) && flag;
			}
		}
		else
		{
			if (state == global::NexusFerry.State.SailingOut)
			{
				return this.MoveTowardsPositionAvoidObstacles(this.GetIslandTransferPosition());
			}
			if (state == global::NexusFerry.State.Transferring)
			{
				return false;
			}
		}
		return this.MoveTowardsTargetTransform();
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00006B40 File Offset: 0x00004D40
	private bool MoveTowardsPositionAvoidObstacles(Vector3 targetPosition)
	{
		if (this._pathTargetPosition == null || this._pathTargetRotation == null || this._sincePathCalculation > this.CastInterval)
		{
			Vector3 vector = this.<MoveTowardsPositionAvoidObstacles>g__ChooseWaypoint|72_0(targetPosition);
			this._sincePathCalculation = 0f;
			this._pathTargetPosition = null;
			this._pathTargetRotation = null;
			Vector3 position = base.transform.position;
			Vector3 forward = base.transform.forward;
			float num = Vector3Ex.Distance2D(vector, position);
			float num2 = (num > 0.01f) ? Quaternion.LookRotation(Vector3Ex.Direction2D(vector, position)).eulerAngles.y : 0f;
			float num3 = (float)UnityEngine.Random.Range(0, this.CastSweepDegrees) * this.CastSweepNoise;
			int num4 = Mathf.FloorToInt(360f / (float)this.CastSweepDegrees);
			List<ValueTuple<float, float, float, Vector3, Quaternion>> list = Pool.Get<List<ValueTuple<float, float, float, Vector3, Quaternion>>>();
			float num5 = 0f;
			for (int i = 1; i < num4; i++)
			{
				int num6 = ((i & 1) == 0) ? 1 : -1;
				int num7 = i / 2 * num6;
				Quaternion quaternion = Quaternion.Euler(0f, num2 + num3 + (float)this.CastSweepDegrees * 0.5f * (float)num7, 0f);
				Vector3 vector2 = quaternion * Vector3.forward;
				float num8;
				Vector3 vector3;
				bool flag = this.SphereCast(vector2, num, out num8, out vector3);
				float item = Mathf.Clamp(Vector3.Dot(forward, vector2), 0.5f, 1f);
				float item2 = flag ? Mathf.Clamp01(num8 / 30f) : 1f;
				float num9 = Vector3Ex.Distance2D(vector, vector3);
				list.Add(new ValueTuple<float, float, float, Vector3, Quaternion>(item, item2, num9, vector3, quaternion));
				num5 = Mathf.Max(num5, num9);
				if (!flag)
				{
					break;
				}
			}
			float num10 = -1f;
			Vector3 value = Vector3.zero;
			Quaternion value2 = Quaternion.identity;
			foreach (ValueTuple<float, float, float, Vector3, Quaternion> valueTuple in list)
			{
				float item3 = valueTuple.Item1;
				float item4 = valueTuple.Item2;
				float item5 = valueTuple.Item3;
				Vector3 item6 = valueTuple.Item4;
				Quaternion item7 = valueTuple.Item5;
				float num11 = 1f - Mathf.Clamp01(item5 / num5);
				float num12 = item3 * item4 * num11;
				if (num12 > num10)
				{
					num10 = num12;
					value = item6;
					value2 = item7;
				}
			}
			Pool.FreeUnmanaged<ValueTuple<float, float, float, Vector3, Quaternion>>(ref list);
			this._pathTargetPosition = new Vector3?(value);
			this._pathTargetRotation = new Quaternion?(value2);
		}
		return this._pathTargetPosition != null && this._pathTargetRotation != null && this.MoveTowardsPosition(this._pathTargetPosition.Value, this._pathTargetRotation.Value);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00006DFC File Offset: 0x00004FFC
	private bool MoveTowardsTargetTransform()
	{
		Transform targetTransform = this.GetTargetTransform(this._state);
		Vector3 position = targetTransform.position;
		Quaternion rotation = targetTransform.rotation;
		return this.MoveTowardsPosition(position, rotation);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00006E2C File Offset: 0x0000502C
	private Transform GetTargetTransform(global::NexusFerry.State state)
	{
		this.EnsureInitialized();
		switch (state)
		{
		case global::NexusFerry.State.Arrival:
			return this._targetDock.Arrival;
		case global::NexusFerry.State.Docking:
			return this._targetDock.Docking;
		case global::NexusFerry.State.Stopping:
		case global::NexusFerry.State.Waiting:
			return this._targetDock.Docked;
		case global::NexusFerry.State.CastingOff:
			return this._targetDock.CastingOff;
		case global::NexusFerry.State.Departure:
			return this._targetDock.Departure;
		default:
			Debug.LogError(string.Format("Cannot call GetTargetTransform in state {0}", state));
			return base.transform;
		}
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00006EB8 File Offset: 0x000050B8
	private bool MoveTowardsPosition(Vector3 targetPosition, Quaternion targetRotation)
	{
		bool flag = this._state >= global::NexusFerry.State.Queued && this._state <= global::NexusFerry.State.CastingOff;
		Vector3 position = base.transform.position;
		targetPosition.y = position.y;
		Vector3 vector;
		float num;
		(targetPosition - position).ToDirectionAndMagnitude(out vector, out num);
		if (num < 0.1f)
		{
			return true;
		}
		Vector3 lhs;
		float num2;
		this._velocity.ToDirectionAndMagnitude(out lhs, out num2);
		float to = flag ? ((this._state == global::NexusFerry.State.Stopping) ? this.StoppingVelocity : this.ApproachVelocity) : this.TravelVelocity;
		num2 = Mathx.Lerp(num2, to, this.AccelerationSpeed);
		if (flag)
		{
			this._velocity = num2 * vector;
		}
		else
		{
			float num3 = Mathf.Clamp(Vector3.Dot(lhs, vector), 0.1f, 1f);
			this._velocity = num3 * num2 * vector + (1f - num3) * this.VelocityPreservationOnTurn * this._velocity;
		}
		Quaternion rotation = base.transform.rotation;
		global::NexusFerry.State previousState = global::NexusFerry.GetPreviousState(this._state);
		Vector3 vector2;
		Quaternion rotation3;
		if (previousState != global::NexusFerry.State.Invalid)
		{
			Transform targetTransform = this.GetTargetTransform(previousState);
			Vector3 position2 = targetTransform.position;
			Quaternion rotation2 = targetTransform.rotation;
			position2.y = position.y;
			float num4 = Vector3Ex.Distance2D(position2, targetPosition);
			float num5 = this._velocity.magnitude * Time.deltaTime;
			float num6 = Mathf.Min(num5, num);
			vector2 = position + vector * num6;
			rotation3 = Quaternion.Slerp(targetRotation, rotation2, num / num4);
			base.transform.SetPositionAndRotation(vector2, rotation3);
			return Mathf.Approximately(num5, 0f) || num6 < num5;
		}
		Vector3 vector3 = this._velocity * Time.deltaTime;
		Vector3 lhs2;
		float num7;
		vector3.ToDirectionAndMagnitude(out lhs2, out num7);
		if (num7 >= num && (double)Vector3.Dot(lhs2, vector) > 0.5)
		{
			vector2 = targetPosition;
		}
		else
		{
			vector2 = position + vector3;
		}
		targetRotation = ((vector.sqrMagnitude > 0.01f) ? Quaternion.LookRotation(vector) : Quaternion.identity);
		rotation3 = Mathx.Lerp(rotation, targetRotation, this.TurnSpeed);
		base.transform.SetPositionAndRotation(vector2, rotation3);
		return Vector3.Distance(vector2, targetPosition) < this.TargetDistanceThreshold;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x000070F4 File Offset: 0x000052F4
	private bool SphereCast(Vector3 direction, float distance, out float travelDistance, out Vector3 endPosition)
	{
		Vector3 vector = this.SphereCaster.transform.position + this.SphereCaster.center;
		float radius = this.SphereCaster.radius;
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(vector, direction), radius, list, distance, this.CastLayers, QueryTriggerInteraction.Collide, null);
		bool flag = false;
		travelDistance = 0f;
		foreach (RaycastHit hit in list)
		{
			global::BaseEntity entity = hit.GetEntity();
			if ((!(entity != null) || (!(entity == this) && !entity.EqualNetID(this))) && (!hit.collider.isTrigger || hit.collider.CompareTag("FerryAvoid")))
			{
				flag = true;
				travelDistance = Mathf.Max(hit.distance - this.CastHitProtection, 0f);
				break;
			}
		}
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		if (!flag)
		{
			travelDistance = distance;
		}
		endPosition = vector + direction * travelDistance;
		return flag;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00007220 File Offset: 0x00005420
	private Vector3 GetIslandTransferPosition()
	{
		this.EnsureInitialized();
		int? num = this.TryGetNextScheduleIndex();
		if (num != null)
		{
			string zoneKey = this._schedule[num.Value];
			global::NexusIsland nexusIsland;
			if (global::NexusServer.TryGetIsland(zoneKey, out nexusIsland))
			{
				return nexusIsland.FerryWaypoint.position;
			}
			Vector3 result;
			if (global::NexusServer.TryGetIslandPosition(zoneKey, out result))
			{
				return result;
			}
		}
		if (global::NexusIsland.All.Count > 0)
		{
			return global::NexusIsland.All[0].FerryWaypoint.position;
		}
		return this._targetDock.FerryWaypoint.position;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000072AC File Offset: 0x000054AC
	private bool TryFindWaypointsTowards(Vector3 targetPosition, List<Vector3> waypoints)
	{
		Vector3 a = global::TerrainMeta.Center.WithY(0f);
		Vector3 size = global::TerrainMeta.Size;
		float d = Mathf.Sqrt(size.x * size.x + size.z * size.z) / 2f;
		global::NexusFerry.Graph graph = Pool.Get<global::NexusFerry.Graph>();
		global::NexusFerry.Node node = null;
		global::NexusFerry.Node node2 = null;
		float num = 0f;
		int i = 0;
		while (i < 64)
		{
			Vector3 position = a + Quaternion.Euler(0f, num, 0f) * Vector3.forward * d;
			global::NexusFerry.Node node3 = graph.AddNode(position);
			if (node2 != null)
			{
				node3.ConnectTo(node2);
			}
			if (node == null)
			{
				node = node3;
			}
			node2 = node3;
			i++;
			num += 5.5384617f;
		}
		if (node != null && node2 != null && node != node2)
		{
			node.ConnectTo(node2);
		}
		foreach (global::NexusIsland nexusIsland in global::NexusIsland.All)
		{
			Vector3 position2 = nexusIsland.FerryWaypoint.position;
			global::NexusFerry.Node other = graph.FindClosest(position2);
			graph.AddNode(position2).ConnectTo(other);
		}
		if (SingletonComponent<global::NexusDock>.Instance != null)
		{
			Vector3 position3 = SingletonComponent<global::NexusDock>.Instance.FerryWaypoint.position;
			global::NexusFerry.Node node4 = graph.FindClosest(position3);
			Vector3 vector = (position3 + node4.Position) * 0.5f;
			Vector3 position4 = (vector + node4.Position) * 0.5f;
			Vector3 position5 = (vector + position3) * 0.5f;
			global::NexusFerry.Node other2 = graph.AddNode(position4).ConnectTo(node4);
			global::NexusFerry.Node other3 = graph.AddNode(vector).ConnectTo(other2);
			global::NexusFerry.Node other4 = graph.AddNode(position5).ConnectTo(other3);
			graph.AddNode(position3).ConnectTo(other4);
		}
		global::NexusFerry.Node node5 = graph.FindClosest(base.transform.position);
		global::NexusFerry.Node node6 = graph.FindClosest(targetPosition);
		if (node5 == node6)
		{
			waypoints.Add(targetPosition);
			Pool.Free<global::NexusFerry.Graph>(ref graph);
			return true;
		}
		List<Vector3> list = Pool.Get<List<Vector3>>();
		if (node5 == null || node6 == null || !graph.TryFindPath(node5, node6, list) || list.Count == 0)
		{
			Pool.FreeUnmanaged<Vector3>(ref list);
			Pool.Free<global::NexusFerry.Graph>(ref graph);
			return false;
		}
		Pool.Free<global::NexusFerry.Graph>(ref graph);
		if (list.Count == 1)
		{
			waypoints.Add(list[0]);
			Pool.FreeUnmanaged<Vector3>(ref list);
			return true;
		}
		int num2 = list.Count - 1;
		int num3 = (num2 < this.PathLookaheadThreshold) ? 1 : Mathf.Min(this.PathLookahead, num2);
		for (int j = 1; j <= num3; j++)
		{
			waypoints.Add(list[j]);
		}
		Pool.FreeUnmanaged<Vector3>(ref list);
		return true;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00007658 File Offset: 0x00005858
	[CompilerGenerated]
	private Vector3 <MoveTowardsPositionAvoidObstacles>g__ChooseWaypoint|72_0(Vector3 target)
	{
		List<Vector3> list = Pool.Get<List<Vector3>>();
		if (!this.TryFindWaypointsTowards(target, list))
		{
			Pool.FreeUnmanaged<Vector3>(ref list);
			return target;
		}
		Vector3 position = base.transform.position;
		for (int i = list.Count - 1; i >= 0; i--)
		{
			Vector3 direction;
			float distance;
			(list[i] - position).ToDirectionAndMagnitude(out direction, out distance);
			float num;
			Vector3 vector;
			if (!this.SphereCast(direction, distance, out num, out vector))
			{
				Vector3 result = list[i];
				Pool.FreeUnmanaged<Vector3>(ref list);
				return result;
			}
		}
		Vector3 result2 = list[0];
		Pool.FreeUnmanaged<Vector3>(ref list);
		return result2;
	}

	// Token: 0x040000D6 RID: 214
	public static readonly Translate.Phrase RetiringPhrase = new Translate.Phrase("ferry.not_in_service", "Not In Service");

	// Token: 0x040000D7 RID: 215
	[Header("NexusFerry")]
	public float TravelVelocity = 20f;

	// Token: 0x040000D8 RID: 216
	public float ApproachVelocity = 5f;

	// Token: 0x040000D9 RID: 217
	public float StoppingVelocity = 1f;

	// Token: 0x040000DA RID: 218
	public float AccelerationSpeed = 1f;

	// Token: 0x040000DB RID: 219
	public float TurnSpeed = 1f;

	// Token: 0x040000DC RID: 220
	public float VelocityPreservationOnTurn = 0.1f;

	// Token: 0x040000DD RID: 221
	public float TargetDistanceThreshold = 10f;

	// Token: 0x040000DE RID: 222
	public global::GameObjectRef hornEffect;

	// Token: 0x040000DF RID: 223
	public Transform hornEffectTransform;

	// Token: 0x040000E0 RID: 224
	public float departureHornLeadTime = 5f;

	// Token: 0x040000E1 RID: 225
	[Header("Pathing")]
	public SphereCollider SphereCaster;

	// Token: 0x040000E2 RID: 226
	public int CastSweepDegrees = 16;

	// Token: 0x040000E3 RID: 227
	[Range(0f, 1f)]
	public float CastSweepNoise = 0.25f;

	// Token: 0x040000E4 RID: 228
	public LayerMask CastLayers = 134283264;

	// Token: 0x040000E5 RID: 229
	public float CastInterval = 1f;

	// Token: 0x040000E6 RID: 230
	public float CastHitProtection = 5f;

	// Token: 0x040000E7 RID: 231
	public int PathLookahead = 4;

	// Token: 0x040000E8 RID: 232
	public int PathLookaheadThreshold = 5;

	// Token: 0x040000E9 RID: 233
	[Header("UI")]
	public RustText[] NextZoneLabels;

	// Token: 0x040000EA RID: 234
	private long _timestamp;

	// Token: 0x040000EB RID: 235
	private string _ownerZone;

	// Token: 0x040000EC RID: 236
	private List<string> _schedule;

	// Token: 0x040000ED RID: 237
	private int _scheduleIndex;

	// Token: 0x040000EE RID: 238
	private global::NexusFerry.State _state;

	// Token: 0x040000EF RID: 239
	private bool _isRetiring;

	// Token: 0x040000F0 RID: 240
	private int _nextScheduleIndex;

	// Token: 0x040000F1 RID: 241
	private bool _departureHornPlayed;

	// Token: 0x040000F2 RID: 242
	public static readonly ListHashSet<global::NexusFerry> All = new ListHashSet<global::NexusFerry>();

	// Token: 0x040000F3 RID: 243
	private List<NetworkableId> _transferredIds;

	// Token: 0x040000F4 RID: 244
	private global::NexusDock _targetDock;

	// Token: 0x040000F5 RID: 245
	private bool _isTransferring;

	// Token: 0x040000F6 RID: 246
	private TimeSince _sinceStartedWaiting;

	// Token: 0x040000F7 RID: 247
	private TimeSince _sinceLastTransferAttempt;

	// Token: 0x040000F8 RID: 248
	private RealTimeSince _sinceLastNextIndexUpdate;

	// Token: 0x040000F9 RID: 249
	private TimeSince _sincePathCalculation;

	// Token: 0x040000FA RID: 250
	private Vector3? _pathTargetPosition;

	// Token: 0x040000FB RID: 251
	private Quaternion? _pathTargetRotation;

	// Token: 0x040000FC RID: 252
	private Vector3 _velocity;

	// Token: 0x02000046 RID: 70
	public enum State
	{
		// Token: 0x040000FE RID: 254
		Invalid,
		// Token: 0x040000FF RID: 255
		SailingIn,
		// Token: 0x04000100 RID: 256
		Queued,
		// Token: 0x04000101 RID: 257
		Arrival,
		// Token: 0x04000102 RID: 258
		Docking,
		// Token: 0x04000103 RID: 259
		Stopping,
		// Token: 0x04000104 RID: 260
		Waiting,
		// Token: 0x04000105 RID: 261
		CastingOff,
		// Token: 0x04000106 RID: 262
		Departure,
		// Token: 0x04000107 RID: 263
		SailingOut,
		// Token: 0x04000108 RID: 264
		Transferring
	}

	// Token: 0x02000047 RID: 71
	private readonly struct Edge
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000076E0 File Offset: 0x000058E0
		public Edge(global::NexusFerry.Node next, float distance)
		{
			this.Next = next;
			this.Distance = distance;
		}

		// Token: 0x04000109 RID: 265
		public readonly global::NexusFerry.Node Next;

		// Token: 0x0400010A RID: 266
		public readonly float Distance;
	}

	// Token: 0x02000048 RID: 72
	private class Node : IComparable<global::NexusFerry.Node>, Pool.IPooled
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000076F0 File Offset: 0x000058F0
		public float F
		{
			get
			{
				return this.G + this.H;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007700 File Offset: 0x00005900
		public Node()
		{
			this.Edges = new List<global::NexusFerry.Edge>();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007714 File Offset: 0x00005914
		public global::NexusFerry.Node ConnectTo(global::NexusFerry.Node other)
		{
			float distance = Vector3.Distance(this.Position, other.Position);
			this.Edges.Add(new global::NexusFerry.Edge(other, distance));
			other.Edges.Add(new global::NexusFerry.Edge(this, distance));
			return this;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007758 File Offset: 0x00005958
		public void Reset()
		{
			this.Parent = null;
			this.G = 0f;
			this.H = 0f;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007778 File Offset: 0x00005978
		public int CompareTo(global::NexusFerry.Node other)
		{
			if (this == other || this.Index == other.Index)
			{
				return 0;
			}
			if (this.F >= other.F)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000077A0 File Offset: 0x000059A0
		public void EnterPool()
		{
			this.Index = 0;
			this.Position = Vector3.zero;
			this.Edges.Clear();
			this.Reset();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000077C8 File Offset: 0x000059C8
		public void LeavePool()
		{
		}

		// Token: 0x0400010B RID: 267
		public int Index;

		// Token: 0x0400010C RID: 268
		public Vector3 Position;

		// Token: 0x0400010D RID: 269
		public readonly List<global::NexusFerry.Edge> Edges;

		// Token: 0x0400010E RID: 270
		public global::NexusFerry.Node Parent;

		// Token: 0x0400010F RID: 271
		public float G;

		// Token: 0x04000110 RID: 272
		public float H;
	}

	// Token: 0x02000049 RID: 73
	private class Graph : Pool.IPooled
	{
		// Token: 0x06000137 RID: 311 RVA: 0x000077CC File Offset: 0x000059CC
		public Graph()
		{
			this._nodes = new List<global::NexusFerry.Node>();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000077E0 File Offset: 0x000059E0
		public global::NexusFerry.Node AddNode(Vector3 position)
		{
			global::NexusFerry.Node node = Pool.Get<global::NexusFerry.Node>();
			node.Index = this._nodes.Count;
			node.Position = position;
			this._nodes.Add(node);
			return node;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007818 File Offset: 0x00005A18
		public global::NexusFerry.Node FindClosest(Vector3 position)
		{
			float num = float.MaxValue;
			global::NexusFerry.Node result = null;
			foreach (global::NexusFerry.Node node in this._nodes)
			{
				float num2 = Vector3.Distance(node.Position, position);
				if (num2 < num)
				{
					num = num2;
					result = node;
				}
			}
			return result;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007888 File Offset: 0x00005A88
		public bool TryFindPath(global::NexusFerry.Node start, global::NexusFerry.Node end, List<Vector3> path)
		{
			foreach (global::NexusFerry.Node node in this._nodes)
			{
				node.Reset();
			}
			bool[] array = System.Buffers.ArrayPool<bool>.Shared.Rent(this._nodes.Count);
			Array.Clear(array, 0, array.Length);
			List<global::NexusFerry.Node> list = Pool.Get<List<global::NexusFerry.Node>>();
			list.Add(start);
			while (list.Count > 0)
			{
				int index = list.Count - 1;
				global::NexusFerry.Node node2 = list[index];
				list.RemoveAt(index);
				array[node2.Index] = true;
				if (node2 == end)
				{
					System.Buffers.ArrayPool<bool>.Shared.Return(array, false);
					Pool.Free<global::NexusFerry.Node>(ref list, false);
					path.Clear();
					for (global::NexusFerry.Node node3 = node2; node3 != null; node3 = node3.Parent)
					{
						path.Add(node3.Position);
						if (path.Count > this._nodes.Count)
						{
							Debug.LogError("Pathfinding code is broken!");
							path.Clear();
							return false;
						}
					}
					path.Reverse();
					return true;
				}
				foreach (global::NexusFerry.Edge edge in node2.Edges)
				{
					global::NexusFerry.Node next = edge.Next;
					if (!array[next.Index])
					{
						float num = node2.G + edge.Distance;
						if (next.Parent == null)
						{
							next.Parent = node2;
							next.G = num;
							next.H = Vector3.Distance(next.Position, end.Position);
						}
						else if (num < next.G)
						{
							next.Parent = node2;
							next.G = num;
						}
						int num2 = list.BinarySearch(next);
						if (num2 < 0)
						{
							list.Insert(~num2, next);
						}
					}
				}
			}
			System.Buffers.ArrayPool<bool>.Shared.Return(array, false);
			Pool.Free<global::NexusFerry.Node>(ref list, false);
			path.Clear();
			return false;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007A98 File Offset: 0x00005C98
		public void EnterPool()
		{
			foreach (global::NexusFerry.Node node in this._nodes)
			{
				Pool.Free<global::NexusFerry.Node>(ref node);
			}
			this._nodes.Clear();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007AF8 File Offset: 0x00005CF8
		public void LeavePool()
		{
		}

		// Token: 0x04000111 RID: 273
		private readonly List<global::NexusFerry.Node> _nodes;
	}
}
