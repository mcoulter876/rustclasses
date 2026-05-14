using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001887 RID: 6279
	[Serializable]
	public class State_Search : FSMStateBase
	{
		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06009118 RID: 37144 RVA: 0x003387E0 File Offset: 0x003369E0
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

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06009119 RID: 37145 RVA: 0x0033880C File Offset: 0x00336A0C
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

		// Token: 0x0600911A RID: 37146 RVA: 0x00338838 File Offset: 0x00336A38
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindTarget(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 point;
			if (!base.Senses.FindLKP(baseEntity, out point, false, true, true))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 position = this.Owner.WorldToNavMeshSpace.MultiplyPoint(point);
			Vector3 vector;
			if (!base.Agent.SamplePosition(position, out vector, 3.5f) && !base.Agent.SamplePosition(position, out vector, 20f))
			{
				return EFSMStateStatus.Failure;
			}
			this.searchOriginNS = vector;
			if (!this.TrySetSearchDestination())
			{
				return EFSMStateStatus.Failure;
			}
			if (this.predict)
			{
				this.BarkComponent.PlayVoicelineFromCategory(ENPCVoicelineCategory.Lost, null);
			}
			if (!this.predict)
			{
				using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
				{
					base.Senses.GetPerceivedAllies(pooledList);
					foreach (global::BaseEntity baseEntity2 in pooledList)
					{
						Scientist2FSM scientist2FSM;
						SenseComponent senseComponent;
						global::BaseEntity x;
						if (baseEntity2.TryGetComponent<Scientist2FSM>(out scientist2FSM) && baseEntity2.TryGetComponent<SenseComponent>(out senseComponent) && senseComponent.FindTarget(out x) && !(x != baseEntity))
						{
							scientist2FSM.SearchTrans.Trigger();
						}
					}
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x0600911B RID: 37147 RVA: 0x00338988 File Offset: 0x00336B88
		private bool TrySetSearchDestination()
		{
			bool result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				if (this.numIterations < this.numCloseSearchesBeforeExpanding)
				{
					global::Eqs.SamplePositionsInMultiDonutShape(this.searchOriginNS, pooledList, this.searchRadius, this.searchRadius * 0.5f, 2, 8);
				}
				else
				{
					global::Eqs.SamplePositionsInDonutShape(this.Owner.ServerNavMeshPos, pooledList, this.searchRadius, 8);
				}
				Vector3 point;
				Vector3 point2;
				if (!base.Senses.FindTargetLKP(out point, false, true, true))
				{
					result = false;
				}
				else if (!base.Senses.FindTargetLKP(out point2, false, true, true))
				{
					result = false;
				}
				else
				{
					Matrix4x4 worldToNavMeshSpace = this.Owner.WorldToNavMeshSpace;
					Vector3 b = worldToNavMeshSpace.MultiplyPoint(point);
					worldToNavMeshSpace.MultiplyPoint(point2);
					Vector3 lhs = worldToNavMeshSpace.MultiplyVector(this.Owner.transform.forward);
					using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
					{
						using (PooledList<ScientistNPC2> pooledList2 = Pool.Get<PooledList<ScientistNPC2>>())
						{
							global::BaseEntity.Query.Server.GetBrainsInSphere<ScientistNPC2>(this.Owner.transform.position, this.searchRadius * 3f, pooledList2, true);
							foreach (Vector3 vector in pooledList)
							{
								float num = 0f;
								if (this.predict)
								{
									num += Mathx.RemapValClamped(Vector3.Dot(lhs, (vector - b).NormalizeXZ()), -1f, 1f, 0f, 1f) * 3f;
									num += Mathx.RemapValClamped(Vector3.Distance(vector, b), 0f, this.searchRadius, 0f, 1f);
								}
								else
								{
									foreach (ScientistNPC2 scientistNPC in pooledList2)
									{
										if (!(scientistNPC == this.Owner))
										{
											LimitedTurnNavAgent limitedTurnNavAgent;
											if (scientistNPC.TryGetComponent<LimitedTurnNavAgent>(out limitedTurnNavAgent) && limitedTurnNavAgent.IsFollowingPath && limitedTurnNavAgent.lastValidDestination != null)
											{
												num += Vector3.Distance(limitedTurnNavAgent.lastValidDestination.Value, vector);
											}
											else
											{
												num += Vector3.Distance(scientistNPC.ServerNavMeshPos, vector);
											}
										}
									}
									num += UnityEngine.Random.value * 0.01f;
								}
								pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, num));
							}
							pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
							Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
							foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
							{
								Vector3 item = valueTuple.Item1;
								Vector3 vector2;
								if (base.Agent.SamplePosition(item, out vector2, 3.5f))
								{
									Vector3 position = navMeshToWorldSpace.MultiplyPoint(vector2);
									if (!base.Agent.IsInWater(position) && Vector3.Distance(vector2, this.Owner.ServerNavMeshPos) >= 2f && base.Agent.SetDestination(vector2, false))
									{
										this.numIterations++;
										this.ClientAnim.IsCrouching = (this.speed == LimitedTurnNavAgent.Speeds.Sneak);
										base.Agent.SetSpeed(this.speed);
										return true;
									}
								}
							}
							result = false;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600911C RID: 37148 RVA: 0x00338D88 File Offset: 0x00336F88
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (base.Agent.lastValidDestination != null)
			{
				Vector3 normalized = (base.Agent.lastValidDestination.Value - this.Owner.ServerNavMeshPos).normalized;
				Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
				base.Agent.overrideDirection = new Vector3?(navMeshToWorldSpace.MultiplyVector(normalized));
			}
			if (!base.Agent.IsFollowingPath)
			{
				if (!this.loop)
				{
					return EFSMStateStatus.Success;
				}
				if (!this.TrySetSearchDestination())
				{
					return EFSMStateStatus.Failure;
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x0600911D RID: 37149 RVA: 0x00338E24 File Offset: 0x00337024
		public override void OnStateExit()
		{
			this.numIterations = 0;
			base.Agent.ResetPath();
			base.Agent.overrideDirection = null;
			this.ClientAnim.IsCrouching = false;
			base.OnStateExit();
		}

		// Token: 0x04008AE9 RID: 35561
		[SerializeField]
		private float searchRadius = 10f;

		// Token: 0x04008AEA RID: 35562
		[SerializeField]
		private LimitedTurnNavAgent.Speeds speed;

		// Token: 0x04008AEB RID: 35563
		[SerializeField]
		private int numCloseSearchesBeforeExpanding = 2;

		// Token: 0x04008AEC RID: 35564
		public bool predict;

		// Token: 0x04008AED RID: 35565
		public bool loop = true;

		// Token: 0x04008AEE RID: 35566
		private global::NPCHumanoidAnimController _clientAnim;

		// Token: 0x04008AEF RID: 35567
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008AF0 RID: 35568
		private Vector3 searchOriginNS;

		// Token: 0x04008AF1 RID: 35569
		private int numIterations;
	}
}
