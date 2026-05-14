using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004B5 RID: 1205
public class FishBrain : global::BaseAIBrain
{
	// Token: 0x06003A06 RID: 14854 RVA: 0x001678A8 File Offset: 0x00165AA8
	public override void AddStates()
	{
		base.AddStates();
		base.AddState(new global::FishBrain.IdleState());
		base.AddState(new global::FishBrain.RoamState());
		base.AddState(new global::BaseAIBrain.BaseFleeState());
		base.AddState(new global::BaseAIBrain.BaseChaseState());
		base.AddState(new global::BaseAIBrain.BaseMoveTorwardsState());
		base.AddState(new global::BaseAIBrain.BaseAttackState());
		base.AddState(new global::BaseAIBrain.BaseCooldownState());
	}

	// Token: 0x06003A07 RID: 14855 RVA: 0x00167908 File Offset: 0x00165B08
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::UnderwaterPathFinder();
		((global::UnderwaterPathFinder)base.PathFinder).Init(this.GetBaseEntity());
		global::FishBrain.Count++;
	}

	// Token: 0x06003A08 RID: 14856 RVA: 0x0016795C File Offset: 0x00165B5C
	public override void OnDestroy()
	{
		base.OnDestroy();
		global::FishBrain.Count--;
	}

	// Token: 0x040025FD RID: 9725
	public static int Count;

	// Token: 0x020004B6 RID: 1206
	public class IdleState : global::BaseAIBrain.BaseIdleState
	{
		// Token: 0x06003A0A RID: 14858 RVA: 0x00167978 File Offset: 0x00165B78
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x00167988 File Offset: 0x00165B88
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.idleRootPos = brain.Navigator.transform.position;
			this.GenerateIdlePoints(20f, 0f);
			this.currentPointIndex = 0;
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			if (brain.Navigator.SetDestination(this.idleRootPos + this.idlePoints[0], global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f))
			{
				this.status = global::StateStatus.Running;
				return;
			}
			this.status = global::StateStatus.Error;
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x00167A18 File Offset: 0x00165C18
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x00167A2C File Offset: 0x00165C2C
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (Vector3.Distance(brain.Navigator.transform.position, this.idleRootPos + this.idlePoints[this.currentPointIndex]) < 4f)
			{
				this.currentPointIndex++;
			}
			if (this.currentPointIndex >= this.idlePoints.Count)
			{
				this.currentPointIndex = 0;
			}
			if (brain.Navigator.SetDestination(this.idleRootPos + this.idlePoints[this.currentPointIndex], global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f))
			{
				this.status = global::StateStatus.Running;
			}
			else
			{
				this.status = global::StateStatus.Error;
			}
			return this.status;
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x00167AF0 File Offset: 0x00165CF0
		private void GenerateIdlePoints(float radius, float heightOffset)
		{
			if (this.idlePoints != null)
			{
				return;
			}
			this.idlePoints = new List<Vector3>();
			float num = 0f;
			int num2 = 32;
			ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(this.brain.Navigator.transform.position, false, false, null);
			float item = waterAndTerrainSurface.Item1;
			float item2 = waterAndTerrainSurface.Item2;
			for (int i = 0; i < num2; i++)
			{
				num += 360f / (float)num2;
				Vector3 pointOnCircle = global::BasePathFinder.GetPointOnCircle(Vector3.zero, radius, num);
				pointOnCircle.y += UnityEngine.Random.Range(-heightOffset, heightOffset);
				pointOnCircle.y = Mathf.Clamp(pointOnCircle.y, item2, item);
				this.idlePoints.Add(pointOnCircle);
			}
		}

		// Token: 0x040025FE RID: 9726
		private global::StateStatus status = global::StateStatus.Error;

		// Token: 0x040025FF RID: 9727
		private List<Vector3> idlePoints;

		// Token: 0x04002600 RID: 9728
		private int currentPointIndex;

		// Token: 0x04002601 RID: 9729
		private Vector3 idleRootPos;
	}

	// Token: 0x020004B7 RID: 1207
	public class RoamState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06003A10 RID: 14864 RVA: 0x00167BB4 File Offset: 0x00165DB4
		public RoamState() : base(global::AIState.Roam)
		{
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x00167BC4 File Offset: 0x00165DC4
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x00167BD4 File Offset: 0x00165DD4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			if (brain.PathFinder == null)
			{
				return;
			}
			Vector3 fallbackPos = brain.Events.Memory.Position.Get(4);
			Vector3 bestRoamPosition = brain.PathFinder.GetBestRoamPosition(brain.Navigator, brain.Navigator.transform.position, fallbackPos, 5f, brain.Navigator.MaxRoamDistanceFromHome);
			if (brain.Navigator.SetDestination(bestRoamPosition, global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f))
			{
				this.status = global::StateStatus.Running;
				return;
			}
			this.status = global::StateStatus.Error;
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x00167C6C File Offset: 0x00165E6C
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x00167C80 File Offset: 0x00165E80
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

		// Token: 0x04002602 RID: 9730
		private global::StateStatus status = global::StateStatus.Error;
	}
}
