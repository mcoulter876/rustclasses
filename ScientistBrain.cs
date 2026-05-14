using System;
using UnityEngine;

// Token: 0x020004C8 RID: 1224
public class ScientistBrain : global::BaseAIBrain
{
	// Token: 0x06003AC0 RID: 15040 RVA: 0x0016A788 File Offset: 0x00168988
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::ScientistBrain.IdleState());
		base.AddState(new global::ScientistBrain.RoamState());
		base.AddState(new global::ScientistBrain.ChaseState());
		base.AddState(new global::ScientistBrain.CombatState());
		base.AddState(new global::ScientistBrain.TakeCoverState());
		base.AddState(new global::ScientistBrain.CoverState());
		base.AddState(new global::ScientistBrain.MountedState());
		base.AddState(new global::ScientistBrain.DismountedState());
		base.AddState(new global::BaseAIBrain.BaseFollowPathState());
		base.AddState(new global::BaseAIBrain.BaseNavigateHomeState());
		base.AddState(new global::ScientistBrain.CombatStationaryState());
		base.AddState(new global::BaseAIBrain.BaseMoveTorwardsState());
		base.AddState(new global::ScientistBrain.MoveToVector3State());
		base.AddState(new global::ScientistBrain.BlindedState());
		base.AddState(new global::ScientistBrain.KillSelfState());
		base.AddState(new global::ScientistBrain.MountAPC());
	}

	// Token: 0x06003AC1 RID: 15041 RVA: 0x0016A84C File Offset: 0x00168A4C
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::HumanPathFinder();
		((global::HumanPathFinder)base.PathFinder).Init(this.GetBaseEntity());
		global::ScientistBrain.Count++;
	}

	// Token: 0x06003AC2 RID: 15042 RVA: 0x0016A8A0 File Offset: 0x00168AA0
	public override void OnDestroy()
	{
		base.OnDestroy();
		global::ScientistBrain.Count--;
	}

	// Token: 0x06003AC3 RID: 15043 RVA: 0x0016A8B4 File Offset: 0x00168AB4
	public global::HumanNPC GetEntity()
	{
		return this.GetBaseEntity() as global::HumanNPC;
	}

	// Token: 0x06003AC4 RID: 15044 RVA: 0x0016A8C4 File Offset: 0x00168AC4
	protected override void OnStateChanged()
	{
		base.OnStateChanged();
		if (base.CurrentState != null)
		{
			global::AIState stateType = base.CurrentState.StateType;
			if (stateType <= global::AIState.Patrol)
			{
				if (stateType - global::AIState.Idle > 1 && stateType != global::AIState.Patrol)
				{
					goto IL_46;
				}
			}
			else if (stateType != global::AIState.FollowPath && stateType != global::AIState.Cooldown)
			{
				goto IL_46;
			}
			this.GetEntity().SetPlayerFlag(global::BasePlayer.PlayerFlags.Relaxed, true);
			return;
			IL_46:
			this.GetEntity().SetPlayerFlag(global::BasePlayer.PlayerFlags.Relaxed, false);
		}
	}

	// Token: 0x0400265F RID: 9823
	public static int Count;

	// Token: 0x020004C9 RID: 1225
	public class BlindedState : global::BaseAIBrain.BaseBlindedState
	{
		// Token: 0x06003AC6 RID: 15046 RVA: 0x0016A930 File Offset: 0x00168B30
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::HumanNPC humanNPC = entity as global::HumanNPC;
			humanNPC.SetDucked(false);
			humanNPC.Server_StartGesture(235662700U);
			brain.Navigator.SetDestination(brain.PathFinder.GetRandomPositionAround(entity.transform.position, 1f, 2.5f), global::BaseNavigator.NavigationSpeed.Slowest, 0f, 0f);
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x0016A994 File Offset: 0x00168B94
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
			if (entity.ToPlayer() != null)
			{
				entity.ToPlayer().Server_CancelGesture();
			}
		}
	}

	// Token: 0x020004CA RID: 1226
	public class ChaseState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AC9 RID: 15049 RVA: 0x0016A9CC File Offset: 0x00168BCC
		public ChaseState() : base(global::AIState.Chase)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0016A9E4 File Offset: 0x00168BE4
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x0016A9F4 File Offset: 0x00168BF4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			this.status = global::StateStatus.Running;
			this.nextPositionUpdateTime = 0f;
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x0016AA20 File Offset: 0x00168C20
		private void Stop()
		{
			this.brain.Navigator.Stop();
			this.brain.Navigator.ClearFacingDirectionOverride();
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x0016AA44 File Offset: 0x00168C44
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				return global::StateStatus.Error;
			}
			float num = Vector3.Distance(baseEntity.transform.position, entity.transform.position);
			if (brain.Senses.Memory.IsLOS(baseEntity) || num <= brain.Navigator.FaceTargetChaseDistance || base.TimeInState <= 5f)
			{
				brain.Navigator.SetFacingDirectionEntity(baseEntity);
			}
			else
			{
				brain.Navigator.ClearFacingDirectionOverride();
			}
			if (num <= 10f)
			{
				brain.Navigator.SetCurrentSpeed(global::BaseNavigator.NavigationSpeed.Normal);
			}
			else
			{
				brain.Navigator.SetCurrentSpeed(global::BaseNavigator.NavigationSpeed.Fast);
			}
			if (Time.time > this.nextPositionUpdateTime)
			{
				this.nextPositionUpdateTime = Time.time + UnityEngine.Random.Range(0.5f, 1f);
				Vector3 pos = entity.transform.position;
				global::AIInformationZone informationZone = (entity as global::HumanNPC).GetInformationZone(baseEntity.transform.position);
				bool flag = false;
				if (informationZone != null)
				{
					global::AIMovePoint bestMovePointNear = informationZone.GetBestMovePointNear(baseEntity, entity, 0f, brain.Navigator.BestMovementPointMaxDistance, true, entity, false, false);
					flag = (bestMovePointNear != null);
					if (!flag && brain.Navigator.CanPathFindToChaseTargetIfNoMovePoint)
					{
						float num2 = brain.Navigator.BestMovementPointMaxDistance * brain.Navigator.PathFindChaseLOSDistanceMultiplier;
						if (num <= num2 && Vector3.Distance(baseEntity.transform.position, brain.Events.Memory.Position.Get(4)) <= num2)
						{
							Vector3 vector = brain.transform.position;
							bool flag2 = false;
							for (int i = 0; i < brain.Navigator.PathFindChaseLOSAttemptCount; i++)
							{
								vector = brain.PathFinder.GetRandomPositionAround(baseEntity.transform.position, 1.5f, 7f) + Vector3.up;
								UnityEngine.Object x = baseEntity as global::BasePlayer;
								global::HumanNPC x2 = entity as global::HumanNPC;
								if (x != null && x2 != null)
								{
									flag2 = !Physics.Linecast(baseEntity.transform.position + Vector3.up, vector, 1218519297, QueryTriggerInteraction.Ignore);
								}
								if (flag2)
								{
									break;
								}
							}
							if (flag2)
							{
								pos = vector;
							}
							flag = flag2;
							this.nextPositionUpdateTime = Time.time + UnityEngine.Random.Range(5f, 8f);
						}
					}
					if (!flag && brain.Navigator.CanUseRandomMovePointIfNonFound)
					{
						bestMovePointNear = informationZone.GetBestMovePointNear(baseEntity, entity, 0f, brain.Navigator.BestMovementPointMaxDistance, true, entity, false, true);
						if (bestMovePointNear != null)
						{
							this.nextPositionUpdateTime = Time.time + 15f;
						}
						flag = true;
					}
					if (!flag)
					{
						if (brain.Navigator.CanPathFindToChaseTargetIfNoMovePoint)
						{
							bestMovePointNear = informationZone.GetBestMovePointNear(baseEntity, entity, 0f, brain.Navigator.BestMovementPointMaxDistance, true, entity, true, true);
						}
						else
						{
							bestMovePointNear = informationZone.GetBestMovePointNear(baseEntity, entity, 0f, brain.Navigator.BestMovementPointMaxDistance, true, entity, true, false);
						}
						flag = (bestMovePointNear != null);
					}
					if (bestMovePointNear)
					{
						bestMovePointNear.SetUsedBy(entity, 5f);
						pos = brain.PathFinder.GetRandomPositionAround(bestMovePointNear.transform.position, 0f, bestMovePointNear.radius - 0.3f);
					}
				}
				if (!flag)
				{
					return global::StateStatus.Error;
				}
				if (num < 10f)
				{
					brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f);
				}
				else
				{
					brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
				}
			}
			if (brain.Navigator.Moving)
			{
				return global::StateStatus.Running;
			}
			return global::StateStatus.Finished;
		}

		// Token: 0x04002660 RID: 9824
		private global::StateStatus status = global::StateStatus.Error;

		// Token: 0x04002661 RID: 9825
		private float nextPositionUpdateTime;
	}

	// Token: 0x020004CB RID: 1227
	public class CombatState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003ACE RID: 15054 RVA: 0x0016AE08 File Offset: 0x00169008
		public CombatState() : base(global::AIState.Combat)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x0016AE18 File Offset: 0x00169018
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.combatStartPosition = entity.transform.position;
			this.FaceTarget();
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x0016AE3C File Offset: 0x0016903C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			(entity as global::HumanNPC).SetDucked(false);
			brain.Navigator.ClearFacingDirectionOverride();
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x0016AE60 File Offset: 0x00169060
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::HumanNPC humanNPC = entity as global::HumanNPC;
			this.FaceTarget();
			if (Time.time > this.nextActionTime)
			{
				if (UnityEngine.Random.Range(0, 3) == 1)
				{
					this.nextActionTime = Time.time + UnityEngine.Random.Range(1f, 2f);
					humanNPC.SetDucked(true);
					brain.Navigator.Stop();
				}
				else
				{
					this.nextActionTime = Time.time + UnityEngine.Random.Range(2f, 3f);
					humanNPC.SetDucked(false);
					brain.Navigator.SetDestination(brain.PathFinder.GetRandomPositionAround(this.combatStartPosition, 1f, 2f), global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f);
				}
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x0016AF24 File Offset: 0x00169124
		private void FaceTarget()
		{
			global::BaseEntity baseEntity = this.brain.Events.Memory.Entity.Get(this.brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.brain.Navigator.ClearFacingDirectionOverride();
				return;
			}
			this.brain.Navigator.SetFacingDirectionEntity(baseEntity);
		}

		// Token: 0x04002662 RID: 9826
		private float nextActionTime;

		// Token: 0x04002663 RID: 9827
		private Vector3 combatStartPosition;
	}

	// Token: 0x020004CC RID: 1228
	public class CombatStationaryState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AD3 RID: 15059 RVA: 0x0016AF88 File Offset: 0x00169188
		public CombatStationaryState() : base(global::AIState.CombatStationary)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x0016AF9C File Offset: 0x0016919C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x0016AFB4 File Offset: 0x001691B4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				brain.Navigator.SetFacingDirectionEntity(baseEntity);
			}
			else
			{
				brain.Navigator.ClearFacingDirectionOverride();
			}
			return global::StateStatus.Running;
		}
	}

	// Token: 0x020004CD RID: 1229
	public class CoverState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AD6 RID: 15062 RVA: 0x0016B010 File Offset: 0x00169210
		public CoverState() : base(global::AIState.Cover)
		{
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x0016B01C File Offset: 0x0016921C
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::HumanNPC humanNPC = entity as global::HumanNPC;
			humanNPC.SetDucked(true);
			global::AIPoint aipoint = brain.Events.Memory.AIPoint.Get(4);
			if (aipoint != null)
			{
				aipoint.SetUsedBy(entity);
			}
			if (humanNPC.healthFraction <= brain.HealBelowHealthFraction && UnityEngine.Random.Range(0f, 1f) <= brain.HealChance)
			{
				global::Item item = humanNPC.FindHealingItem();
				if (item != null)
				{
					global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
					if (baseEntity == null || (!brain.Senses.Memory.IsLOS(baseEntity) && Vector3.Distance(entity.transform.position, baseEntity.transform.position) >= 5f))
					{
						humanNPC.UseHealingItem(item);
					}
				}
			}
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x0016B100 File Offset: 0x00169300
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			(entity as global::HumanNPC).SetDucked(false);
			brain.Navigator.ClearFacingDirectionOverride();
			global::AIPoint aipoint = brain.Events.Memory.AIPoint.Get(4);
			if (aipoint != null)
			{
				aipoint.ClearIfUsedBy(entity);
			}
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x0016B154 File Offset: 0x00169354
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::HumanNPC humanNPC = entity as global::HumanNPC;
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			float num = humanNPC.AmmoFractionRemaining();
			if (num == 0f || (baseEntity != null && !brain.Senses.Memory.IsLOS(baseEntity) && num < 0.25f))
			{
				humanNPC.AttemptReload();
			}
			if (baseEntity != null)
			{
				brain.Navigator.SetFacingDirectionEntity(baseEntity);
			}
			return global::StateStatus.Running;
		}
	}

	// Token: 0x020004CE RID: 1230
	public class DismountedState : global::BaseAIBrain.BaseDismountedState
	{
		// Token: 0x06003ADA RID: 15066 RVA: 0x0016B1EC File Offset: 0x001693EC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			global::AIInformationZone informationZone = (entity as global::HumanNPC).GetInformationZone(entity.transform.position);
			if (informationZone == null)
			{
				return;
			}
			global::AICoverPoint bestCoverPoint = informationZone.GetBestCoverPoint(entity.transform.position, entity.transform.position, 25f, 50f, entity, true);
			if (bestCoverPoint)
			{
				bestCoverPoint.SetUsedBy(entity, 10f);
			}
			Vector3 pos = (bestCoverPoint == null) ? entity.transform.position : bestCoverPoint.transform.position;
			if (brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f))
			{
				this.status = global::StateStatus.Running;
			}
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x0016B2B4 File Offset: 0x001694B4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			if (brain.Navigator.Moving)
			{
				return global::StateStatus.Running;
			}
			return global::StateStatus.Finished;
		}

		// Token: 0x04002664 RID: 9828
		private global::StateStatus status = global::StateStatus.Error;
	}

	// Token: 0x020004CF RID: 1231
	public class IdleState : global::BaseAIBrain.BaseIdleState
	{
	}

	// Token: 0x020004D0 RID: 1232
	public class KillSelfState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003ADE RID: 15070 RVA: 0x0016B2F8 File Offset: 0x001694F8
		public KillSelfState() : base(global::AIState.KillSelf)
		{
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x0016B304 File Offset: 0x00169504
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			entity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x020004D1 RID: 1233
	public class MountAPC : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AE0 RID: 15072 RVA: 0x0016B318 File Offset: 0x00169518
		public MountAPC() : base(global::AIState.MountAPC)
		{
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x0016B324 File Offset: 0x00169524
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BradleyAPC bradleyAPC = brain.Events.Memory.Entity.Get(7) as global::BradleyAPC;
			if (bradleyAPC != null)
			{
				bradleyAPC.OnScientistMounted(entity as global::ScientistNPC);
			}
			entity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x020004D2 RID: 1234
	public class MountedState : global::BaseAIBrain.BaseMountedState
	{
	}

	// Token: 0x020004D3 RID: 1235
	public class MoveToVector3State : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AE3 RID: 15075 RVA: 0x0016B37C File Offset: 0x0016957C
		public MoveToVector3State() : base(global::AIState.MoveToVector3)
		{
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x0016B388 File Offset: 0x00169588
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x0016B398 File Offset: 0x00169598
		private void Stop()
		{
			this.brain.Navigator.Stop();
			this.brain.Navigator.ClearFacingDirectionOverride();
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x0016B3BC File Offset: 0x001695BC
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			Vector3 pos = brain.Events.Memory.Position.Get(7);
			if (!brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Fast, 0.5f, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}
	}

	// Token: 0x020004D4 RID: 1236
	public class RoamState : global::BaseAIBrain.BaseRoamState
	{
		// Token: 0x06003AE7 RID: 15079 RVA: 0x0016B418 File Offset: 0x00169618
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
			this.ClearRoamPointUsage(entity);
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x0016B430 File Offset: 0x00169630
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			this.ClearRoamPointUsage(entity);
			if (brain.PathFinder == null)
			{
				return;
			}
			this.status = global::StateStatus.Error;
			this.roamPoint = brain.PathFinder.GetBestRoamPoint(this.GetRoamAnchorPosition(), entity.transform.position, (entity as global::HumanNPC).eyes.BodyForward(), brain.Navigator.MaxRoamDistanceFromHome, brain.Navigator.BestRoamPointMaxDistance);
			if (this.roamPoint != null)
			{
				if (brain.Navigator.SetDestination(this.roamPoint.transform.position, global::BaseNavigator.NavigationSpeed.Slow, 0f, 0f))
				{
					this.roamPoint.SetUsedBy(entity);
					this.status = global::StateStatus.Running;
					return;
				}
				this.roamPoint.SetUsedBy(entity, 600f);
			}
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x0016B508 File Offset: 0x00169708
		private void ClearRoamPointUsage(global::BaseEntity entity)
		{
			if (this.roamPoint != null)
			{
				this.roamPoint.ClearIfUsedBy(entity);
				this.roamPoint = null;
			}
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x0016B52C File Offset: 0x0016972C
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x0016B540 File Offset: 0x00169740
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			if (brain.Navigator.Moving)
			{
				return global::StateStatus.Running;
			}
			this.PickGoodLookDirection();
			return global::StateStatus.Finished;
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x0016B568 File Offset: 0x00169768
		private void PickGoodLookDirection()
		{
		}

		// Token: 0x04002665 RID: 9829
		private global::StateStatus status = global::StateStatus.Error;

		// Token: 0x04002666 RID: 9830
		private global::AIMovePoint roamPoint;
	}

	// Token: 0x020004D5 RID: 1237
	public class TakeCoverState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003AEE RID: 15086 RVA: 0x0016B57C File Offset: 0x0016977C
		public TakeCoverState() : base(global::AIState.TakeCover)
		{
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x0016B590 File Offset: 0x00169790
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Running;
			if (!this.StartMovingToCover(entity as global::HumanNPC))
			{
				this.status = global::StateStatus.Error;
			}
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x0016B5B8 File Offset: 0x001697B8
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
			this.ClearCoverPointUsage(entity);
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x0016B5D4 File Offset: 0x001697D4
		private void ClearCoverPointUsage(global::BaseEntity entity)
		{
			global::AIPoint aipoint = this.brain.Events.Memory.AIPoint.Get(4);
			if (aipoint != null)
			{
				aipoint.ClearIfUsedBy(entity);
			}
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x0016B610 File Offset: 0x00169810
		private bool StartMovingToCover(global::HumanNPC entity)
		{
			this.coverFromEntity = this.brain.Events.Memory.Entity.Get(this.brain.Events.CurrentInputMemorySlot);
			Vector3 hideFromPosition = this.coverFromEntity ? this.coverFromEntity.transform.position : (entity.transform.position + entity.LastAttackedDir * 30f);
			global::AIInformationZone informationZone = entity.GetInformationZone(entity.transform.position);
			if (informationZone == null)
			{
				return false;
			}
			float minRange = (entity.SecondsSinceAttacked < 2f) ? 2f : 0f;
			float bestCoverPointMaxDistance = this.brain.Navigator.BestCoverPointMaxDistance;
			global::AICoverPoint bestCoverPoint = informationZone.GetBestCoverPoint(entity.transform.position, hideFromPosition, minRange, bestCoverPointMaxDistance, entity, true);
			if (bestCoverPoint == null)
			{
				return false;
			}
			Vector3 position = bestCoverPoint.transform.position;
			if (!this.brain.Navigator.SetDestination(position, global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f))
			{
				return false;
			}
			this.FaceCoverFromEntity();
			this.brain.Events.Memory.AIPoint.Set(bestCoverPoint, 4);
			bestCoverPoint.SetUsedBy(entity);
			return true;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x0016B754 File Offset: 0x00169954
		public override void DrawGizmos()
		{
			base.DrawGizmos();
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x0016B75C File Offset: 0x0016995C
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			this.FaceCoverFromEntity();
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			if (brain.Navigator.Moving)
			{
				return global::StateStatus.Running;
			}
			return global::StateStatus.Finished;
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x0016B790 File Offset: 0x00169990
		private void FaceCoverFromEntity()
		{
			this.coverFromEntity = this.brain.Events.Memory.Entity.Get(this.brain.Events.CurrentInputMemorySlot);
			if (this.coverFromEntity == null)
			{
				return;
			}
			this.brain.Navigator.SetFacingDirectionEntity(this.coverFromEntity);
		}

		// Token: 0x04002667 RID: 9831
		private global::StateStatus status = global::StateStatus.Error;

		// Token: 0x04002668 RID: 9832
		private global::BaseEntity coverFromEntity;
	}
}
