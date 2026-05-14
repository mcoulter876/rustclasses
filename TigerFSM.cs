using System;
using Network;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200184D RID: 6221
	public class TigerFSM : FSMComponent
	{
		// Token: 0x0600900B RID: 36875 RVA: 0x003315FC File Offset: 0x0032F7FC
		public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
		{
			using (TimeWarning.New("TigerFSM.OnRpcMessage", 0))
			{
			}
			return base.OnRpcMessage(player, rpc, msg);
		}

		// Token: 0x0600900C RID: 36876 RVA: 0x0033163C File Offset: 0x0032F83C
		public override void InitShared()
		{
			if (!base.baseEntity.isServer)
			{
				return;
			}
			State_Nothing state_Nothing = new State_Nothing
			{
				Name = "WaitForNavMesh"
			};
			State_MoveToTarget state_MoveToTarget = new State_MoveToTarget();
			state_MoveToTarget.speed = LimitedTurnNavAgent.Speeds.Walk;
			state_MoveToTarget.decelerationOverride = 6f;
			state_MoveToTarget.Name = "Step forward";
			State_MoveToLastReachablePointNearTarget state_MoveToLastReachablePointNearTarget = new State_MoveToLastReachablePointNearTarget
			{
				speed = LimitedTurnNavAgent.Speeds.Jog,
				succeedWhenDestinationIsReached = true,
				Name = "Go to last destination slow"
			};
			State_MoveToLastReachablePointNearTarget state_MoveToLastReachablePointNearTarget2 = new State_MoveToLastReachablePointNearTarget
			{
				speed = LimitedTurnNavAgent.Speeds.Sprint,
				succeedWhenDestinationIsReached = true,
				Name = "Go to last destination"
			};
			this.DeathTrans = new Trans_Triggerable_HitInfo();
			this.HurtTrans = new Trans_Triggerable_HitInfo();
			this.StaggerTrans = new Trans_Triggerable_HitInfo();
			Trans_Triggerable FireMeleeTrans = new Trans_Triggerable();
			base.baseEntity.GetComponent<SenseComponent>().onFireMelee.AddListener(delegate()
			{
				FireMeleeTrans.Trigger();
			});
			Trans_Triggerable EncounterEndTrans = new Trans_Triggerable();
			base.baseEntity.GetComponent<NPCEncounterTimer>().onShouldGiveUp.AddListener(delegate()
			{
				EncounterEndTrans.Trigger();
			});
			State_Nothing state_Nothing2 = new State_Nothing();
			state_Nothing2.Name = "Root";
			State_Nothing state_Nothing3 = new State_Nothing
			{
				Name = "Alive"
			};
			State_Nothing state_Nothing4 = new State_Nothing
			{
				Name = "OnNavmesh"
			};
			State_Nothing state_Nothing5 = new State_Nothing
			{
				Name = "Food"
			};
			State_Nothing state_Nothing6 = new State_Nothing
			{
				Name = "Roaming"
			};
			State_Nothing state_Nothing7 = new State_Nothing
			{
				Name = "Has target"
			};
			State_Nothing state_Nothing8 = new State_Nothing
			{
				Name = "Ready to strike"
			};
			State_Nothing state_Nothing9 = new State_Nothing
			{
				Name = "Not hurt"
			};
			State_Nothing state_Nothing10 = new State_Nothing
			{
				Name = "Random post idle wait"
			};
			Trans_And transition = new Trans_And
			{
				~new Trans_BlackboardCounterGte
				{
					Key = "AlreadyGrowled",
					MinValue = 2
				},
				new Trans_Cooldown
				{
					cooldown = 6f
				},
				new Trans_TargetIsNearFire
				{
					onlySeeFireWhenClose = true
				}
			};
			Trans_Or rhs = this.HurtTrans | new Trans_IsWatchedByTarget
			{
				requireAiming = true,
				minTime = 3f
			};
			Trans_Or trans_Or = this.HurtTrans | new Trans_IsWatchedByTarget
			{
				requireAiming = true,
				minTime = 0.5f
			};
			state_Nothing2 + (state_Nothing3.AddTickTransition(this.dead, this.DeathTrans) + state_Nothing.AddTickTransition(this.roam, new Trans_IsNavmeshReady()) + (state_Nothing4.AddTickTransition(state_Nothing, ~new Trans_IsNavmeshReady()) + (state_Nothing9.AddTickTransition(this.hurt, this.StaggerTrans) + (state_Nothing6.AddTickTransition(this.approach, new Trans_HasTarget()).AddTickTransition(this.approachFood, new Trans_SeesFood()) + this.roam.AddEndTransition(this.sleep, new Trans_RandomChance
			{
				Chance = 0.25f
			}).AddFailureTransition(this.dead, null).AddEndTransition(this.randomIdle, null) + this.sleep.AddEndTransition(this.roam, null) + this.randomIdle.AddEndTransition(state_Nothing10, null) + state_Nothing10.AddTickTransition(this.roam, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 0.0,
				MaxDuration = 3.0
			})) + (state_Nothing7.AddTickTransition(this.roam, new Trans_HasTarget
			{
				Inverted = true
			}).AddTickTransition(this.permaFlee, EncounterEndTrans).AddTickTransition(this.permaFlee, new Trans_TargetIsInSafeZone()).AddTickTransition(this.permaFlee, new Trans_IsInWater_Slow() | new Trans_IsTargetInWater()) + (state_Nothing8.AddTickTransition(this.growlFire, transition).AddTickTransition(this.approachFood, new Trans_SeesFood() & ~new Trans_HasBlackboardBool
			{
				Key = "TriedToApproachUnreachableFood"
			}).AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = 10f
			}).AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = TigerFSM.chargeRange
			} & rhs).AddTickTransition(this.flee, ~new Trans_TargetInRange
			{
				Range = TigerFSM.chargeRange
			} & trans_Or) + this.approach.AddTickTransition(this.observe, new Trans_And
			{
				~new Trans_HasBlackboardBool
				{
					Key = "AlreadyGrowled"
				},
				new Trans_IsWatchedByTarget
				{
					requireAiming = false
				},
				~new Trans_TargetInRange
				{
					Range = 15f
				}
			}).AddTickTransition(this.fastSneak, ~new Trans_IsInTargetViewCone
			{
				angle = 70f
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget, null) + this.fastSneak.AddTickTransition(this.approach, new Trans_IsInTargetViewCone
			{
				angle = 60f
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget, null) + this.observe.AddTickTransition(this.approach, new Trans_IsWatchedByTarget
			{
				wantsWatched = false,
				requireAiming = false
			}).AddTickTransition(this.charge, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 8.0,
				MaxDuration = 12.0
			} & new Trans_TargetInRange
			{
				Range = TigerFSM.chargeRange
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget, null)) + this.charge.AddTickTransition(this.attack, new Trans_TargetInRange
			{
				Range = this.attack.range
			}).AddTickTransition(this.approach, new Trans_ElapsedTime
			{
				Duration = 5.0
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget2, null) + this.attack.AddEndTransition(this.comboCircle, new Trans_IsTargetDown()).AddEndTransition(this.flee, null) + this.comboCircle.AddTickTransition(this.charge, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 0.75,
				MaxDuration = 1.5
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget2, null).AddEndTransition(this.charge, null) + this.growlFire.AddTickTransition(this.attack, new Trans_TargetInRange
			{
				Range = 2f
			}).AddEndTransition(this.approach, null) + state_MoveToLastReachablePointNearTarget.AddTickBranchingTrans(this.permaFlee, trans_Or, state_MoveToLastReachablePointNearTarget2, new Trans_TargetInRange
			{
				Range = TigerFSM.chargeRange
			}).AddTickTransition(this.permaFlee, FireMeleeTrans).AddTickTransition(this.approach, new Trans_CanReachTarget_Slow()).AddFailureTransition(this.permaFlee, null).AddEndTransition(this.attackUnreachable, null) + state_MoveToLastReachablePointNearTarget2.AddTickTransition(this.permaFlee, FireMeleeTrans).AddTickTransition(this.charge, new Trans_CanReachTarget_Slow()).AddFailureTransition(this.permaFlee, null).AddEndTransition(this.attackUnreachable, null) + this.flee.AddFailureTransition(this.dead, null).AddEndTransition(this.approach, null)) + (state_Nothing5.AddTickTransition(this.growlFire, transition).AddTickTransition(this.flee, trans_Or) + this.approachFood.AddTickTransition(this.roam, ~new Trans_SeesFood()).AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = 10f
			}).AddFailureTransition(this.roam, null).AddEndTransition(this.eatFood, null) + this.eatFood.AddTickTransition(this.roam, ~new Trans_SeesFood()).AddTickTransition(this.dragCorpse, new Trans_TargetInRange
			{
				Range = 20f
			}).AddFailureTransition(this.roam, null).AddEndTransition(this.roam, null) + this.dragCorpse.AddTickTransition(this.attack, new Trans_TargetInRange
			{
				Range = 3f
			}).AddTickTransition(this.permaFlee, new Trans_ElapsedTime
			{
				Duration = 1.0
			} & new Trans_TargetInRange
			{
				Range = 12f
			}).AddTickTransition(this.eatFood, ~new Trans_TargetInRange
			{
				Range = 30f
			}).AddFailureTransition(this.permaFlee, null).AddEndTransition(this.permaFlee, null)) + this.permaFlee.AddFailureTransition(this.dead, null).AddEndTransition(this.roam, null)) + this.hurt.AddEndTransition(this.flee, null)) + this.attackUnreachable.AddFailureTransition(this.permaFlee, null).AddEndTransition(this.permaFlee, new Trans_HasBlackboardBool
			{
				Key = "HitDuringCharge"
			}).AddEndTransition(this.flee, null)) + this.dead;
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x0600900D RID: 36877 RVA: 0x00331F68 File Offset: 0x00330168
		public override void Hurt(global::HitInfo hitInfo)
		{
			if (!base.GetComponent<SenseComponent>().CanTarget(hitInfo.Initiator))
			{
				return;
			}
			base.GetComponent<RootMotionPlayer>().PlayServerAdditive(this.hurt.WeakHitAdditive);
			if (base.CurrentState == this.roar || base.CurrentState == this.charge || base.CurrentState == this.attack || base.CurrentState == this.attackUnreachable)
			{
				base.GetComponent<BlackboardComponent>().Add("HitDuringCharge", 30f);
			}
			this.HurtTrans.Trigger(hitInfo);
			if (this.hurt.ShouldStagger(base.baseEntity, hitInfo))
			{
				this.StaggerTrans.Trigger(hitInfo);
				if (base.CurrentState != this.hurt && base.CurrentState != this.dead)
				{
					base.ForceTickOnTheNextUpdate();
				}
			}
		}

		// Token: 0x0600900E RID: 36878 RVA: 0x0033203C File Offset: 0x0033023C
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008A10 RID: 35344
		public State_PlayRandomAnimation randomIdle = new State_PlayRandomAnimation();

		// Token: 0x04008A11 RID: 35345
		public State_Roam roam = new State_Roam();

		// Token: 0x04008A12 RID: 35346
		public State_CircleDynamic approach = new State_CircleDynamic();

		// Token: 0x04008A13 RID: 35347
		public State_FastSneak fastSneak = new State_FastSneak();

		// Token: 0x04008A14 RID: 35348
		public State_Roar roar = new State_Roar();

		// Token: 0x04008A15 RID: 35349
		public State_Growl growlFire = new State_Growl();

		// Token: 0x04008A16 RID: 35350
		public State_MoveToTarget charge = new State_MoveToTarget();

		// Token: 0x04008A17 RID: 35351
		public State_Observe observe = new State_Observe();

		// Token: 0x04008A18 RID: 35352
		public State_DeadlyAttack attack = new State_DeadlyAttack();

		// Token: 0x04008A19 RID: 35353
		public State_Circle comboCircle = new State_Circle();

		// Token: 0x04008A1A RID: 35354
		public State_HurtWithAdditive hurt = new State_HurtWithAdditive();

		// Token: 0x04008A1B RID: 35355
		public State_FleeToHide flee = new State_FleeToHide();

		// Token: 0x04008A1C RID: 35356
		public State_Flee permaFlee = new State_Flee();

		// Token: 0x04008A1D RID: 35357
		public State_Dead dead = new State_Dead();

		// Token: 0x04008A1E RID: 35358
		public State_ApproachFood approachFood = new State_ApproachFood();

		// Token: 0x04008A1F RID: 35359
		public State_EatFood eatFood = new State_EatFood();

		// Token: 0x04008A20 RID: 35360
		public State_PlayAnimLoop sleep = new State_PlayAnimLoop();

		// Token: 0x04008A21 RID: 35361
		public State_AttackUnreachableWarped attackUnreachable = new State_AttackUnreachableWarped();

		// Token: 0x04008A22 RID: 35362
		public State_DragCorpse dragCorpse = new State_DragCorpse();

		// Token: 0x04008A23 RID: 35363
		private Trans_Triggerable_HitInfo HurtTrans;

		// Token: 0x04008A24 RID: 35364
		private Trans_Triggerable_HitInfo StaggerTrans;

		// Token: 0x04008A25 RID: 35365
		private Trans_Triggerable_HitInfo DeathTrans;

		// Token: 0x04008A26 RID: 35366
		[ServerVar(Help = "The range at which the tiger will charge instead of fleeing if aimed at")]
		public static float chargeRange = 20f;
	}
}
