using System;
using ConVar;
using UnityEngine;

// Token: 0x020004E0 RID: 1248
public class ScarecrowBrain : global::BaseAIBrain
{
	// Token: 0x06003B5A RID: 15194 RVA: 0x0016CCA4 File Offset: 0x0016AEA4
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::BaseAIBrain.BaseIdleState());
		base.AddState(new global::ScarecrowBrain.ChaseState());
		base.AddState(new global::ScarecrowBrain.AttackState());
		base.AddState(new global::ScarecrowBrain.RoamState());
		base.AddState(new global::BaseAIBrain.BaseFleeState());
	}

	// Token: 0x06003B5B RID: 15195 RVA: 0x0016CCE4 File Offset: 0x0016AEE4
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::HumanPathFinder();
		((global::HumanPathFinder)base.PathFinder).Init(this.GetBaseEntity());
	}

	// Token: 0x06003B5C RID: 15196 RVA: 0x0016CD20 File Offset: 0x0016AF20
	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x020004E1 RID: 1249
	public class AttackState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003B5E RID: 15198 RVA: 0x0016CD30 File Offset: 0x0016AF30
		public AttackState() : base(global::AIState.Attack)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x0016CD44 File Offset: 0x0016AF44
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			entity.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			this.originalStoppingDistance = brain.Navigator.StoppingDistance;
			brain.Navigator.Agent.stoppingDistance = 1f;
			brain.Navigator.StoppingDistance = 1f;
			base.StateEnter(brain, entity);
			this.attack = (entity as global::IAIAttack);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				Vector3 aimDirection = global::ScarecrowBrain.AttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
				brain.Navigator.SetFacingDirectionOverride(aimDirection);
				if (this.attack.CanAttack(baseEntity))
				{
					this.StartAttacking(baseEntity);
				}
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x0016CE38 File Offset: 0x0016B038
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			entity.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
			brain.Navigator.Agent.stoppingDistance = this.originalStoppingDistance;
			brain.Navigator.StoppingDistance = this.originalStoppingDistance;
			brain.Navigator.ClearFacingDirectionOverride();
			brain.Navigator.Stop();
			this.StopAttacking();
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x0016CEA0 File Offset: 0x0016B0A0
		private void StopAttacking()
		{
			this.attack.StopAttacking();
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x0016CEB0 File Offset: 0x0016B0B0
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
			if (brain.Senses.ignoreSafeZonePlayers)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && basePlayer.InSafeZone())
				{
					return global::StateStatus.Error;
				}
			}
			Vector3Ex.Direction2D(baseEntity.transform.position, entity.transform.position);
			Vector3 position = baseEntity.transform.position;
			if (!brain.Navigator.SetDestination(position, global::BaseNavigator.NavigationSpeed.Fast, 0.2f, 0f))
			{
				return global::StateStatus.Error;
			}
			Vector3 aimDirection = global::ScarecrowBrain.AttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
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

		// Token: 0x06003B63 RID: 15203 RVA: 0x0016CFC4 File Offset: 0x0016B1C4
		private static Vector3 GetAimDirection(Vector3 from, Vector3 target)
		{
			return Vector3Ex.Direction2D(target, from);
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x0016CFD0 File Offset: 0x0016B1D0
		private void StartAttacking(global::BaseEntity entity)
		{
			this.attack.StartAttacking(entity);
		}

		// Token: 0x04002694 RID: 9876
		private global::IAIAttack attack;

		// Token: 0x04002695 RID: 9877
		private float originalStoppingDistance;
	}

	// Token: 0x020004E2 RID: 1250
	public class ChaseState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003B65 RID: 15205 RVA: 0x0016CFE0 File Offset: 0x0016B1E0
		public ChaseState() : base(global::AIState.Chase)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x0016CFF0 File Offset: 0x0016B1F0
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			entity.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			this.throwDelayTime = UnityEngine.Time.time + UnityEngine.Random.Range(0.2f, 0.5f);
			this.useBeanCan = ((float)UnityEngine.Random.Range(0, 100) <= 20f);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x0016D094 File Offset: 0x0016B294
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			entity.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
			this.Stop();
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x0016D0B4 File Offset: 0x0016B2B4
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x0016D0C8 File Offset: 0x0016B2C8
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.Stop();
				return global::StateStatus.Error;
			}
			if (this.useBeanCan && UnityEngine.Time.time >= this.throwDelayTime && ConVar.AI.npc_use_thrown_weapons && ConVar.Halloween.scarecrows_throw_beancans && UnityEngine.Time.time >= global::ScarecrowNPC.NextBeanCanAllowedTime && (brain.GetBrainBaseEntity() as global::ScarecrowNPC).TryUseThrownWeapon(baseEntity, 10f))
			{
				brain.Navigator.Stop();
				return global::StateStatus.Running;
			}
			if ((brain.GetBrainBaseEntity() as global::BasePlayer).modelState.aiming)
			{
				return global::StateStatus.Running;
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0.25f, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x04002696 RID: 9878
		private float throwDelayTime;

		// Token: 0x04002697 RID: 9879
		private bool useBeanCan;
	}

	// Token: 0x020004E3 RID: 1251
	public class RoamState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003B6A RID: 15210 RVA: 0x0016D1B4 File Offset: 0x0016B3B4
		public RoamState() : base(global::AIState.Roam)
		{
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x0016D1C4 File Offset: 0x0016B3C4
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x0016D1D4 File Offset: 0x0016B3D4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			global::ScarecrowNPC scarecrowNPC = entity as global::ScarecrowNPC;
			if (scarecrowNPC == null)
			{
				return;
			}
			Vector3 vector = brain.Events.Memory.Position.Get(4);
			Vector3 pos;
			if (scarecrowNPC.RoamAroundHomePoint)
			{
				pos = brain.PathFinder.GetBestRoamPositionFromAnchor(brain.Navigator, vector, vector, 1f, brain.Navigator.BestRoamPointMaxDistance);
			}
			else
			{
				pos = brain.PathFinder.GetBestRoamPosition(brain.Navigator, brain.Navigator.transform.position, brain.Events.Memory.Position.Get(4), 10f, brain.Navigator.BestRoamPointMaxDistance);
			}
			if (brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Slow, 0f, 0f))
			{
				this.status = global::StateStatus.Running;
				return;
			}
			this.status = global::StateStatus.Error;
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x0016D2C4 File Offset: 0x0016B4C4
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x0016D2D8 File Offset: 0x0016B4D8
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

		// Token: 0x04002698 RID: 9880
		private global::StateStatus status = global::StateStatus.Error;
	}
}
