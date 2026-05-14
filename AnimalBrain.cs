using System;
using UnityEngine;

// Token: 0x020004A8 RID: 1192
public class AnimalBrain : global::BaseAIBrain
{
	// Token: 0x060039BC RID: 14780 RVA: 0x00166AB4 File Offset: 0x00164CB4
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::AnimalBrain.IdleState());
		base.AddState(new global::AnimalBrain.MoveTowardsState());
		base.AddState(new global::AnimalBrain.FleeState());
		base.AddState(new global::AnimalBrain.RoamState());
		base.AddState(new global::AnimalBrain.AttackState());
		base.AddState(new global::BaseAIBrain.BaseSleepState());
		base.AddState(new global::AnimalBrain.ChaseState());
		base.AddState(new global::BaseAIBrain.BaseCooldownState());
		base.AddState(new global::AnimalBrain.MoveToPointState());
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x00166B2C File Offset: 0x00164D2C
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::BasePathFinder();
		global::AnimalBrain.Count++;
	}

	// Token: 0x060039BE RID: 14782 RVA: 0x00166B60 File Offset: 0x00164D60
	public override void OnDestroy()
	{
		base.OnDestroy();
		global::AnimalBrain.Count--;
	}

	// Token: 0x060039BF RID: 14783 RVA: 0x00166B74 File Offset: 0x00164D74
	public global::BaseAnimalNPC GetEntity()
	{
		return this.GetBaseEntity() as global::BaseAnimalNPC;
	}

	// Token: 0x040025E9 RID: 9705
	public static int Count;

	// Token: 0x040025EA RID: 9706
	public static global::BaseNavigator.NavigationSpeed ControlTestAnimalSpeed = global::BaseNavigator.NavigationSpeed.Fast;

	// Token: 0x020004A9 RID: 1193
	public class AttackState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x060039C2 RID: 14786 RVA: 0x00166B94 File Offset: 0x00164D94
		public AttackState() : base(global::AIState.Attack)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x00166BA8 File Offset: 0x00164DA8
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.attack = (entity as global::IAIAttack);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && basePlayer.IsDead())
			{
				this.StopAttacking();
				return;
			}
			if (baseEntity != null && baseEntity.Health() > 0f)
			{
				global::BaseCombatEntity target = baseEntity as global::BaseCombatEntity;
				Vector3 aimDirection = global::AnimalBrain.AttackState.GetAimDirection(entity as global::BaseCombatEntity, target);
				brain.Navigator.SetFacingDirectionOverride(aimDirection);
				if (this.attack.CanAttack(baseEntity))
				{
					this.StartAttacking(baseEntity);
				}
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x00166C78 File Offset: 0x00164E78
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
			brain.Navigator.Stop();
			this.StopAttacking();
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x00166CA0 File Offset: 0x00164EA0
		private void StopAttacking()
		{
			this.attack.StopAttacking();
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x00166CB0 File Offset: 0x00164EB0
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (this.attack == null)
			{
				return global::StateStatus.Error;
			}
			if (baseEntity == null)
			{
				brain.Navigator.ClearFacingDirectionOverride();
				this.StopAttacking();
				return global::StateStatus.Finished;
			}
			if (baseEntity.Health() <= 0f)
			{
				this.StopAttacking();
				return global::StateStatus.Finished;
			}
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && basePlayer.IsDead())
			{
				this.StopAttacking();
				return global::StateStatus.Finished;
			}
			global::BaseVehicle baseVehicle = (basePlayer != null) ? basePlayer.GetMountedVehicle() : null;
			if (baseVehicle != null && baseVehicle is global::BaseModularVehicle)
			{
				this.StopAttacking();
				return global::StateStatus.Error;
			}
			if (brain.Senses.ignoreSafeZonePlayers && basePlayer != null && basePlayer.InSafeZone())
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0.25f, (baseEntity is global::BasePlayer && this.attack != null) ? this.attack.EngagementRange() : 0f))
			{
				return global::StateStatus.Error;
			}
			global::BaseCombatEntity target = baseEntity as global::BaseCombatEntity;
			Vector3 aimDirection = global::AnimalBrain.AttackState.GetAimDirection(entity as global::BaseCombatEntity, target);
			brain.Navigator.SetFacingDirectionOverride(aimDirection);
			if (this.attack.CanAttack(baseEntity))
			{
				this.StartAttacking(baseEntity);
			}
			else
			{
				this.StopAttacking();
			}
			return global::StateStatus.Running;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x00166E14 File Offset: 0x00165014
		private static Vector3 GetAimDirection(global::BaseCombatEntity from, global::BaseCombatEntity target)
		{
			if (!(from == null) && !(target == null))
			{
				return Vector3Ex.Direction2D(target.transform.position, from.transform.position);
			}
			if (!(from != null))
			{
				return Vector3.forward;
			}
			return from.transform.forward;
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x00166E6C File Offset: 0x0016506C
		private void StartAttacking(global::BaseEntity entity)
		{
			this.attack.StartAttacking(entity);
		}

		// Token: 0x040025EB RID: 9707
		private global::IAIAttack attack;
	}

	// Token: 0x020004AA RID: 1194
	public class ChaseState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x060039C9 RID: 14793 RVA: 0x00166E7C File Offset: 0x0016507C
		public ChaseState() : base(global::AIState.Chase)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x00166E8C File Offset: 0x0016508C
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.attack = (entity as global::IAIAttack);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x00166EFC File Offset: 0x001650FC
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x00166F0C File Offset: 0x0016510C
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x00166F20 File Offset: 0x00165120
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.Stop();
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0.25f, (baseEntity is global::BasePlayer && this.attack != null) ? this.attack.EngagementRange() : 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x040025EC RID: 9708
		private global::IAIAttack attack;
	}

	// Token: 0x020004AB RID: 1195
	public class FleeState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x060039CE RID: 14798 RVA: 0x00166FBC File Offset: 0x001651BC
		public FleeState() : base(global::AIState.Flee)
		{
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x00166FD4 File Offset: 0x001651D4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				this.stopFleeDistance = UnityEngine.Random.Range(80f, 100f) + Mathf.Clamp(Vector3Ex.Distance2D(brain.Navigator.transform.position, baseEntity.transform.position), 0f, 50f);
			}
			this.FleeFrom(brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot), entity);
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x00167080 File Offset: 0x00165280
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x00167090 File Offset: 0x00165290
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x001670A4 File Offset: 0x001652A4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				return global::StateStatus.Finished;
			}
			if (Vector3Ex.Distance2D(brain.Navigator.transform.position, baseEntity.transform.position) >= this.stopFleeDistance)
			{
				return global::StateStatus.Finished;
			}
			if ((brain.Navigator.UpdateIntervalElapsed(this.nextInterval) || !brain.Navigator.Moving) && !this.FleeFrom(baseEntity, entity))
			{
				return global::StateStatus.Error;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x00167144 File Offset: 0x00165344
		private bool FleeFrom(global::BaseEntity fleeFromEntity, global::BaseEntity thisEntity)
		{
			if (thisEntity == null || fleeFromEntity == null)
			{
				return false;
			}
			this.nextInterval = UnityEngine.Random.Range(3f, 6f);
			Vector3 pos;
			if (!this.brain.PathFinder.GetBestFleePosition(this.brain.Navigator, this.brain.Senses, fleeFromEntity, this.brain.Events.Memory.Position.Get(4), 50f, 100f, out pos))
			{
				return false;
			}
			bool flag = this.brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			if (!flag)
			{
				this.Stop();
			}
			return flag;
		}

		// Token: 0x040025ED RID: 9709
		private float nextInterval = 2f;

		// Token: 0x040025EE RID: 9710
		private float stopFleeDistance;
	}

	// Token: 0x020004AC RID: 1196
	public class IdleState : global::BaseAIBrain.BaseIdleState
	{
		// Token: 0x060039D4 RID: 14804 RVA: 0x001671F4 File Offset: 0x001653F4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.FaceNewDirection(entity);
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x00167208 File Offset: 0x00165408
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x00167220 File Offset: 0x00165420
		private void FaceNewDirection(global::BaseEntity entity)
		{
			if (UnityEngine.Random.Range(0, 100) <= this.turnChance)
			{
				Vector3 position = entity.transform.position;
				Vector3 normalized = (global::BasePathFinder.GetPointOnCircle(position, 1f, UnityEngine.Random.Range(0f, 594f)) - position).normalized;
				this.brain.Navigator.SetFacingDirectionOverride(normalized);
			}
			this.nextTurnTime = Time.realtimeSinceStartup + UnityEngine.Random.Range(this.minTurnTime, this.maxTurnTime);
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x001672A0 File Offset: 0x001654A0
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (Time.realtimeSinceStartup >= this.nextTurnTime)
			{
				this.FaceNewDirection(entity);
			}
			return global::StateStatus.Running;
		}

		// Token: 0x040025EF RID: 9711
		private float nextTurnTime;

		// Token: 0x040025F0 RID: 9712
		private float minTurnTime = 10f;

		// Token: 0x040025F1 RID: 9713
		private float maxTurnTime = 20f;

		// Token: 0x040025F2 RID: 9714
		private int turnChance = 33;
	}

	// Token: 0x020004AD RID: 1197
	public class MoveToPointState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x060039D9 RID: 14809 RVA: 0x001672EC File Offset: 0x001654EC
		public MoveToPointState() : base(global::AIState.MoveToPoint)
		{
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x001672F8 File Offset: 0x001654F8
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BaseNavigator navigator = brain.Navigator;
			this.originalStopDistance = navigator.StoppingDistance;
			navigator.StoppingDistance = 0.5f;
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x0016732C File Offset: 0x0016552C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.StoppingDistance = this.originalStopDistance;
			this.Stop();
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x00167350 File Offset: 0x00165550
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x00167364 File Offset: 0x00165564
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			Vector3 pos = brain.Events.Memory.Position.Get(6);
			if (!brain.Navigator.SetDestination(pos, global::AnimalBrain.ControlTestAnimalSpeed, 0f, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x040025F3 RID: 9715
		private float originalStopDistance;
	}

	// Token: 0x020004AE RID: 1198
	public class MoveTowardsState : global::BaseAIBrain.BaseMoveTorwardsState
	{
	}

	// Token: 0x020004AF RID: 1199
	public class RoamState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x060039DF RID: 14815 RVA: 0x001673CC File Offset: 0x001655CC
		public RoamState() : base(global::AIState.Roam)
		{
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x001673DC File Offset: 0x001655DC
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x001673EC File Offset: 0x001655EC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			Vector3 vector;
			if (brain.InGroup() && !brain.IsGroupLeader)
			{
				vector = brain.Events.Memory.Position.Get(5);
				vector = global::BasePathFinder.GetPointOnCircle(vector, UnityEngine.Random.Range(2f, 7f), UnityEngine.Random.Range(0f, 359f));
			}
			else
			{
				vector = brain.PathFinder.GetBestRoamPosition(brain.Navigator, this.GetRoamAnchorPosition(), brain.Events.Memory.Position.Get(4), this.GetRoamPointMinDistance(), this.GetRoamPointMaxDistance());
			}
			if (brain.Navigator.SetDestination(vector, global::BaseNavigator.NavigationSpeed.Slow, 0f, 0f))
			{
				if (brain.InGroup() && brain.IsGroupLeader)
				{
					brain.SetGroupRoamRootPosition(vector);
				}
				this.status = global::StateStatus.Running;
				return;
			}
			this.status = global::StateStatus.Error;
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x001674E0 File Offset: 0x001656E0
		public virtual Vector3 GetRoamAnchorPosition()
		{
			if (this.brain.Navigator.MaxRoamDistanceFromHome > -1f)
			{
				return this.brain.Events.Memory.Position.Get(4);
			}
			return this.brain.Navigator.transform.position;
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x00167538 File Offset: 0x00165738
		public virtual float GetRoamPointMinDistance()
		{
			if (this.brain.Navigator.MaxRoamDistanceFromHome > -1f)
			{
				return 5f;
			}
			return 20f;
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x0016755C File Offset: 0x0016575C
		public virtual float GetRoamPointMaxDistance()
		{
			if (this.brain.Navigator.MaxRoamDistanceFromHome > -1f)
			{
				return this.brain.Navigator.MaxRoamDistanceFromHome;
			}
			return this.brain.Navigator.BestRoamPointMaxDistance;
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x00167598 File Offset: 0x00165798
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x001675AC File Offset: 0x001657AC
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

		// Token: 0x040025F4 RID: 9716
		private global::StateStatus status = global::StateStatus.Error;
	}
}
