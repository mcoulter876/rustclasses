using System;
using UnityEngine;

// Token: 0x020004DC RID: 1244
public class FrankensteinBrain : global::PetBrain
{
	// Token: 0x06003B48 RID: 15176 RVA: 0x0016CA34 File Offset: 0x0016AC34
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::BaseAIBrain.BaseIdleState());
		base.AddState(new global::FrankensteinBrain.MoveTorwardsState());
		base.AddState(new global::BaseAIBrain.BaseChaseState());
		base.AddState(new global::BaseAIBrain.BaseAttackState());
		base.AddState(new global::FrankensteinBrain.MoveToPointState());
	}

	// Token: 0x06003B49 RID: 15177 RVA: 0x0016CA74 File Offset: 0x0016AC74
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::HumanPathFinder();
		((global::HumanPathFinder)base.PathFinder).Init(this.GetBaseEntity());
	}

	// Token: 0x06003B4A RID: 15178 RVA: 0x0016CAB0 File Offset: 0x0016ACB0
	public global::FrankensteinPet GetEntity()
	{
		return this.GetBaseEntity() as global::FrankensteinPet;
	}

	// Token: 0x06003B4B RID: 15179 RVA: 0x0016CAC0 File Offset: 0x0016ACC0
	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x04002692 RID: 9874
	[ServerVar]
	public static float MoveTowardsRate = 1f;

	// Token: 0x020004DD RID: 1245
	public class MoveToPointState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003B4E RID: 15182 RVA: 0x0016CADC File Offset: 0x0016ACDC
		public MoveToPointState() : base(global::AIState.MoveToPoint)
		{
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x0016CAE8 File Offset: 0x0016ACE8
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BaseNavigator navigator = brain.Navigator;
			this.originalStopDistance = navigator.StoppingDistance;
			navigator.StoppingDistance = 0.5f;
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x0016CB1C File Offset: 0x0016AD1C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.StoppingDistance = this.originalStopDistance;
			this.Stop();
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x0016CB40 File Offset: 0x0016AD40
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x0016CB54 File Offset: 0x0016AD54
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			Vector3 pos = brain.Events.Memory.Position.Get(6);
			if (!brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Normal, global::FrankensteinBrain.MoveTowardsRate, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				brain.LoadDefaultAIDesign();
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x04002693 RID: 9875
		private float originalStopDistance;
	}

	// Token: 0x020004DE RID: 1246
	public class MoveTorwardsState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003B53 RID: 15187 RVA: 0x0016CBC4 File Offset: 0x0016ADC4
		public MoveTorwardsState() : base(global::AIState.MoveTowards)
		{
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x0016CBD0 File Offset: 0x0016ADD0
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x0016CBE0 File Offset: 0x0016ADE0
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x0016CBF4 File Offset: 0x0016ADF4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.Stop();
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Normal, global::FrankensteinBrain.MoveTowardsRate, 0f))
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
}
