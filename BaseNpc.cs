using System;
using System.Collections;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions;

// Token: 0x020000EF RID: 239
public class BaseNpc : global::BaseCombatEntity
{
	// Token: 0x060013DE RID: 5086 RVA: 0x0006E330 File Offset: 0x0006C530
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseNpc.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060013DF RID: 5087 RVA: 0x0006E370 File Offset: 0x0006C570
	// (set) Token: 0x060013E0 RID: 5088 RVA: 0x0006E378 File Offset: 0x0006C578
	public int AgentTypeIndex
	{
		get
		{
			return this.agentTypeIndex;
		}
		set
		{
			this.agentTypeIndex = value;
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0006E384 File Offset: 0x0006C584
	// (set) Token: 0x060013E2 RID: 5090 RVA: 0x0006E38C File Offset: 0x0006C58C
	public bool IsStuck { get; set; }

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0006E398 File Offset: 0x0006C598
	// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0006E3A0 File Offset: 0x0006C5A0
	public bool AgencyUpdateRequired { get; set; }

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0006E3AC File Offset: 0x0006C5AC
	// (set) Token: 0x060013E6 RID: 5094 RVA: 0x0006E3B4 File Offset: 0x0006C5B4
	public bool IsOnOffmeshLinkAndReachedNewCoord { get; set; }

	// Token: 0x060013E7 RID: 5095 RVA: 0x0006E3C0 File Offset: 0x0006C5C0
	public override string DebugText()
	{
		return base.DebugText() + string.Format("\nBehaviour: {0}", this.CurrentBehaviour) + string.Format("\nAttackTarget: {0}", this.AttackTarget) + string.Format("\nFoodTarget: {0}", this.FoodTarget) + string.Format("\nSleep: {0:0.00}", this.Sleep);
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x0006E434 File Offset: 0x0006C634
	public void TickAi()
	{
		if (!ConVar.AI.think)
		{
			return;
		}
		if (global::TerrainMeta.WaterMap != null)
		{
			this.wasSwimming = this.swimming;
			if (this.canSwim)
			{
				this.waterDepth = global::WaterLevel.GetWaterDepth(this.ServerPosition, false, false, null);
				this.swimming = (this.waterDepth > this.Stats.WaterLevelNeck * 0.25f);
			}
			else
			{
				this.swimming = false;
			}
		}
		else
		{
			this.wasSwimming = false;
			this.swimming = false;
			this.waterDepth = 0f;
		}
		using (TimeWarning.New("TickNavigation", 0))
		{
			this.TickNavigation();
		}
		if (!Rust.Ai.AiManager.ai_dormant || this.GetNavAgent.enabled || this.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep || this.NewAI)
		{
			using (TimeWarning.New("TickMetabolism", 0))
			{
				this.TickSleep();
				this.TickMetabolism();
				this.TickSpeed();
			}
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x0006E54C File Offset: 0x0006C74C
	private void TickSpeed()
	{
		if (!this.LegacyNavigation)
		{
			return;
		}
		float num = this.Stats.Speed;
		if (this.NewAI)
		{
			num = (this.swimming ? this.ToSpeed(global::BaseNpc.SpeedEnum.Walk) : this.TargetSpeed);
			num *= 0.5f + base.healthFraction * 0.5f;
			this.NavAgent.speed = Mathf.Lerp(this.NavAgent.speed, num, 0.5f);
			this.NavAgent.angularSpeed = this.Stats.TurnSpeed;
			this.NavAgent.acceleration = this.Stats.Acceleration;
			return;
		}
		num *= 0.5f + base.healthFraction * 0.5f;
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Idle)
		{
			num *= 0.2f;
		}
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Eat)
		{
			num *= 0.3f;
		}
		float num2 = Mathf.Min(this.NavAgent.speed / this.Stats.Speed, 1f);
		num2 = global::BaseNpc.speedFractionResponse.Evaluate(num2);
		float num3 = 1f - 0.9f * Vector3.Angle(base.transform.forward, (this.NavAgent.nextPosition - this.ServerPosition).normalized) / 180f * num2 * num2;
		num *= num3;
		this.NavAgent.speed = Mathf.Lerp(this.NavAgent.speed, num, 0.5f);
		this.NavAgent.angularSpeed = this.Stats.TurnSpeed * (1.1f - num2);
		this.NavAgent.acceleration = this.Stats.Acceleration;
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x0006E6F4 File Offset: 0x0006C8F4
	protected virtual void TickMetabolism()
	{
		float num = 0.00016666666f;
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep)
		{
			num *= 0.01f;
		}
		if (this.NavAgent.desiredVelocity.sqrMagnitude > 0.1f)
		{
			num *= 2f;
		}
		this.Energy.Add(num * 0.1f * -1f);
		if (this.Stamina.TimeSinceUsed > 5f)
		{
			float num2 = 0.06666667f;
			this.Stamina.Add(0.1f * num2);
		}
		float secondsSinceAttacked = base.SecondsSinceAttacked;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x0006E78C File Offset: 0x0006C98C
	public virtual bool WantsToEat(global::BaseEntity best)
	{
		object obj = Interface.CallHook("CanNpcEat", this, best);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return best.HasTrait(global::BaseEntity.TraitFlag.Food) && !best.HasTrait(global::BaseEntity.TraitFlag.Alive);
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x0006E7D0 File Offset: 0x0006C9D0
	public virtual float FearLevel(global::BaseEntity ent)
	{
		float num = 0f;
		global::BaseNpc baseNpc = ent as global::BaseNpc;
		if (baseNpc != null && baseNpc.Stats.Size > this.Stats.Size)
		{
			if (baseNpc.WantsToAttack(this) > 0.25f)
			{
				num += 0.2f;
			}
			if (baseNpc.AttackTarget == this)
			{
				num += 0.3f;
			}
			if (baseNpc.CurrentBehaviour == global::BaseNpc.Behaviour.Attack)
			{
				num *= 1.5f;
			}
			if (baseNpc.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep)
			{
				num *= 0.1f;
			}
		}
		if (ent as global::BasePlayer != null)
		{
			num += 1f;
		}
		return num;
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0006E870 File Offset: 0x0006CA70
	public virtual float HateLevel(global::BaseEntity ent)
	{
		return 0f;
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x0006E878 File Offset: 0x0006CA78
	protected virtual void TickSleep()
	{
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep)
		{
			this.IsSleeping = true;
			this.Sleep += 0.00033333336f;
		}
		else
		{
			this.IsSleeping = false;
			this.Sleep -= 2.7777778E-05f;
		}
		this.Sleep = Mathf.Clamp01(this.Sleep);
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x0006E8D4 File Offset: 0x0006CAD4
	public void TickNavigationWater()
	{
		if (!this.LegacyNavigation)
		{
			return;
		}
		if (!ConVar.AI.move)
		{
			return;
		}
		if (!this.IsNavRunning())
		{
			return;
		}
		if (this.IsDormant || !this.syncPosition)
		{
			this.StopMoving();
			return;
		}
		Vector3 position = base.transform.position;
		this.stepDirection = Vector3.zero;
		if (this.ChaseTransform)
		{
			this.TickChase();
		}
		if (this.NavAgent.isOnOffMeshLink)
		{
			this.HandleNavMeshLinkTraversal(0.1f, ref position);
		}
		else if (this.NavAgent.hasPath)
		{
			this.TickFollowPath(ref position);
		}
		if (!this.ValidateNextPosition(ref position))
		{
			return;
		}
		position.y = 0f - this.Stats.WaterLevelNeck;
		this.UpdatePositionAndRotation(position);
		this.TickIdle();
		this.TickStuck();
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x0006E9A4 File Offset: 0x0006CBA4
	public void TickNavigation()
	{
		if (!this.LegacyNavigation)
		{
			return;
		}
		if (!ConVar.AI.move)
		{
			return;
		}
		if (!this.IsNavRunning())
		{
			return;
		}
		if (this.IsDormant || !this.syncPosition)
		{
			this.StopMoving();
			return;
		}
		Vector3 position = base.transform.position;
		this.stepDirection = Vector3.zero;
		if (this.ChaseTransform)
		{
			this.TickChase();
		}
		if (this.NavAgent.isOnOffMeshLink)
		{
			this.HandleNavMeshLinkTraversal(0.1f, ref position);
		}
		else if (this.NavAgent.hasPath)
		{
			this.TickFollowPath(ref position);
		}
		if (!this.ValidateNextPosition(ref position))
		{
			return;
		}
		this.UpdatePositionAndRotation(position);
		this.TickIdle();
		this.TickStuck();
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x0006EA5C File Offset: 0x0006CC5C
	private void TickChase()
	{
		Vector3 vector = this.ChaseTransform.position;
		Vector3 vector2 = base.transform.position - vector;
		if ((double)vector2.magnitude < 5.0)
		{
			vector += vector2.normalized * this.AttackOffset.z;
		}
		if ((this.NavAgent.destination - vector).sqrMagnitude > 0.010000001f)
		{
			this.NavAgent.SetDestination(vector);
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
	private void HandleNavMeshLinkTraversal(float delta, ref Vector3 moveToPosition)
	{
		if (!this._traversingNavMeshLink && !this.HandleNavMeshLinkTraversalStart(delta))
		{
			return;
		}
		this.HandleNavMeshLinkTraversalTick(delta, ref moveToPosition);
		if (!this.IsNavMeshLinkTraversalComplete(delta, ref moveToPosition))
		{
			this._currentNavMeshLinkTraversalTimeDelta += delta;
		}
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x0006EB1C File Offset: 0x0006CD1C
	private bool HandleNavMeshLinkTraversalStart(float delta)
	{
		OffMeshLinkData currentOffMeshLinkData = this.NavAgent.currentOffMeshLinkData;
		if (!currentOffMeshLinkData.valid || !currentOffMeshLinkData.activated || currentOffMeshLinkData.offMeshLink == null)
		{
			return false;
		}
		Vector3 normalized = (currentOffMeshLinkData.endPos - currentOffMeshLinkData.startPos).normalized;
		normalized.y = 0f;
		Vector3 desiredVelocity = this.NavAgent.desiredVelocity;
		desiredVelocity.y = 0f;
		if (Vector3.Dot(desiredVelocity, normalized) < 0.1f)
		{
			this.CompleteNavMeshLink();
			return false;
		}
		this._currentNavMeshLink = currentOffMeshLinkData;
		this._currentNavMeshLinkName = this._currentNavMeshLink.linkType.ToString();
		if (currentOffMeshLinkData.offMeshLink.biDirectional)
		{
			if ((currentOffMeshLinkData.endPos - this.ServerPosition).sqrMagnitude < 0.05f)
			{
				this._currentNavMeshLinkEndPos = currentOffMeshLinkData.startPos;
				this._currentNavMeshLinkOrientation = Quaternion.LookRotation(currentOffMeshLinkData.startPos + Vector3.up * (currentOffMeshLinkData.endPos.y - currentOffMeshLinkData.startPos.y) - currentOffMeshLinkData.endPos);
			}
			else
			{
				this._currentNavMeshLinkEndPos = currentOffMeshLinkData.endPos;
				this._currentNavMeshLinkOrientation = Quaternion.LookRotation(currentOffMeshLinkData.endPos + Vector3.up * (currentOffMeshLinkData.startPos.y - currentOffMeshLinkData.endPos.y) - currentOffMeshLinkData.startPos);
			}
		}
		else
		{
			this._currentNavMeshLinkEndPos = currentOffMeshLinkData.endPos;
			this._currentNavMeshLinkOrientation = Quaternion.LookRotation(currentOffMeshLinkData.endPos + Vector3.up * (currentOffMeshLinkData.startPos.y - currentOffMeshLinkData.endPos.y) - currentOffMeshLinkData.startPos);
		}
		this._traversingNavMeshLink = true;
		this.NavAgent.ActivateCurrentOffMeshLink(false);
		this.NavAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		float num = Mathf.Max(this.NavAgent.speed, 2.8f);
		float magnitude = (this._currentNavMeshLink.startPos - this._currentNavMeshLink.endPos).magnitude;
		this._currentNavMeshLinkTraversalTime = magnitude / num;
		this._currentNavMeshLinkTraversalTimeDelta = 0f;
		if (!(this._currentNavMeshLinkName == "OpenDoorLink") && !(this._currentNavMeshLinkName == "JumpRockLink"))
		{
			this._currentNavMeshLinkName == "JumpFoundationLink";
		}
		return true;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x0006EDB0 File Offset: 0x0006CFB0
	private void HandleNavMeshLinkTraversalTick(float delta, ref Vector3 moveToPosition)
	{
		if (this._currentNavMeshLinkName == "OpenDoorLink")
		{
			moveToPosition = Vector3.Lerp(this._currentNavMeshLink.startPos, this._currentNavMeshLink.endPos, this._currentNavMeshLinkTraversalTimeDelta);
			return;
		}
		if (this._currentNavMeshLinkName == "JumpRockLink")
		{
			moveToPosition = Vector3.Lerp(this._currentNavMeshLink.startPos, this._currentNavMeshLink.endPos, this._currentNavMeshLinkTraversalTimeDelta);
			return;
		}
		if (this._currentNavMeshLinkName == "JumpFoundationLink")
		{
			moveToPosition = Vector3.Lerp(this._currentNavMeshLink.startPos, this._currentNavMeshLink.endPos, this._currentNavMeshLinkTraversalTimeDelta);
			return;
		}
		moveToPosition = Vector3.Lerp(this._currentNavMeshLink.startPos, this._currentNavMeshLink.endPos, this._currentNavMeshLinkTraversalTimeDelta);
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0006EE94 File Offset: 0x0006D094
	private bool IsNavMeshLinkTraversalComplete(float delta, ref Vector3 moveToPosition)
	{
		if (this._currentNavMeshLinkTraversalTimeDelta >= this._currentNavMeshLinkTraversalTime)
		{
			moveToPosition = this._currentNavMeshLink.endPos;
			this._traversingNavMeshLink = false;
			this._currentNavMeshLink = default(OffMeshLinkData);
			this._currentNavMeshLinkTraversalTime = 0f;
			this._currentNavMeshLinkTraversalTimeDelta = 0f;
			this._currentNavMeshLinkName = string.Empty;
			this._currentNavMeshLinkOrientation = Quaternion.identity;
			this.CompleteNavMeshLink();
			return true;
		}
		return false;
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0006EF08 File Offset: 0x0006D108
	private void CompleteNavMeshLink()
	{
		this.NavAgent.ActivateCurrentOffMeshLink(true);
		this.NavAgent.CompleteOffMeshLink();
		this.NavAgent.isStopped = false;
		this.NavAgent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0006EF3C File Offset: 0x0006D13C
	private void TickFollowPath(ref Vector3 moveToPosition)
	{
		moveToPosition = this.NavAgent.nextPosition;
		this.stepDirection = this.NavAgent.desiredVelocity.normalized;
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0006EF74 File Offset: 0x0006D174
	private bool ValidateNextPosition(ref Vector3 moveToPosition)
	{
		if (!global::ValidBounds.Test(this, moveToPosition) && base.transform != null && !base.IsDestroyed)
		{
			string[] array = new string[5];
			array[0] = "Invalid NavAgent Position: ";
			array[1] = ((this != null) ? this.ToString() : null);
			array[2] = " ";
			int num = 3;
			Vector3 vector = moveToPosition;
			array[num] = vector.ToString();
			array[4] = " (destroying)";
			Debug.Log(string.Concat(array));
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return false;
		}
		return true;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0006F000 File Offset: 0x0006D200
	private void UpdatePositionAndRotation(Vector3 moveToPosition)
	{
		this.ServerPosition = moveToPosition;
		this.UpdateAiRotation();
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0006F010 File Offset: 0x0006D210
	private void TickIdle()
	{
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Idle)
		{
			this.idleDuration += 0.1f;
			return;
		}
		this.idleDuration = 0f;
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x0006F038 File Offset: 0x0006D238
	public void TickStuck()
	{
		if (this.IsNavRunning() && !this.NavAgent.isStopped && (this.lastStuckPos - this.ServerPosition).sqrMagnitude < 0.0625f && this.AttackReady())
		{
			this.stuckDuration += 0.1f;
			if (this.stuckDuration >= 5f && Mathf.Approximately(this.lastStuckTime, 0f))
			{
				this.lastStuckTime = UnityEngine.Time.time;
				this.OnBecomeStuck();
				return;
			}
		}
		else
		{
			this.stuckDuration = 0f;
			this.lastStuckPos = this.ServerPosition;
			if (UnityEngine.Time.time - this.lastStuckTime > 5f)
			{
				this.lastStuckTime = 0f;
				this.OnBecomeUnStuck();
			}
		}
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0006F100 File Offset: 0x0006D300
	public void OnBecomeStuck()
	{
		this.IsStuck = true;
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x0006F10C File Offset: 0x0006D30C
	public void OnBecomeUnStuck()
	{
		this.IsStuck = false;
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x0006F118 File Offset: 0x0006D318
	public void UpdateAiRotation()
	{
		if (!this.IsNavRunning())
		{
			return;
		}
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep)
		{
			return;
		}
		if (this._traversingNavMeshLink)
		{
			Vector3 vector;
			if (this.ChaseTransform != null)
			{
				vector = this.ChaseTransform.localPosition - this.ServerPosition;
			}
			else if (this.AttackTarget != null)
			{
				vector = this.AttackTarget.ServerPosition - this.ServerPosition;
			}
			else
			{
				vector = this.NavAgent.destination - this.ServerPosition;
			}
			if (vector.sqrMagnitude > 1f)
			{
				vector = this._currentNavMeshLinkEndPos - this.ServerPosition;
			}
			if (vector.sqrMagnitude > 0.001f)
			{
				this.ServerRotation = this._currentNavMeshLinkOrientation;
				return;
			}
		}
		else if ((this.NavAgent.destination - this.ServerPosition).sqrMagnitude > 1f)
		{
			Vector3 forward = this.stepDirection;
			if (forward.sqrMagnitude > 0.001f)
			{
				this.ServerRotation = Quaternion.LookRotation(forward);
				return;
			}
		}
		if (this.ChaseTransform && this.CurrentBehaviour == global::BaseNpc.Behaviour.Attack)
		{
			Vector3 vector2 = this.ChaseTransform.localPosition - this.ServerPosition;
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude < 9f && sqrMagnitude > 0.001f)
			{
				this.ServerRotation = Quaternion.LookRotation(vector2.normalized);
				return;
			}
		}
		else if (this.AttackTarget && this.CurrentBehaviour == global::BaseNpc.Behaviour.Attack)
		{
			Vector3 vector3 = this.AttackTarget.ServerPosition - this.ServerPosition;
			float sqrMagnitude2 = vector3.sqrMagnitude;
			if (sqrMagnitude2 < 9f && sqrMagnitude2 > 0.001f)
			{
				this.ServerRotation = Quaternion.LookRotation(vector3.normalized);
				return;
			}
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x060013FF RID: 5119 RVA: 0x0006F2E4 File Offset: 0x0006D4E4
	public float GetAttackRate
	{
		get
		{
			return this.AttackRate;
		}
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0006F2EC File Offset: 0x0006D4EC
	public bool AttackReady()
	{
		return UnityEngine.Time.realtimeSinceStartup >= this.nextAttackTime;
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x0006F300 File Offset: 0x0006D500
	public virtual void StartAttack()
	{
		if (!this.AttackTarget)
		{
			return;
		}
		if (!this.AttackReady())
		{
			return;
		}
		if (Interface.CallHook("OnNpcAttack", this, this.AttackTarget) != null)
		{
			return;
		}
		if ((this.AttackTarget.ServerPosition - this.ServerPosition).magnitude > this.AttackRange)
		{
			return;
		}
		this.nextAttackTime = UnityEngine.Time.realtimeSinceStartup + this.AttackRate;
		global::BaseCombatEntity combatTarget = this.CombatTarget;
		if (!combatTarget)
		{
			return;
		}
		combatTarget.Hurt(this.AttackDamage, this.AttackDamageType, this, true);
		this.Stamina.Use(this.AttackCost);
		this.BusyTimer.Activate(0.5f, null);
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Attack"), this.AttackTarget.ServerPosition);
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x0006F3DC File Offset: 0x0006D5DC
	public void Attack(global::BaseCombatEntity target)
	{
		if (target == null)
		{
			return;
		}
		if (this.MinimumTargetHealthFraction > 0f && target.healthFraction < this.MinimumTargetHealthFraction)
		{
			return;
		}
		Vector3 vector = target.ServerPosition - this.ServerPosition;
		if (vector.magnitude > 0.001f)
		{
			this.ServerRotation = Quaternion.LookRotation(vector.normalized);
		}
		this.nextAttackTime = UnityEngine.Time.realtimeSinceStartup + this.AttackRate;
		target.OnAttacked(this.AttackDamage, this.AttackDamageType, this, false);
		this.Stamina.Use(this.AttackCost);
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Attack"), target.ServerPosition);
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x0006F498 File Offset: 0x0006D698
	public virtual void Eat()
	{
		if (!this.FoodTarget)
		{
			return;
		}
		this.BusyTimer.Activate(0.5f, null);
		this.FoodTarget.Eat(this, 0.5f);
		this.StartEating(UnityEngine.Random.value * 5f + 0.5f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Eat"), this.FoodTarget.transform.position);
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x0006F510 File Offset: 0x0006D710
	public virtual void AddCalories(float amount)
	{
		this.Energy.Add(amount / 1000f);
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x0006F524 File Offset: 0x0006D724
	public virtual void Startled()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Startled"), base.transform.position);
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x0006F544 File Offset: 0x0006D744
	private bool IsAfraid()
	{
		this.SetFact(global::BaseNpc.Facts.IsAfraid, 0, true, true);
		return false;
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x0006F554 File Offset: 0x0006D754
	protected bool IsAfraidOf(global::BaseNpc.AiStatistics.FamilyEnum family)
	{
		foreach (global::BaseNpc.AiStatistics.FamilyEnum familyEnum in this.Stats.IsAfraidOf)
		{
			if (family == familyEnum)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x0006F588 File Offset: 0x0006D788
	private bool CheckHealthThresholdToFlee()
	{
		if (base.healthFraction > this.Stats.HealthThresholdForFleeing)
		{
			if (this.Stats.HealthThresholdForFleeing < 1f)
			{
				this.SetFact(global::BaseNpc.Facts.IsUnderHealthThreshold, 0, true, true);
				return false;
			}
			if (this.GetFact(global::BaseNpc.Facts.HasEnemy) == 1)
			{
				this.SetFact(global::BaseNpc.Facts.IsUnderHealthThreshold, 0, true, true);
				return false;
			}
		}
		bool flag = UnityEngine.Random.value < this.Stats.HealthThresholdFleeChance;
		this.SetFact(global::BaseNpc.Facts.IsUnderHealthThreshold, flag ? 1 : 0, true, true);
		return flag;
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x0006F604 File Offset: 0x0006D804
	private void TickBehaviourState()
	{
		if (this.GetFact(global::BaseNpc.Facts.WantsToFlee) == 1 && this.IsNavRunning() && this.NavAgent.pathStatus == NavMeshPathStatus.PathComplete && UnityEngine.Time.realtimeSinceStartup - (this.maxFleeTime - this.Stats.MaxFleeTime) > 0.5f)
		{
			this.TickFlee();
		}
		if (this.GetFact(global::BaseNpc.Facts.CanTargetEnemies) == 0)
		{
			this.TickBlockEnemyTargeting();
		}
		if (this.GetFact(global::BaseNpc.Facts.CanTargetFood) == 0)
		{
			this.TickBlockFoodTargeting();
		}
		if (this.GetFact(global::BaseNpc.Facts.IsAggro) == 1)
		{
			this.TickAggro();
		}
		if (this.GetFact(global::BaseNpc.Facts.IsEating) == 1)
		{
			this.TickEating();
		}
		if (this.GetFact(global::BaseNpc.Facts.CanNotMove) == 1)
		{
			this.TickWakeUpBlockMove();
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x0006F6A8 File Offset: 0x0006D8A8
	private void WantsToFlee()
	{
		if (this.GetFact(global::BaseNpc.Facts.WantsToFlee) == 1 || !this.IsNavRunning())
		{
			return;
		}
		this.SetFact(global::BaseNpc.Facts.WantsToFlee, 1, true, true);
		this.maxFleeTime = UnityEngine.Time.realtimeSinceStartup + this.Stats.MaxFleeTime;
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x0006F6E0 File Offset: 0x0006D8E0
	private void TickFlee()
	{
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x0006F6E4 File Offset: 0x0006D8E4
	public bool BlockEnemyTargeting(float timeout)
	{
		if (this.GetFact(global::BaseNpc.Facts.CanTargetEnemies) == 0)
		{
			return false;
		}
		this.SetFact(global::BaseNpc.Facts.CanTargetEnemies, 0, true, true);
		this.blockEnemyTargetingTimeout = UnityEngine.Time.realtimeSinceStartup + timeout;
		this.blockTargetingThisEnemy = this.AttackTarget;
		return true;
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x0006F718 File Offset: 0x0006D918
	private void TickBlockEnemyTargeting()
	{
		if (this.GetFact(global::BaseNpc.Facts.CanTargetEnemies) == 1)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.blockEnemyTargetingTimeout)
		{
			this.SetFact(global::BaseNpc.Facts.CanTargetEnemies, 1, true, true);
		}
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0006F73C File Offset: 0x0006D93C
	public bool BlockFoodTargeting(float timeout)
	{
		if (this.GetFact(global::BaseNpc.Facts.CanTargetFood) == 0)
		{
			return false;
		}
		this.SetFact(global::BaseNpc.Facts.CanTargetFood, 0, true, true);
		this.blockFoodTargetingTimeout = UnityEngine.Time.realtimeSinceStartup + timeout;
		return true;
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0006F764 File Offset: 0x0006D964
	private void TickBlockFoodTargeting()
	{
		if (this.GetFact(global::BaseNpc.Facts.CanTargetFood) == 1)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.blockFoodTargetingTimeout)
		{
			this.SetFact(global::BaseNpc.Facts.CanTargetFood, 1, true, true);
		}
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x0006F78C File Offset: 0x0006D98C
	public bool TryAggro(global::BaseNpc.EnemyRangeEnum range)
	{
		if (Mathf.Approximately(this.Stats.Hostility, 0f) && Mathf.Approximately(this.Stats.Defensiveness, 0f))
		{
			return false;
		}
		if (this.GetFact(global::BaseNpc.Facts.IsAggro) == 0 && (range == global::BaseNpc.EnemyRangeEnum.AggroRange || range == global::BaseNpc.EnemyRangeEnum.AttackRange))
		{
			float num = (range == global::BaseNpc.EnemyRangeEnum.AttackRange) ? 1f : this.Stats.Defensiveness;
			num = Mathf.Max(num, this.Stats.Hostility);
			if (UnityEngine.Time.realtimeSinceStartup > this.lastAggroChanceCalcTime + 5f)
			{
				this.lastAggroChanceResult = UnityEngine.Random.value;
				this.lastAggroChanceCalcTime = UnityEngine.Time.realtimeSinceStartup;
			}
			if (this.lastAggroChanceResult < num)
			{
				return this.StartAggro(this.Stats.DeaggroChaseTime);
			}
		}
		return false;
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0006F848 File Offset: 0x0006DA48
	public bool StartAggro(float timeout)
	{
		if (this.GetFact(global::BaseNpc.Facts.IsAggro) == 1)
		{
			return false;
		}
		this.SetFact(global::BaseNpc.Facts.IsAggro, 1, true, true);
		this.aggroTimeout = UnityEngine.Time.realtimeSinceStartup + timeout;
		return true;
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0006F870 File Offset: 0x0006DA70
	private void TickAggro()
	{
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x0006F874 File Offset: 0x0006DA74
	public bool StartEating(float timeout)
	{
		if (this.GetFact(global::BaseNpc.Facts.IsEating) == 1)
		{
			return false;
		}
		this.SetFact(global::BaseNpc.Facts.IsEating, 1, true, true);
		this.eatTimeout = UnityEngine.Time.realtimeSinceStartup + timeout;
		return true;
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x0006F89C File Offset: 0x0006DA9C
	private void TickEating()
	{
		if (this.GetFact(global::BaseNpc.Facts.IsEating) == 0)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.eatTimeout)
		{
			this.SetFact(global::BaseNpc.Facts.IsEating, 0, true, true);
		}
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0006F8C4 File Offset: 0x0006DAC4
	public bool WakeUpBlockMove(float timeout)
	{
		if (this.GetFact(global::BaseNpc.Facts.CanNotMove) == 1)
		{
			return false;
		}
		this.SetFact(global::BaseNpc.Facts.CanNotMove, 1, true, true);
		this.wakeUpBlockMoveTimeout = UnityEngine.Time.realtimeSinceStartup + timeout;
		return true;
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0006F8EC File Offset: 0x0006DAEC
	private void TickWakeUpBlockMove()
	{
		if (this.GetFact(global::BaseNpc.Facts.CanNotMove) == 0)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.wakeUpBlockMoveTimeout)
		{
			this.SetFact(global::BaseNpc.Facts.CanNotMove, 0, true, true);
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0006F914 File Offset: 0x0006DB14
	private void OnFactChanged(global::BaseNpc.Facts fact, byte oldValue, byte newValue)
	{
		if (fact <= global::BaseNpc.Facts.IsAggro)
		{
			switch (fact)
			{
			case global::BaseNpc.Facts.CanTargetEnemies:
				if (newValue == 1)
				{
					this.blockTargetingThisEnemy = null;
				}
				break;
			case global::BaseNpc.Facts.Health:
			case global::BaseNpc.Facts.IsTired:
				break;
			case global::BaseNpc.Facts.Speed:
				if (newValue == 0)
				{
					this.StopMoving();
					this.CurrentBehaviour = global::BaseNpc.Behaviour.Idle;
					return;
				}
				if (newValue != 1)
				{
					this.IsStopped = false;
					return;
				}
				this.IsStopped = false;
				this.CurrentBehaviour = global::BaseNpc.Behaviour.Wander;
				return;
			case global::BaseNpc.Facts.IsSleeping:
				if (newValue > 0)
				{
					this.CurrentBehaviour = global::BaseNpc.Behaviour.Sleep;
					this.SetFact(global::BaseNpc.Facts.CanTargetEnemies, 0, false, true);
					this.SetFact(global::BaseNpc.Facts.CanTargetFood, 0, true, true);
					return;
				}
				this.CurrentBehaviour = global::BaseNpc.Behaviour.Idle;
				this.SetFact(global::BaseNpc.Facts.CanTargetEnemies, 1, true, true);
				this.SetFact(global::BaseNpc.Facts.CanTargetFood, 1, true, true);
				this.WakeUpBlockMove(this.Stats.WakeupBlockMoveTime);
				this.TickSenses();
				return;
			default:
				if (fact != global::BaseNpc.Facts.IsAggro)
				{
					return;
				}
				if (newValue > 0)
				{
					this.CurrentBehaviour = global::BaseNpc.Behaviour.Attack;
					return;
				}
				this.BlockEnemyTargeting(this.Stats.DeaggroCooldown);
				return;
			}
		}
		else if (fact != global::BaseNpc.Facts.FoodRange)
		{
			if (fact != global::BaseNpc.Facts.IsEating)
			{
				return;
			}
			if (newValue == 0)
			{
				this.FoodTarget = null;
				return;
			}
		}
		else if (newValue == 0)
		{
			this.CurrentBehaviour = global::BaseNpc.Behaviour.Eat;
			return;
		}
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x0006FA1C File Offset: 0x0006DC1C
	public int TopologyPreference()
	{
		return (int)this.topologyPreference;
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x0006FA24 File Offset: 0x0006DC24
	public void UpdateDestination(Vector3 position)
	{
		if (this.IsStopped)
		{
			this.IsStopped = false;
		}
		if ((this.Destination - position).sqrMagnitude > 0.010000001f)
		{
			this.Destination = position;
		}
		this.ChaseTransform = null;
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x0006FA6C File Offset: 0x0006DC6C
	public void UpdateDestination(Transform tx)
	{
		this.IsStopped = false;
		this.ChaseTransform = tx;
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x0006FA7C File Offset: 0x0006DC7C
	public void StopMoving()
	{
		this.IsStopped = true;
		this.ChaseTransform = null;
		this.SetFact(global::BaseNpc.Facts.PathToTargetStatus, 0, true, true);
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x0006FA98 File Offset: 0x0006DC98
	public override void ApplyInheritedVelocity(Vector3 velocity)
	{
		this.ServerPosition = global::BaseNpc.GetNewNavPosWithVelocity(this, velocity);
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0006FAA8 File Offset: 0x0006DCA8
	public static Vector3 GetNewNavPosWithVelocity(global::BaseEntity ent, Vector3 velocity)
	{
		global::BaseEntity parentEntity = ent.GetParentEntity();
		if (parentEntity != null)
		{
			velocity = parentEntity.transform.InverseTransformDirection(velocity);
		}
		Vector3 targetPosition = ent.ServerPosition + velocity * UnityEngine.Time.fixedDeltaTime;
		NavMeshHit navMeshHit;
		NavMesh.Raycast(ent.ServerPosition, targetPosition, out navMeshHit, -1);
		if (!navMeshHit.position.IsNaNOrInfinity())
		{
			return navMeshHit.position;
		}
		return ent.ServerPosition;
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600141E RID: 5150 RVA: 0x0006FB18 File Offset: 0x0006DD18
	public override bool IsNpc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600141F RID: 5151 RVA: 0x0006FB1C File Offset: 0x0006DD1C
	// (set) Token: 0x06001420 RID: 5152 RVA: 0x0006FB24 File Offset: 0x0006DD24
	public bool IsDormant
	{
		get
		{
			return this._isDormant;
		}
		set
		{
			this._isDormant = value;
			if (this._isDormant)
			{
				this.StopMoving();
				this.Pause();
				return;
			}
			if (this.GetNavAgent == null || Rust.Ai.AiManager.nav_disable)
			{
				this.IsDormant = true;
				return;
			}
			this.Resume();
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06001421 RID: 5153 RVA: 0x0006FB70 File Offset: 0x0006DD70
	public float SecondsSinceLastSetDestination
	{
		get
		{
			return UnityEngine.Time.time - this.lastSetDestinationTime;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x0006FB80 File Offset: 0x0006DD80
	public float LastSetDestinationTime
	{
		get
		{
			return this.lastSetDestinationTime;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x06001423 RID: 5155 RVA: 0x0006FB88 File Offset: 0x0006DD88
	// (set) Token: 0x06001424 RID: 5156 RVA: 0x0006FBAC File Offset: 0x0006DDAC
	public Vector3 Destination
	{
		get
		{
			if (this.IsNavRunning())
			{
				return this.GetNavAgent.destination;
			}
			return this.Entity.ServerPosition;
		}
		set
		{
			if (this.IsNavRunning())
			{
				this.GetNavAgent.destination = value;
				this.lastSetDestinationTime = UnityEngine.Time.time;
			}
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x06001425 RID: 5157 RVA: 0x0006FBD0 File Offset: 0x0006DDD0
	// (set) Token: 0x06001426 RID: 5158 RVA: 0x0006FBE8 File Offset: 0x0006DDE8
	public bool IsStopped
	{
		get
		{
			return !this.IsNavRunning() || this.GetNavAgent.isStopped;
		}
		set
		{
			if (this.IsNavRunning())
			{
				if (value)
				{
					this.GetNavAgent.destination = this.ServerPosition;
				}
				this.GetNavAgent.isStopped = value;
			}
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x06001427 RID: 5159 RVA: 0x0006FC14 File Offset: 0x0006DE14
	// (set) Token: 0x06001428 RID: 5160 RVA: 0x0006FC2C File Offset: 0x0006DE2C
	public bool AutoBraking
	{
		get
		{
			return this.IsNavRunning() && this.GetNavAgent.autoBraking;
		}
		set
		{
			if (this.IsNavRunning())
			{
				this.GetNavAgent.autoBraking = value;
			}
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x06001429 RID: 5161 RVA: 0x0006FC44 File Offset: 0x0006DE44
	public bool HasPath
	{
		get
		{
			return this.IsNavRunning() && this.GetNavAgent.hasPath;
		}
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x0006FC5C File Offset: 0x0006DE5C
	public bool IsNavRunning()
	{
		return this.GetNavAgent != null && this.GetNavAgent.enabled && this.GetNavAgent.isOnNavMesh;
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x0006FC88 File Offset: 0x0006DE88
	public void Pause()
	{
		if (this.GetNavAgent != null && this.GetNavAgent.enabled)
		{
			this.GetNavAgent.enabled = false;
		}
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x0006FCB4 File Offset: 0x0006DEB4
	public void Resume()
	{
		if (!this.GetNavAgent.isOnNavMesh)
		{
			base.StartCoroutine(this.TryForceToNavmesh());
			return;
		}
		this.GetNavAgent.enabled = true;
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x0006FCE0 File Offset: 0x0006DEE0
	private IEnumerator TryForceToNavmesh()
	{
		yield return null;
		int numTries = 0;
		float waitForRetryTime = 1f;
		float maxDistanceMultiplier = 2f;
		if (SingletonComponent<global::DynamicNavMesh>.Instance != null)
		{
			while (SingletonComponent<global::DynamicNavMesh>.Instance.IsBuilding)
			{
				yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(waitForRetryTime);
				waitForRetryTime += 0.5f;
			}
		}
		waitForRetryTime = 1f;
		while (numTries < 4)
		{
			if (this.GetNavAgent.isOnNavMesh)
			{
				this.GetNavAgent.enabled = true;
				yield break;
			}
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(this.ServerPosition, out navMeshHit, this.GetNavAgent.height * maxDistanceMultiplier, this.GetNavAgent.areaMask))
			{
				this.ServerPosition = navMeshHit.position;
				this.GetNavAgent.Warp(this.ServerPosition);
				this.GetNavAgent.enabled = true;
				yield break;
			}
			yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(waitForRetryTime);
			maxDistanceMultiplier *= 1.5f;
			waitForRetryTime *= 1.5f;
			int num = numTries;
			numTries = num + 1;
		}
		Debug.LogWarningFormat("Failed to spawn {0} on a valid navmesh.", new object[]
		{
			base.name
		});
		base.DieInstantly();
		yield break;
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x0600142E RID: 5166 RVA: 0x0006FCF0 File Offset: 0x0006DEF0
	// (set) Token: 0x0600142F RID: 5167 RVA: 0x0006FCF8 File Offset: 0x0006DEF8
	public global::BaseEntity AttackTarget { get; set; }

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06001430 RID: 5168 RVA: 0x0006FD04 File Offset: 0x0006DF04
	// (set) Token: 0x06001431 RID: 5169 RVA: 0x0006FD0C File Offset: 0x0006DF0C
	public Rust.Ai.Memory.SeenInfo AttackTargetMemory { get; set; }

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06001432 RID: 5170 RVA: 0x0006FD18 File Offset: 0x0006DF18
	// (set) Token: 0x06001433 RID: 5171 RVA: 0x0006FD20 File Offset: 0x0006DF20
	public global::BaseEntity FoodTarget { get; set; }

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06001434 RID: 5172 RVA: 0x0006FD2C File Offset: 0x0006DF2C
	public global::BaseCombatEntity CombatTarget
	{
		get
		{
			return this.AttackTarget as global::BaseCombatEntity;
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06001435 RID: 5173 RVA: 0x0006FD3C File Offset: 0x0006DF3C
	// (set) Token: 0x06001436 RID: 5174 RVA: 0x0006FD44 File Offset: 0x0006DF44
	public Vector3 SpawnPosition { get; set; }

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06001437 RID: 5175 RVA: 0x0006FD50 File Offset: 0x0006DF50
	public float AttackTargetVisibleFor
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06001438 RID: 5176 RVA: 0x0006FD58 File Offset: 0x0006DF58
	public float TimeAtDestination
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06001439 RID: 5177 RVA: 0x0006FD60 File Offset: 0x0006DF60
	public global::BaseCombatEntity Entity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x0600143A RID: 5178 RVA: 0x0006FD64 File Offset: 0x0006DF64
	public NavMeshAgent GetNavAgent
	{
		get
		{
			if (base.isClient)
			{
				return null;
			}
			if (this.NavAgent == null)
			{
				this.NavAgent = base.GetComponent<NavMeshAgent>();
				if (this.NavAgent == null)
				{
					Debug.LogErrorFormat("{0} has no nav agent!", new object[]
					{
						base.name
					});
				}
			}
			return this.NavAgent;
		}
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x0006FDC4 File Offset: 0x0006DFC4
	public float GetWantsToAttack(global::BaseEntity target)
	{
		object obj = Interface.CallHook("IOnNpcTarget", this, target);
		if (obj is float)
		{
			return (float)obj;
		}
		return this.WantsToAttack(target);
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x0600143C RID: 5180 RVA: 0x0006FDF8 File Offset: 0x0006DFF8
	public global::BaseNpc.AiStatistics GetStats
	{
		get
		{
			return this.Stats;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x0600143D RID: 5181 RVA: 0x0006FE00 File Offset: 0x0006E000
	public float GetAttackRange
	{
		get
		{
			return this.AttackRange;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x0600143E RID: 5182 RVA: 0x0006FE08 File Offset: 0x0006E008
	public Vector3 GetAttackOffset
	{
		get
		{
			return this.AttackOffset;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x0600143F RID: 5183 RVA: 0x0006FE10 File Offset: 0x0006E010
	public float GetStamina
	{
		get
		{
			return this.Stamina.Level;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06001440 RID: 5184 RVA: 0x0006FE20 File Offset: 0x0006E020
	public float GetEnergy
	{
		get
		{
			return this.Energy.Level;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06001441 RID: 5185 RVA: 0x0006FE30 File Offset: 0x0006E030
	public float GetAttackCost
	{
		get
		{
			return this.AttackCost;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06001442 RID: 5186 RVA: 0x0006FE38 File Offset: 0x0006E038
	public float GetSleep
	{
		get
		{
			return this.Sleep;
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06001443 RID: 5187 RVA: 0x0006FE40 File Offset: 0x0006E040
	public Vector3 CurrentAimAngles
	{
		get
		{
			return base.transform.forward;
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06001444 RID: 5188 RVA: 0x0006FE50 File Offset: 0x0006E050
	public float GetStuckDuration
	{
		get
		{
			return this.stuckDuration;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06001445 RID: 5189 RVA: 0x0006FE58 File Offset: 0x0006E058
	public float GetLastStuckTime
	{
		get
		{
			return this.lastStuckTime;
		}
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x0006FE60 File Offset: 0x0006E060
	public bool BusyTimerActive()
	{
		return this.BusyTimer.IsActive;
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x0006FE70 File Offset: 0x0006E070
	public void SetBusyFor(float dur)
	{
		this.BusyTimer.Activate(dur, null);
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06001448 RID: 5192 RVA: 0x0006FE80 File Offset: 0x0006E080
	public Vector3 AttackPosition
	{
		get
		{
			return this.ServerPosition + base.transform.TransformDirection(this.AttackOffset);
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06001449 RID: 5193 RVA: 0x0006FEA0 File Offset: 0x0006E0A0
	public Vector3 CrouchedAttackPosition
	{
		get
		{
			return this.AttackPosition;
		}
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x0006FEA8 File Offset: 0x0006E0A8
	internal float WantsToAttack(global::BaseEntity target)
	{
		if (target == null)
		{
			return 0f;
		}
		if (this.CurrentBehaviour == global::BaseNpc.Behaviour.Sleep)
		{
			return 0f;
		}
		if (!target.HasAnyTrait(global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Human))
		{
			return 0f;
		}
		if (target.GetType() == base.GetType())
		{
			return 1f - this.Stats.Tolerance;
		}
		return 1f;
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600144B RID: 5195 RVA: 0x0006FF0C File Offset: 0x0006E10C
	public float currentBehaviorDuration
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600144C RID: 5196 RVA: 0x0006FF14 File Offset: 0x0006E114
	// (set) Token: 0x0600144D RID: 5197 RVA: 0x0006FF1C File Offset: 0x0006E11C
	public global::BaseNpc.Behaviour CurrentBehaviour { get; set; }

	// Token: 0x0600144E RID: 5198 RVA: 0x0006FF28 File Offset: 0x0006E128
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseNPC = Facepunch.Pool.Get<BaseNPC>();
		info.msg.baseNPC.flags = (int)this.aiFlags;
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x0006FF58 File Offset: 0x0006E158
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseNPC != null)
		{
			this.aiFlags = (global::BaseNpc.AiFlags)info.msg.baseNPC.flags;
		}
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0006FF84 File Offset: 0x0006E184
	public override float AntiHackVelocity()
	{
		return this.Stats.Speed;
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0006FF94 File Offset: 0x0006E194
	public bool HasAiFlag(global::BaseNpc.AiFlags f)
	{
		return (this.aiFlags & f) == f;
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x0006FFA4 File Offset: 0x0006E1A4
	public void SetAiFlag(global::BaseNpc.AiFlags f, bool set)
	{
		global::BaseNpc.AiFlags aiFlags = this.aiFlags;
		if (set)
		{
			this.aiFlags |= f;
		}
		else
		{
			this.aiFlags &= ~f;
		}
		if (aiFlags != this.aiFlags && base.isServer)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06001453 RID: 5203 RVA: 0x0006FFF0 File Offset: 0x0006E1F0
	// (set) Token: 0x06001454 RID: 5204 RVA: 0x0006FFFC File Offset: 0x0006E1FC
	public bool IsSitting
	{
		get
		{
			return this.HasAiFlag(global::BaseNpc.AiFlags.Sitting);
		}
		set
		{
			this.SetAiFlag(global::BaseNpc.AiFlags.Sitting, value);
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06001455 RID: 5205 RVA: 0x00070008 File Offset: 0x0006E208
	// (set) Token: 0x06001456 RID: 5206 RVA: 0x00070014 File Offset: 0x0006E214
	public bool IsChasing
	{
		get
		{
			return this.HasAiFlag(global::BaseNpc.AiFlags.Chasing);
		}
		set
		{
			this.SetAiFlag(global::BaseNpc.AiFlags.Chasing, value);
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06001457 RID: 5207 RVA: 0x00070020 File Offset: 0x0006E220
	// (set) Token: 0x06001458 RID: 5208 RVA: 0x0007002C File Offset: 0x0006E22C
	public bool IsSleeping
	{
		get
		{
			return this.HasAiFlag(global::BaseNpc.AiFlags.Sleeping);
		}
		set
		{
			this.SetAiFlag(global::BaseNpc.AiFlags.Sleeping, value);
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x00070038 File Offset: 0x0006E238
	public void InitFacts()
	{
		this.SetFact(global::BaseNpc.Facts.CanTargetEnemies, 1, true, true);
		this.SetFact(global::BaseNpc.Facts.CanTargetFood, 1, true, true);
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x00070050 File Offset: 0x0006E250
	public byte GetFact(global::BaseNpc.Facts fact)
	{
		return this.CurrentFacts[(int)fact];
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x0007005C File Offset: 0x0006E25C
	public void SetFact(global::BaseNpc.Facts fact, byte value, bool triggerCallback = true, bool onlyTriggerCallbackOnDiffValue = true)
	{
		byte b = this.CurrentFacts[(int)fact];
		this.CurrentFacts[(int)fact] = value;
		if (triggerCallback && value != b)
		{
			this.OnFactChanged(fact, b, value);
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0007008C File Offset: 0x0006E28C
	public global::BaseNpc.EnemyRangeEnum ToEnemyRangeEnum(float range)
	{
		if (range <= this.AttackRange)
		{
			return global::BaseNpc.EnemyRangeEnum.AttackRange;
		}
		if (range <= this.Stats.AggressionRange)
		{
			return global::BaseNpc.EnemyRangeEnum.AggroRange;
		}
		if (range >= this.Stats.DeaggroRange && this.GetFact(global::BaseNpc.Facts.IsAggro) > 0)
		{
			return global::BaseNpc.EnemyRangeEnum.OutOfRange;
		}
		if (range <= this.Stats.VisionRange)
		{
			return global::BaseNpc.EnemyRangeEnum.AwareRange;
		}
		return global::BaseNpc.EnemyRangeEnum.OutOfRange;
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x000700E0 File Offset: 0x0006E2E0
	public float GetActiveAggressionRangeSqr()
	{
		if (this.GetFact(global::BaseNpc.Facts.IsAggro) == 1)
		{
			return this.Stats.DeaggroRange * this.Stats.DeaggroRange;
		}
		return this.Stats.AggressionRange * this.Stats.AggressionRange;
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x0007011C File Offset: 0x0006E31C
	public global::BaseNpc.FoodRangeEnum ToFoodRangeEnum(float range)
	{
		if (range <= 0.5f)
		{
			return global::BaseNpc.FoodRangeEnum.EatRange;
		}
		if (range <= this.Stats.VisionRange)
		{
			return global::BaseNpc.FoodRangeEnum.AwareRange;
		}
		return global::BaseNpc.FoodRangeEnum.OutOfRange;
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x0007013C File Offset: 0x0006E33C
	public global::BaseNpc.AfraidRangeEnum ToAfraidRangeEnum(float range)
	{
		if (range <= this.Stats.AfraidRange)
		{
			return global::BaseNpc.AfraidRangeEnum.InAfraidRange;
		}
		return global::BaseNpc.AfraidRangeEnum.OutOfRange;
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x00070150 File Offset: 0x0006E350
	public global::BaseNpc.HealthEnum ToHealthEnum(float healthNormalized)
	{
		if (healthNormalized >= 0.75f)
		{
			return global::BaseNpc.HealthEnum.Fine;
		}
		if (healthNormalized >= 0.25f)
		{
			return global::BaseNpc.HealthEnum.Medium;
		}
		return global::BaseNpc.HealthEnum.Low;
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x00070168 File Offset: 0x0006E368
	public byte ToIsTired(float energyNormalized)
	{
		bool flag = this.GetFact(global::BaseNpc.Facts.IsSleeping) == 1;
		if (!flag && energyNormalized < 0.1f)
		{
			return 1;
		}
		if (flag && energyNormalized < 0.5f)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0007019C File Offset: 0x0006E39C
	public global::BaseNpc.SpeedEnum ToSpeedEnum(float speed)
	{
		if (speed <= 0.01f)
		{
			return global::BaseNpc.SpeedEnum.StandStill;
		}
		if (speed <= 0.18f)
		{
			return global::BaseNpc.SpeedEnum.Walk;
		}
		return global::BaseNpc.SpeedEnum.Run;
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x000701B4 File Offset: 0x0006E3B4
	public float ToSpeed(global::BaseNpc.SpeedEnum speed)
	{
		if (speed == global::BaseNpc.SpeedEnum.StandStill)
		{
			return 0f;
		}
		if (speed != global::BaseNpc.SpeedEnum.Walk)
		{
			return this.Stats.Speed;
		}
		return 0.18f * this.Stats.Speed;
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x000701E4 File Offset: 0x0006E3E4
	public byte GetPathStatus()
	{
		if (!this.IsNavRunning())
		{
			return 2;
		}
		return (byte)this.NavAgent.pathStatus;
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x000701FC File Offset: 0x0006E3FC
	public NavMeshPathStatus ToPathStatus(byte value)
	{
		return (NavMeshPathStatus)value;
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00070200 File Offset: 0x0006E400
	private void TickSenses()
	{
		if (global::BaseEntity.Query.Server == null || this.IsDormant)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.lastTickTime + this.SensesTickRate)
		{
			this.TickHearing();
			this.TickSmell();
			this.lastTickTime = UnityEngine.Time.realtimeSinceStartup;
		}
		if (!ConVar.AI.animal_ignore_food)
		{
			this.TickFoodAwareness();
		}
		this.UpdateSelfFacts();
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0007025C File Offset: 0x0006E45C
	private void TickHearing()
	{
		this.SetFact(global::BaseNpc.Facts.LoudNoiseNearby, 0, true, true);
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x0007026C File Offset: 0x0006E46C
	private void TickSmell()
	{
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00070270 File Offset: 0x0006E470
	private float DecisionMomentumPlayerTarget()
	{
		float num = UnityEngine.Time.time - this.playerTargetDecisionStartTime;
		if (num > 1f)
		{
			return 0f;
		}
		return num;
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x0007029C File Offset: 0x0006E49C
	private float DecisionMomentumAnimalTarget()
	{
		float num = UnityEngine.Time.time - this.animalTargetDecisionStartTime;
		if (num > 1f)
		{
			return 0f;
		}
		return num;
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x000702C8 File Offset: 0x0006E4C8
	private void TickFoodAwareness()
	{
		if (this.GetFact(global::BaseNpc.Facts.CanTargetFood) == 0)
		{
			this.FoodTarget = null;
			this.SetFact(global::BaseNpc.Facts.FoodRange, 2, true, true);
			return;
		}
		this.SelectFood();
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x000702F0 File Offset: 0x0006E4F0
	private void SelectFood()
	{
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x000702F4 File Offset: 0x0006E4F4
	private void SelectClosestFood()
	{
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x000702F8 File Offset: 0x0006E4F8
	private void UpdateSelfFacts()
	{
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x000702FC File Offset: 0x0006E4FC
	private byte IsMoving()
	{
		return (this.IsNavRunning() && this.NavAgent.hasPath && this.NavAgent.remainingDistance > this.NavAgent.stoppingDistance && !this.IsStuck && this.GetFact(global::BaseNpc.Facts.Speed) != 0) ? 1 : 0;
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0007034C File Offset: 0x0006E54C
	private static bool AiCaresAbout(global::BaseEntity ent)
	{
		if (ent is global::BasePlayer)
		{
			return true;
		}
		if (ent is global::BaseNpc)
		{
			return true;
		}
		if (!ConVar.AI.animal_ignore_food)
		{
			if (ent is global::WorldItem)
			{
				return true;
			}
			if (ent is global::BaseCorpse)
			{
				return true;
			}
			if (ent is global::CollectibleEntity)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x00070388 File Offset: 0x0006E588
	private static bool WithinVisionCone(global::BaseNpc npc, global::BaseEntity other)
	{
		if (Mathf.Approximately(npc.Stats.VisionCone, -1f))
		{
			return true;
		}
		Vector3 normalized = (other.ServerPosition - npc.ServerPosition).normalized;
		return Vector3.Dot(npc.transform.forward, normalized) >= npc.Stats.VisionCone;
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x000703EC File Offset: 0x0006E5EC
	public void SetTargetPathStatus(float pendingDelay = 0.05f)
	{
		if (this.isAlreadyCheckingPathPending)
		{
			return;
		}
		if (this.NavAgent.pathPending && this.numPathPendingAttempts < 10)
		{
			this.isAlreadyCheckingPathPending = true;
			base.Invoke(new Action(this.DelayedTargetPathStatus), pendingDelay);
			return;
		}
		this.numPathPendingAttempts = 0;
		this.accumPathPendingDelay = 0f;
		this.SetFact(global::BaseNpc.Facts.PathToTargetStatus, this.GetPathStatus(), true, true);
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x00070458 File Offset: 0x0006E658
	private void DelayedTargetPathStatus()
	{
		this.accumPathPendingDelay += 0.1f;
		this.isAlreadyCheckingPathPending = false;
		this.SetTargetPathStatus(this.accumPathPendingDelay);
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x00070480 File Offset: 0x0006E680
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.NavAgent == null)
		{
			this.NavAgent = base.GetComponent<NavMeshAgent>();
		}
		if (this.NavAgent != null)
		{
			this.NavAgent.updateRotation = false;
			this.NavAgent.updatePosition = false;
			if (!this.LegacyNavigation)
			{
				base.transform.gameObject.GetComponent<global::BaseNavigator>().Init(this, this.NavAgent);
			}
		}
		this.IsStuck = false;
		this.AgencyUpdateRequired = false;
		this.IsOnOffmeshLinkAndReachedNewCoord = false;
		base.InvokeRandomized(new Action(this.TickAi), 0.1f, 0.1f, 0.0050000004f);
		this.Sleep = UnityEngine.Random.Range(0.5f, 1f);
		this.Stamina.Level = UnityEngine.Random.Range(0.1f, 1f);
		this.Energy.Level = UnityEngine.Random.Range(0.5f, 1f);
		this.Hydration.Level = UnityEngine.Random.Range(0.5f, 1f);
		if (this.NewAI)
		{
			this.InitFacts();
			this.fleeHealthThresholdPercentage = this.Stats.HealthThresholdForFleeing;
		}
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x000705B0 File Offset: 0x0006E7B0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x000705B8 File Offset: 0x0006E7B8
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x000705C4 File Offset: 0x0006E7C4
	public override void OnDied(global::HitInfo hitInfo = null)
	{
		Assert.IsTrue(base.isServer, "OnDied called on client!");
		global::BaseCorpse baseCorpse = base.DropCorpse(this.CorpsePrefab.resourcePath, (global::BasePlayer.PlayerFlags)0, null);
		if (baseCorpse)
		{
			baseCorpse.Spawn();
			baseCorpse.TakeChildren(this);
		}
		base.Invoke(new Action(base.KillMessage), 0.5f);
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06001478 RID: 5240 RVA: 0x00070624 File Offset: 0x0006E824
	// (set) Token: 0x06001479 RID: 5241 RVA: 0x0007062C File Offset: 0x0006E82C
	public float TargetSpeed { get; set; }

	// Token: 0x0400066C RID: 1644
	public int agentTypeIndex;

	// Token: 0x0400066D RID: 1645
	public bool NewAI;

	// Token: 0x0400066E RID: 1646
	public bool LegacyNavigation = true;

	// Token: 0x0400066F RID: 1647
	public bool canSwim = true;

	// Token: 0x04000671 RID: 1649
	private Vector3 stepDirection;

	// Token: 0x04000674 RID: 1652
	private float maxFleeTime;

	// Token: 0x04000675 RID: 1653
	private float fleeHealthThresholdPercentage = 1f;

	// Token: 0x04000676 RID: 1654
	private float blockEnemyTargetingTimeout = float.NegativeInfinity;

	// Token: 0x04000677 RID: 1655
	private float blockFoodTargetingTimeout = float.NegativeInfinity;

	// Token: 0x04000678 RID: 1656
	private float aggroTimeout = float.NegativeInfinity;

	// Token: 0x04000679 RID: 1657
	private float lastAggroChanceResult;

	// Token: 0x0400067A RID: 1658
	private float lastAggroChanceCalcTime;

	// Token: 0x0400067B RID: 1659
	private const float aggroChanceRecalcTimeout = 5f;

	// Token: 0x0400067C RID: 1660
	private float eatTimeout = float.NegativeInfinity;

	// Token: 0x0400067D RID: 1661
	private float wakeUpBlockMoveTimeout = float.NegativeInfinity;

	// Token: 0x0400067E RID: 1662
	private global::BaseEntity blockTargetingThisEnemy;

	// Token: 0x0400067F RID: 1663
	[NonSerialized]
	public float waterDepth;

	// Token: 0x04000680 RID: 1664
	[NonSerialized]
	public bool swimming;

	// Token: 0x04000681 RID: 1665
	[NonSerialized]
	public bool wasSwimming;

	// Token: 0x04000682 RID: 1666
	private static readonly AnimationCurve speedFractionResponse = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04000683 RID: 1667
	private bool _traversingNavMeshLink;

	// Token: 0x04000684 RID: 1668
	private OffMeshLinkData _currentNavMeshLink;

	// Token: 0x04000685 RID: 1669
	private string _currentNavMeshLinkName;

	// Token: 0x04000686 RID: 1670
	private float _currentNavMeshLinkTraversalTime;

	// Token: 0x04000687 RID: 1671
	private float _currentNavMeshLinkTraversalTimeDelta;

	// Token: 0x04000688 RID: 1672
	private Quaternion _currentNavMeshLinkOrientation;

	// Token: 0x04000689 RID: 1673
	private Vector3 _currentNavMeshLinkEndPos;

	// Token: 0x0400068A RID: 1674
	public float nextAttackTime;

	// Token: 0x0400068B RID: 1675
	[global::InspectorFlags]
	[SerializeField]
	public TerrainTopology.Enum topologyPreference = TerrainTopology.Enum.Forest | TerrainTopology.Enum.Forestside;

	// Token: 0x0400068C RID: 1676
	[NonSerialized]
	public Transform ChaseTransform;

	// Token: 0x0400068D RID: 1677
	[Header("BaseNpc")]
	public global::GameObjectRef CorpsePrefab;

	// Token: 0x0400068E RID: 1678
	public global::BaseNpc.AiStatistics Stats;

	// Token: 0x0400068F RID: 1679
	public Vector3 AttackOffset;

	// Token: 0x04000690 RID: 1680
	public float AttackDamage = 20f;

	// Token: 0x04000691 RID: 1681
	public Rust.DamageType AttackDamageType = Rust.DamageType.Bite;

	// Token: 0x04000692 RID: 1682
	public float MinimumTargetHealthFraction;

	// Token: 0x04000693 RID: 1683
	[Tooltip("Stamina to use per attack")]
	public float AttackCost = 0.1f;

	// Token: 0x04000694 RID: 1684
	[Tooltip("How often can we attack")]
	public float AttackRate = 1f;

	// Token: 0x04000695 RID: 1685
	[Tooltip("Maximum Distance for an attack")]
	public float AttackRange = 1f;

	// Token: 0x04000696 RID: 1686
	public NavMeshAgent NavAgent;

	// Token: 0x04000697 RID: 1687
	public LayerMask movementMask = 1503731969;

	// Token: 0x04000698 RID: 1688
	public float stuckDuration;

	// Token: 0x04000699 RID: 1689
	public float lastStuckTime;

	// Token: 0x0400069A RID: 1690
	public float idleDuration;

	// Token: 0x0400069B RID: 1691
	private bool _isDormant;

	// Token: 0x0400069C RID: 1692
	private float lastSetDestinationTime;

	// Token: 0x040006A1 RID: 1697
	[NonSerialized]
	public global::StateTimer BusyTimer;

	// Token: 0x040006A2 RID: 1698
	[NonSerialized]
	public float Sleep;

	// Token: 0x040006A3 RID: 1699
	[NonSerialized]
	public global::VitalLevel Stamina;

	// Token: 0x040006A4 RID: 1700
	[NonSerialized]
	public global::VitalLevel Energy;

	// Token: 0x040006A5 RID: 1701
	[NonSerialized]
	public global::VitalLevel Hydration;

	// Token: 0x040006A7 RID: 1703
	[global::InspectorFlags]
	public global::BaseNpc.AiFlags aiFlags;

	// Token: 0x040006A8 RID: 1704
	[NonSerialized]
	public byte[] CurrentFacts = new byte[Enum.GetValues(typeof(global::BaseNpc.Facts)).Length];

	// Token: 0x040006A9 RID: 1705
	[Header("NPC Senses")]
	public int ForgetUnseenEntityTime = 10;

	// Token: 0x040006AA RID: 1706
	public float SensesTickRate = 0.5f;

	// Token: 0x040006AB RID: 1707
	[NonSerialized]
	public global::BaseEntity[] SensesResults = new global::BaseEntity[64];

	// Token: 0x040006AC RID: 1708
	private float lastTickTime;

	// Token: 0x040006AD RID: 1709
	public float playerTargetDecisionStartTime;

	// Token: 0x040006AE RID: 1710
	private float animalTargetDecisionStartTime;

	// Token: 0x040006AF RID: 1711
	private bool isAlreadyCheckingPathPending;

	// Token: 0x040006B0 RID: 1712
	private int numPathPendingAttempts;

	// Token: 0x040006B1 RID: 1713
	private float accumPathPendingDelay;

	// Token: 0x040006B2 RID: 1714
	public const float TickRate = 0.1f;

	// Token: 0x040006B3 RID: 1715
	private Vector3 lastStuckPos;

	// Token: 0x040006B4 RID: 1716
	private float nextFlinchTime;

	// Token: 0x020000F0 RID: 240
	public enum Behaviour
	{
		// Token: 0x040006B7 RID: 1719
		Idle,
		// Token: 0x040006B8 RID: 1720
		Wander,
		// Token: 0x040006B9 RID: 1721
		Attack,
		// Token: 0x040006BA RID: 1722
		Flee,
		// Token: 0x040006BB RID: 1723
		Eat,
		// Token: 0x040006BC RID: 1724
		Sleep,
		// Token: 0x040006BD RID: 1725
		RetreatingToCover
	}

	// Token: 0x020000F1 RID: 241
	[Flags]
	public enum AiFlags
	{
		// Token: 0x040006BF RID: 1727
		Sitting = 2,
		// Token: 0x040006C0 RID: 1728
		Chasing = 4,
		// Token: 0x040006C1 RID: 1729
		Sleeping = 8
	}

	// Token: 0x020000F2 RID: 242
	public enum Facts
	{
		// Token: 0x040006C3 RID: 1731
		HasEnemy,
		// Token: 0x040006C4 RID: 1732
		EnemyRange,
		// Token: 0x040006C5 RID: 1733
		CanTargetEnemies,
		// Token: 0x040006C6 RID: 1734
		Health,
		// Token: 0x040006C7 RID: 1735
		Speed,
		// Token: 0x040006C8 RID: 1736
		IsTired,
		// Token: 0x040006C9 RID: 1737
		IsSleeping,
		// Token: 0x040006CA RID: 1738
		IsAttackReady,
		// Token: 0x040006CB RID: 1739
		IsRoamReady,
		// Token: 0x040006CC RID: 1740
		IsAggro,
		// Token: 0x040006CD RID: 1741
		WantsToFlee,
		// Token: 0x040006CE RID: 1742
		IsHungry,
		// Token: 0x040006CF RID: 1743
		FoodRange,
		// Token: 0x040006D0 RID: 1744
		AttackedLately,
		// Token: 0x040006D1 RID: 1745
		LoudNoiseNearby,
		// Token: 0x040006D2 RID: 1746
		CanTargetFood,
		// Token: 0x040006D3 RID: 1747
		IsMoving,
		// Token: 0x040006D4 RID: 1748
		IsFleeing,
		// Token: 0x040006D5 RID: 1749
		IsEating,
		// Token: 0x040006D6 RID: 1750
		IsAfraid,
		// Token: 0x040006D7 RID: 1751
		AfraidRange,
		// Token: 0x040006D8 RID: 1752
		IsUnderHealthThreshold,
		// Token: 0x040006D9 RID: 1753
		CanNotMove,
		// Token: 0x040006DA RID: 1754
		PathToTargetStatus
	}

	// Token: 0x020000F3 RID: 243
	public enum EnemyRangeEnum : byte
	{
		// Token: 0x040006DC RID: 1756
		AttackRange,
		// Token: 0x040006DD RID: 1757
		AggroRange,
		// Token: 0x040006DE RID: 1758
		AwareRange,
		// Token: 0x040006DF RID: 1759
		OutOfRange
	}

	// Token: 0x020000F4 RID: 244
	public enum FoodRangeEnum : byte
	{
		// Token: 0x040006E1 RID: 1761
		EatRange,
		// Token: 0x040006E2 RID: 1762
		AwareRange,
		// Token: 0x040006E3 RID: 1763
		OutOfRange
	}

	// Token: 0x020000F5 RID: 245
	public enum AfraidRangeEnum : byte
	{
		// Token: 0x040006E5 RID: 1765
		InAfraidRange,
		// Token: 0x040006E6 RID: 1766
		OutOfRange
	}

	// Token: 0x020000F6 RID: 246
	public enum HealthEnum : byte
	{
		// Token: 0x040006E8 RID: 1768
		Fine,
		// Token: 0x040006E9 RID: 1769
		Medium,
		// Token: 0x040006EA RID: 1770
		Low
	}

	// Token: 0x020000F7 RID: 247
	public enum SpeedEnum : byte
	{
		// Token: 0x040006EC RID: 1772
		StandStill,
		// Token: 0x040006ED RID: 1773
		Walk,
		// Token: 0x040006EE RID: 1774
		Run
	}

	// Token: 0x020000F8 RID: 248
	[Serializable]
	public struct AiStatistics
	{
		// Token: 0x040006EF RID: 1775
		[Tooltip("Ai will be less likely to fight animals that are larger than them, and more likely to flee from them.")]
		[Range(0f, 1f)]
		public float Size;

		// Token: 0x040006F0 RID: 1776
		[Tooltip("How fast we can move")]
		public float Speed;

		// Token: 0x040006F1 RID: 1777
		[Tooltip("How fast can we accelerate")]
		public float Acceleration;

		// Token: 0x040006F2 RID: 1778
		[Tooltip("How fast can we turn around")]
		public float TurnSpeed;

		// Token: 0x040006F3 RID: 1779
		[Tooltip("Determines things like how near we'll allow other species to get")]
		[Range(0f, 1f)]
		public float Tolerance;

		// Token: 0x040006F4 RID: 1780
		[Tooltip("How far this NPC can see")]
		public float VisionRange;

		// Token: 0x040006F5 RID: 1781
		[Tooltip("Our vision cone for dot product - a value of -1 means we can see all around us, 0 = only infront ")]
		public float VisionCone;

		// Token: 0x040006F6 RID: 1782
		[Tooltip("NPCs use distance visibility to basically make closer enemies easier to detect than enemies further away")]
		public AnimationCurve DistanceVisibility;

		// Token: 0x040006F7 RID: 1783
		[Tooltip("How likely are we to be offensive without being threatened")]
		public float Hostility;

		// Token: 0x040006F8 RID: 1784
		[Tooltip("How likely are we to defend ourselves when attacked")]
		public float Defensiveness;

		// Token: 0x040006F9 RID: 1785
		[Tooltip("The range at which we will engage targets")]
		public float AggressionRange;

		// Token: 0x040006FA RID: 1786
		[Tooltip("The range at which an aggrified npc will disengage it's current target")]
		public float DeaggroRange;

		// Token: 0x040006FB RID: 1787
		[Tooltip("For how long will we chase a target until we give up")]
		public float DeaggroChaseTime;

		// Token: 0x040006FC RID: 1788
		[Tooltip("When we deaggro, how long do we wait until we can aggro again.")]
		public float DeaggroCooldown;

		// Token: 0x040006FD RID: 1789
		[Tooltip("The threshold of our health fraction where there's a chance that we want to flee")]
		public float HealthThresholdForFleeing;

		// Token: 0x040006FE RID: 1790
		[Tooltip("The chance that we will flee when our health threshold is triggered")]
		public float HealthThresholdFleeChance;

		// Token: 0x040006FF RID: 1791
		[Tooltip("When we flee, what is the minimum distance we should flee?")]
		public float MinFleeRange;

		// Token: 0x04000700 RID: 1792
		[Tooltip("When we flee, what is the maximum distance we should flee?")]
		public float MaxFleeRange;

		// Token: 0x04000701 RID: 1793
		[Tooltip("When we flee, what is the maximum time that can pass until we stop?")]
		public float MaxFleeTime;

		// Token: 0x04000702 RID: 1794
		[Tooltip("At what range we are afraid of a target that is in our Is Afraid Of list.")]
		public float AfraidRange;

		// Token: 0x04000703 RID: 1795
		[Tooltip("The family this npc belong to. Npcs in the same family will not attack each other.")]
		public global::BaseNpc.AiStatistics.FamilyEnum Family;

		// Token: 0x04000704 RID: 1796
		[Tooltip("List of the types of Npc that we are afraid of.")]
		public global::BaseNpc.AiStatistics.FamilyEnum[] IsAfraidOf;

		// Token: 0x04000705 RID: 1797
		[Tooltip("The minimum distance this npc will wander when idle.")]
		public float MinRoamRange;

		// Token: 0x04000706 RID: 1798
		[Tooltip("The maximum distance this npc will wander when idle.")]
		public float MaxRoamRange;

		// Token: 0x04000707 RID: 1799
		[Tooltip("The minimum amount of time between each time we seek a new roam destination (when idle)")]
		public float MinRoamDelay;

		// Token: 0x04000708 RID: 1800
		[Tooltip("The maximum amount of time between each time we seek a new roam destination (when idle)")]
		public float MaxRoamDelay;

		// Token: 0x04000709 RID: 1801
		[Tooltip("If an npc is mobile, they are allowed to move when idle.")]
		public bool IsMobile;

		// Token: 0x0400070A RID: 1802
		[Tooltip("In the range between min and max roam delay, we evaluate the random value through this curve")]
		public AnimationCurve RoamDelayDistribution;

		// Token: 0x0400070B RID: 1803
		[Tooltip("For how long do we remember that someone attacked us")]
		public float AttackedMemoryTime;

		// Token: 0x0400070C RID: 1804
		[Tooltip("How long should we block movement to make the wakeup animation not look whack?")]
		public float WakeupBlockMoveTime;

		// Token: 0x0400070D RID: 1805
		[Tooltip("The maximum water depth this npc willingly will walk into.")]
		public float MaxWaterDepth;

		// Token: 0x0400070E RID: 1806
		[Tooltip("The water depth at which they will start swimming.")]
		public float WaterLevelNeck;

		// Token: 0x0400070F RID: 1807
		public float WaterLevelNeckOffset;

		// Token: 0x04000710 RID: 1808
		[Tooltip("The range we consider using close range weapons.")]
		public float CloseRange;

		// Token: 0x04000711 RID: 1809
		[Tooltip("The range we consider using medium range weapons.")]
		public float MediumRange;

		// Token: 0x04000712 RID: 1810
		[Tooltip("The range we consider using long range weapons.")]
		public float LongRange;

		// Token: 0x04000713 RID: 1811
		[Tooltip("How long can we be out of range of our spawn point before we time out and make our way back home (when idle).")]
		public float OutOfRangeOfSpawnPointTimeout;

		// Token: 0x04000714 RID: 1812
		[Tooltip("If this is set to true, then a target must hold special markers (like IsHostile) for the target to be considered for aggressive action.")]
		public bool OnlyAggroMarkedTargets;

		// Token: 0x020000F9 RID: 249
		public enum FamilyEnum
		{
			// Token: 0x04000716 RID: 1814
			Bear,
			// Token: 0x04000717 RID: 1815
			Wolf,
			// Token: 0x04000718 RID: 1816
			Deer,
			// Token: 0x04000719 RID: 1817
			Boar,
			// Token: 0x0400071A RID: 1818
			Chicken,
			// Token: 0x0400071B RID: 1819
			Horse,
			// Token: 0x0400071C RID: 1820
			Zombie,
			// Token: 0x0400071D RID: 1821
			Scientist,
			// Token: 0x0400071E RID: 1822
			Murderer,
			// Token: 0x0400071F RID: 1823
			Player
		}
	}
}
