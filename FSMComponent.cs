using System;
using System.Collections.Generic;
using System.Text;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C2 RID: 6338
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent), typeof(RootMotionPlayer), typeof(SenseComponent))]
	[global::SoftRequireComponent(typeof(BlackboardComponent), typeof(NPCEncounterTimer))]
	public class FSMComponent : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06009203 RID: 37379 RVA: 0x00340160 File Offset: 0x0033E360
		// (set) Token: 0x06009204 RID: 37380 RVA: 0x00340168 File Offset: 0x0033E368
		public FSMStateBase CurrentState { get; private set; }

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06009205 RID: 37381 RVA: 0x00340174 File Offset: 0x0033E374
		private SenseComponent Senses
		{
			get
			{
				SenseComponent result;
				if ((result = this._senses) == null)
				{
					result = (this._senses = base.baseEntity.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06009206 RID: 37382 RVA: 0x003401A0 File Offset: 0x0033E3A0
		private float RefreshInterval
		{
			get
			{
				if (!this.Senses.ShouldRefreshFast)
				{
					return 0.5f;
				}
				return 0f;
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06009207 RID: 37383 RVA: 0x003401BC File Offset: 0x0033E3BC
		// (set) Token: 0x06009208 RID: 37384 RVA: 0x003401F8 File Offset: 0x0033E3F8
		private double LastTickTime
		{
			get
			{
				double num = this._lastTickTime.GetValueOrDefault();
				if (this._lastTickTime == null)
				{
					num = UnityEngine.Time.timeAsDouble;
					this._lastTickTime = new double?(num);
					return num;
				}
				return num;
			}
			set
			{
				this._lastTickTime = new double?(value);
			}
		}

		// Token: 0x06009209 RID: 37385 RVA: 0x00340208 File Offset: 0x0033E408
		public void SetFsmActive(bool newActive)
		{
			if (newActive == this.isRunning)
			{
				return;
			}
			this.isRunning = newActive;
			if (this.isRunning)
			{
				this._lastTickTime = null;
				FSMComponent.workQueue.Add(this);
				return;
			}
			FSMComponent.workQueue.Remove(this);
		}

		// Token: 0x0600920A RID: 37386 RVA: 0x00340248 File Offset: 0x0033E448
		public override void DestroyShared()
		{
			if (!base.baseEntity.isServer)
			{
				return;
			}
			this.SetFsmActive(false);
			base.DestroyShared();
		}

		// Token: 0x0600920B RID: 37387 RVA: 0x00340268 File Offset: 0x0033E468
		public static void ShowDebugInfoAroundLocation(global::BasePlayer player, float radius = 100f)
		{
			if (!player.IsValid())
			{
				return;
			}
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				global::BaseEntity.Query.Server.GetBrainsInSphere<global::BaseEntity>(player.transform.position, radius, pooledList, true);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					FSMComponent component = baseEntity.GetComponent<FSMComponent>();
					if (!(component == null) && component.CurrentState != null && component.isRunning)
					{
						player.ClientRPC(global::RpcTarget.Player("CL_ShowStateDebugInfo", player), component.baseEntity.transform.position, component.CurrentState.Name);
					}
				}
			}
		}

		// Token: 0x0600920C RID: 37388 RVA: 0x00340338 File Offset: 0x0033E538
		protected void ForceTickOnTheNextUpdate()
		{
			this.nextRefreshTime = 0.0;
		}

		// Token: 0x0600920D RID: 37389 RVA: 0x0034034C File Offset: 0x0033E54C
		public void Tick()
		{
			using (TimeWarning.New("FSMComponent.Tick", 0))
			{
				if (UnityEngine.Time.timeAsDouble >= this.nextRefreshTime)
				{
					this.nextRefreshTime = UnityEngine.Time.timeAsDouble + (double)this.RefreshInterval;
					float deltaTime = (float)(UnityEngine.Time.timeAsDouble - this.LastTickTime);
					this.LastTickTime = UnityEngine.Time.timeAsDouble;
					this.sameFrameStateChangesHistory.Clear();
					if (this.pendingStateChange != null)
					{
						this.SetState(this.pendingStateChange);
					}
					else if (this.CurrentState != null)
					{
						using (TimeWarning.New("NormalTransitions", 0))
						{
							using (PooledList<FSMStateBase> pooledList = Facepunch.Pool.Get<PooledList<FSMStateBase>>())
							{
								this.CurrentState.FindAncestry(pooledList);
								foreach (FSMStateBase fsmstateBase in pooledList)
								{
									foreach (ValueTuple<FSMTransitionBase, FSMStateBase> valueTuple in fsmstateBase.transitions)
									{
										FSMTransitionBase item = valueTuple.Item1;
										FSMStateBase item2 = valueTuple.Item2;
										item.Init(base.baseEntity);
										if (item.Evaluate())
										{
											item2.Owner = base.baseEntity;
											item.OnTransitionTaken(this.CurrentState, item2);
											this.SetState(item2);
											return;
										}
									}
								}
							}
						}
						EFSMStateStatus currentStateStatus = EFSMStateStatus.None;
						using (TimeWarning.New("StateTick", 0))
						{
							using (TimeWarning.New(this.CurrentState.Name, 0))
							{
								currentStateStatus = this.CurrentState.OnStateUpdate(deltaTime);
							}
						}
						this.EvaluateEndTransitions(currentStateStatus);
					}
				}
			}
		}

		// Token: 0x0600920E RID: 37390 RVA: 0x003405C0 File Offset: 0x0033E7C0
		private void EvaluateEndTransitions(EFSMStateStatus currentStateStatus)
		{
			using (TimeWarning.New("EndTransitions", 0))
			{
				if (currentStateStatus != EFSMStateStatus.None)
				{
					using (PooledList<FSMStateBase> pooledList = Facepunch.Pool.Get<PooledList<FSMStateBase>>())
					{
						this.CurrentState.FindAncestry(pooledList);
						foreach (FSMStateBase fsmstateBase in pooledList)
						{
							foreach (ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus> valueTuple in fsmstateBase.endTransitions)
							{
								FSMTransitionBase item = valueTuple.Item1;
								FSMStateBase item2 = valueTuple.Item2;
								EFSMStateStatus item3 = valueTuple.Item3;
								if (item3 == (EFSMStateStatus.Success | EFSMStateStatus.Failure) || item3 == currentStateStatus)
								{
									bool flag = true;
									if (item != null)
									{
										item.Init(base.baseEntity);
										flag = item.Evaluate();
									}
									if (flag)
									{
										item2.Owner = base.baseEntity;
										if (item != null)
										{
											item.OnTransitionTaken(this.CurrentState, item2);
										}
										this.SetState(item2);
										this.ForceTickOnTheNextUpdate();
										return;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600920F RID: 37391 RVA: 0x0034070C File Offset: 0x0033E90C
		public void SetState(FSMStateBase newState)
		{
			using (TimeWarning.New("SetState", 0))
			{
				newState.Owner = base.baseEntity;
				this.pendingStateChange = null;
				this.sameFrameStateChangesHistory.Add(newState);
				if (this.sameFrameStateChangesHistory.Count > 3)
				{
					if (ConVar.AI.logIssues)
					{
						StringBuilder stringBuilder = Facepunch.Pool.Get<StringBuilder>();
						StringBuilder stringBuilder2 = stringBuilder;
						string format = "[FSM] Possible endless recursion detected from {0} to {1} on {2}\n";
						FSMStateBase currentState = this.CurrentState;
						stringBuilder2.AppendFormat(format, (currentState != null) ? currentState.Name : null, newState.Name, base.baseEntity);
						foreach (FSMStateBase fsmstateBase in this.sameFrameStateChangesHistory)
						{
							stringBuilder.AppendFormat("{0} -> ", fsmstateBase.Name);
						}
						Debug.LogWarning(stringBuilder);
						this.pendingStateChange = newState;
						Facepunch.Pool.FreeUnmanaged(ref stringBuilder);
					}
				}
				else
				{
					if (this.CurrentState != null)
					{
						using (TimeWarning.New("Transitions OnStateExit", 0))
						{
							using (PooledList<FSMStateBase> pooledList = Facepunch.Pool.Get<PooledList<FSMStateBase>>())
							{
								this.CurrentState.FindAncestry(pooledList);
								foreach (FSMStateBase fsmstateBase2 in pooledList)
								{
									foreach (ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus> valueTuple in fsmstateBase2.endTransitions)
									{
										FSMTransitionBase item = valueTuple.Item1;
										if (item != null)
										{
											item.OnStateExit();
										}
									}
									foreach (ValueTuple<FSMTransitionBase, FSMStateBase> valueTuple2 in fsmstateBase2.transitions)
									{
										valueTuple2.Item1.OnStateExit();
									}
								}
							}
						}
						using (TimeWarning.New("OnStateExit", 0))
						{
							using (TimeWarning.New(this.CurrentState.Name, 0))
							{
								this.CurrentState.OnStateExit();
							}
						}
					}
					this.CurrentState = newState;
					using (TimeWarning.New("Transitions OnStateEnter", 0))
					{
						using (PooledList<FSMStateBase> pooledList2 = Facepunch.Pool.Get<PooledList<FSMStateBase>>())
						{
							this.CurrentState.FindAncestry(pooledList2);
							foreach (FSMStateBase fsmstateBase3 in pooledList2)
							{
								foreach (ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus> valueTuple3 in fsmstateBase3.endTransitions)
								{
									FSMTransitionBase item2 = valueTuple3.Item1;
									if (item2 != null)
									{
										item2.OnStateEnter();
									}
								}
								foreach (ValueTuple<FSMTransitionBase, FSMStateBase> valueTuple4 in fsmstateBase3.transitions)
								{
									valueTuple4.Item1.OnStateEnter();
								}
							}
						}
					}
					using (TimeWarning.New("OnStateEnter", 0))
					{
						using (TimeWarning.New(this.CurrentState.Name, 0))
						{
							EFSMStateStatus currentStateStatus = this.CurrentState.OnStateEnter();
							this.EvaluateEndTransitions(currentStateStatus);
						}
					}
				}
			}
		}

		// Token: 0x04008BFF RID: 35839
		private bool isRunning;

		// Token: 0x04008C00 RID: 35840
		private SenseComponent _senses;

		// Token: 0x04008C01 RID: 35841
		public const float minRefreshIntervalSeconds = 0f;

		// Token: 0x04008C02 RID: 35842
		public const float maxRefreshIntervalSeconds = 0.5f;

		// Token: 0x04008C03 RID: 35843
		private double? _lastTickTime;

		// Token: 0x04008C04 RID: 35844
		private double nextRefreshTime;

		// Token: 0x04008C05 RID: 35845
		private const int maxStateChangesPerTick = 3;

		// Token: 0x04008C06 RID: 35846
		private List<FSMStateBase> sameFrameStateChangesHistory = new List<FSMStateBase>();

		// Token: 0x04008C07 RID: 35847
		private FSMStateBase pendingStateChange;

		// Token: 0x04008C08 RID: 35848
		public static FSMComponent.TickFSMWorkQueue workQueue = new FSMComponent.TickFSMWorkQueue();

		// Token: 0x04008C09 RID: 35849
		public const float frameBudgetMs = 1f;

		// Token: 0x020018C3 RID: 6339
		public class TickFSMWorkQueue : PersistentObjectWorkQueue<FSMComponent>
		{
			// Token: 0x06009212 RID: 37394 RVA: 0x00340C08 File Offset: 0x0033EE08
			protected override void RunJob(FSMComponent component)
			{
				if (!this.ShouldAdd(component))
				{
					return;
				}
				if (!component.isRunning)
				{
					return;
				}
				component.Senses.Tick();
				NPCEncounterTimer npcencounterTimer;
				if (component.TryGetComponent<NPCEncounterTimer>(out npcencounterTimer))
				{
					npcencounterTimer.Tick();
				}
				component.Tick();
				NpcBarkComponent npcBarkComponent;
				if (component.TryGetComponent<NpcBarkComponent>(out npcBarkComponent))
				{
					npcBarkComponent.Tick();
				}
			}

			// Token: 0x06009213 RID: 37395 RVA: 0x00340C5C File Offset: 0x0033EE5C
			protected override bool ShouldAdd(FSMComponent component)
			{
				return base.ShouldAdd(component) && component.baseEntity.IsValid();
			}
		}
	}
}
