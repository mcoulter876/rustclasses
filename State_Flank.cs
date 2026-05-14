using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001885 RID: 6277
	[Serializable]
	public class State_Flank : FSMStateBase
	{
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06009104 RID: 37124 RVA: 0x003381C0 File Offset: 0x003363C0
		private global::NPCHumanoidAnimController ClientAnim
		{
			get
			{
				global::NPCHumanoidAnimController result;
				if ((result = this._clientAnim) == null)
				{
					result = (this._clientAnim = this.Owner.GetComponentInChildren<global::NPCHumanoidAnimController>());
				}
				return result;
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06009105 RID: 37125 RVA: 0x003381EC File Offset: 0x003363EC
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = this.Owner.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06009106 RID: 37126 RVA: 0x00338218 File Offset: 0x00336418
		private NavMeshPath PathToLkp
		{
			get
			{
				NavMeshPath result;
				if ((result = this._pathToLkp) == null)
				{
					result = (this._pathToLkp = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06009107 RID: 37127 RVA: 0x00338240 File Offset: 0x00336440
		private NavMeshPath PathToFlank
		{
			get
			{
				NavMeshPath result;
				if ((result = this._pathToFlank) == null)
				{
					result = (this._pathToFlank = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06009108 RID: 37128 RVA: 0x00338268 File Offset: 0x00336468
		private NavMeshPath PathFromFlankToEnemy
		{
			get
			{
				NavMeshPath result;
				if ((result = this._pathFromFlankToEnemy) == null)
				{
					result = (this._pathFromFlankToEnemy = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x06009109 RID: 37129 RVA: 0x00338290 File Offset: 0x00336490
		public override EFSMStateStatus OnStateEnter()
		{
			Vector3 point;
			if (!base.Senses.FindTargetLKP(out point, false, true, true))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 position = this.Owner.WorldToNavMeshSpace.MultiplyPoint(point);
			Vector3 vector;
			if (!base.Agent.SamplePosition(position, out vector, 3.5f))
			{
				return EFSMStateStatus.Failure;
			}
			if (!base.Agent.CalculatePathCustom(vector, this.PathToLkp) && this.PathToLkp.status != NavMeshPathStatus.PathComplete)
			{
				return EFSMStateStatus.Failure;
			}
			if (!NPCFlankSpot.Find(base.Agent, vector, this.PathToLkp, this.PathToFlank, this.PathFromFlankToEnemy, 15f, 3.5f, 30f, 0.25f))
			{
				return EFSMStateStatus.Failure;
			}
			if (!base.Agent.SetPath(this.PathToFlank))
			{
				return EFSMStateStatus.Failure;
			}
			if (this.speed == LimitedTurnNavAgent.Speeds.Sneak)
			{
				this.ClientAnim.IsCrouching = true;
			}
			base.Agent.SetSpeed(this.speed);
			this.isOnSecondPath = false;
			this.BarkComponent.PlayVoicelineFromCategory(ENPCVoicelineCategory.Flank, null);
			return base.OnStateEnter();
		}

		// Token: 0x0600910A RID: 37130 RVA: 0x0033838C File Offset: 0x0033658C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				if (this.isOnSecondPath)
				{
					return EFSMStateStatus.Success;
				}
				this.isOnSecondPath = true;
				global::BaseEntity baseEntity;
				if (!base.Senses.FindTarget(out baseEntity))
				{
					return EFSMStateStatus.Failure;
				}
				if (!base.Agent.SetPath(this.PathFromFlankToEnemy))
				{
					return EFSMStateStatus.Failure;
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x0600910B RID: 37131 RVA: 0x003383E4 File Offset: 0x003365E4
		public override void OnStateExit()
		{
			this.ClientAnim.IsCrouching = false;
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x0600910C RID: 37132 RVA: 0x00338404 File Offset: 0x00336604
		public static float ComputePathsInitialSimilarity(NavMeshPath pathA, NavMeshPath pathB)
		{
			float result;
			using (TimeWarning.New("ComputePathDistance", 0))
			{
				int cornersNonAlloc = pathA.GetCornersNonAlloc(State_Flank.bufferA);
				int cornersNonAlloc2 = pathB.GetCornersNonAlloc(State_Flank.bufferB);
				int num = Mathf.Min(cornersNonAlloc, cornersNonAlloc2);
				float num2 = 0f;
				int num3 = 0;
				while (num3 + 1 < num && !(State_Flank.bufferA[num3] != State_Flank.bufferB[num3]) && !(State_Flank.bufferA[num3 + 1] != State_Flank.bufferB[num3 + 1]))
				{
					num2 += Vector3.Distance(State_Flank.bufferA[num3], State_Flank.bufferA[num3 + 1]);
					num3++;
				}
				result = num2 / Mathf.Min(State_Flank.GetPathLength(State_Flank.bufferA, cornersNonAlloc), State_Flank.GetPathLength(State_Flank.bufferB, cornersNonAlloc2));
			}
			return result;
		}

		// Token: 0x0600910D RID: 37133 RVA: 0x003384FC File Offset: 0x003366FC
		public static float GetPathLength(Vector3[] buffer, int count)
		{
			float num = 0f;
			if (count < 2)
			{
				return num;
			}
			for (int i = 0; i < count - 1; i++)
			{
				num += Vector3.Distance(buffer[i], buffer[i + 1]);
			}
			return num;
		}

		// Token: 0x04008ADB RID: 35547
		public LimitedTurnNavAgent.Speeds speed;

		// Token: 0x04008ADC RID: 35548
		private global::NPCHumanoidAnimController _clientAnim;

		// Token: 0x04008ADD RID: 35549
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008ADE RID: 35550
		private NavMeshPath _pathToLkp;

		// Token: 0x04008ADF RID: 35551
		private NavMeshPath _pathToFlank;

		// Token: 0x04008AE0 RID: 35552
		private NavMeshPath _pathFromFlankToEnemy;

		// Token: 0x04008AE1 RID: 35553
		private bool isOnSecondPath;

		// Token: 0x04008AE2 RID: 35554
		private const int MaxCorners = 128;

		// Token: 0x04008AE3 RID: 35555
		private static Vector3[] bufferA = new Vector3[128];

		// Token: 0x04008AE4 RID: 35556
		private static Vector3[] bufferB = new Vector3[128];
	}
}
