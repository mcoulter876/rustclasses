using System;
using UnityEngine;

// Token: 0x020004BD RID: 1213
public class GingerbreadBrain : global::BaseAIBrain
{
	// Token: 0x06003A5A RID: 14938 RVA: 0x00169024 File Offset: 0x00167224
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::BaseAIBrain.BaseIdleState());
		base.AddState(new global::BaseAIBrain.BaseChaseState());
		base.AddState(new global::GingerbreadBrain.AttackState());
		base.AddState(new global::GingerbreadBrain.RoamState());
		base.AddState(new global::BaseAIBrain.BaseFleeState());
	}

	// Token: 0x06003A5B RID: 14939 RVA: 0x00169064 File Offset: 0x00167264
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::HumanPathFinder();
		((global::HumanPathFinder)base.PathFinder).Init(this.GetBaseEntity());
	}

	// Token: 0x06003A5C RID: 14940 RVA: 0x001690A0 File Offset: 0x001672A0
	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x020004BE RID: 1214
	public class AttackState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003A5E RID: 14942 RVA: 0x001690B0 File Offset: 0x001672B0
		public AttackState() : base(global::AIState.Attack)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x001690C4 File Offset: 0x001672C4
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
				Vector3 aimDirection = global::GingerbreadBrain.AttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
				brain.Navigator.SetFacingDirectionOverride(aimDirection);
				if (this.attack.CanAttack(baseEntity))
				{
					this.StartAttacking(baseEntity);
				}
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x001691B8 File Offset: 0x001673B8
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

		// Token: 0x06003A61 RID: 14945 RVA: 0x00169220 File Offset: 0x00167420
		private void StopAttacking()
		{
			this.attack.StopAttacking();
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x00169230 File Offset: 0x00167430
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
			Vector3 aimDirection = global::GingerbreadBrain.AttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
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

		// Token: 0x06003A63 RID: 14947 RVA: 0x00169344 File Offset: 0x00167544
		private static Vector3 GetAimDirection(Vector3 from, Vector3 target)
		{
			return Vector3Ex.Direction2D(target, from);
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x00169350 File Offset: 0x00167550
		private void StartAttacking(global::BaseEntity entity)
		{
			this.attack.StartAttacking(entity);
		}

		// Token: 0x04002637 RID: 9783
		private global::IAIAttack attack;

		// Token: 0x04002638 RID: 9784
		private float originalStoppingDistance;
	}

	// Token: 0x020004BF RID: 1215
	public class RoamState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003A65 RID: 14949 RVA: 0x00169360 File Offset: 0x00167560
		public RoamState() : base(global::AIState.Roam)
		{
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x00169370 File Offset: 0x00167570
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003A67 RID: 14951 RVA: 0x00169380 File Offset: 0x00167580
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

		// Token: 0x06003A68 RID: 14952 RVA: 0x00169470 File Offset: 0x00167670
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x00169484 File Offset: 0x00167684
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

		// Token: 0x04002639 RID: 9785
		private global::StateStatus status = global::StateStatus.Error;
	}
}
