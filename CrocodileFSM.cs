using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001851 RID: 6225
	public class CrocodileFSM : FSMComponent
	{
		// Token: 0x0600901F RID: 36895 RVA: 0x00332400 File Offset: 0x00330600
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
			State_MoveToBreakFoundation state_MoveToBreakFoundation = new State_MoveToBreakFoundation
			{
				Name = "MoveToFoundation",
				speed = LimitedTurnNavAgent.Speeds.Run,
				accelerationOverride = this.charge.accelerationOverride,
				decelerationOverride = this.charge.decelerationOverride,
				stopAtDestination = true,
				succeedWhenDestinationIsReached = true
			};
			State_CrocBreakFoundation state_CrocBreakFoundation = new State_CrocBreakFoundation
			{
				Name = "BreakFoundation",
				Animation = this.bellyFlop.Animation,
				DamageType = this.bellyFlop.DamageType,
				damageDelay = this.bellyFlop.damageDelay,
				damage = this.bellyFlop.damage,
				radius = 3f,
				trackingDuration = this.bellyFlop.trackingDuration,
				trackingSpeed = 360f,
				forceScale = this.bellyFlop.forceScale,
				doesStrafeDodge = false
			};
			this.DeathTrans = new Trans_Triggerable_HitInfo();
			this.HurtTrans = new Trans_Triggerable_HitInfo();
			Trans_Triggerable EncounterEndTrans = new Trans_Triggerable();
			base.baseEntity.GetComponent<NPCEncounterTimer>().onShouldGiveUp.AddListener(delegate()
			{
				EncounterEndTrans.Trigger();
			});
			Trans_IsSwimming trans_IsSwimming = new Trans_IsSwimming();
			FSMTransitionBase fsmtransitionBase = ~new Trans_IsSwimming();
			FSMTransitionBase dstState2Trans = ~(new Trans_TargetInRange
			{
				Range = 30f
			} | trans_IsSwimming | new Trans_IsTargetInWater());
			Trans_CrocHasStraightPathToTarget rhs = new Trans_CrocHasStraightPathToTarget();
			State_Nothing state_Nothing2 = new State_Nothing();
			state_Nothing2.Name = "Root";
			State_Nothing state_Nothing3 = new State_Nothing
			{
				Name = "Alive"
			};
			State_Nothing state_Nothing4 = new State_Nothing
			{
				Name = "Reachable"
			};
			State_Nothing state_Nothing5 = new State_Nothing
			{
				Name = "OnNavmesh"
			};
			new State_Nothing().Name = "Food";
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
				Name = "Random post idle wait"
			};
			state_Nothing2 + (state_Nothing3.AddTickTransition(this.dead, this.DeathTrans) + state_Nothing.AddTickTransition(this.roam, new Trans_IsNavmeshReady()) + state_Nothing5.AddTickTransition(state_Nothing, ~new Trans_IsNavmeshReady()) + (state_Nothing6.AddTickBranchingTrans(this.charge, new Trans_HasTarget(), this.flee, dstState2Trans).AddTickTransition(this.approachFood, new Trans_SeesFood()) + this.roam.AddFailureTransition(this.dead, null).AddEndTransition(this.randomIdle, fsmtransitionBase).AddEndTransition(state_Nothing8, null) + this.randomIdle.AddEndTransition(state_Nothing8, null) + state_Nothing8.AddTickTransition(this.roam, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 7.0,
				MaxDuration = 14.0
			})) + (state_Nothing7.AddTickTransition(this.roam, ~new Trans_HasTarget()).AddTickTransition(this.flee, EncounterEndTrans).AddTickTransition(this.flee, new Trans_TargetIsInSafeZone()).AddTickTransition(this.flee, new Trans_IsTargetProtectedByMount()) + (state_Nothing4.AddTickTransition(this.flee, new Trans_Cooldown
			{
				cooldown = 30f
			} & new Trans_IsTargetTooFarFromWater()) + this.charge.AddTickTransition(this.flee, fsmtransitionBase & new Trans_ElapsedTime
			{
				Duration = 15.0
			} & ~new Trans_TargetInRange
			{
				Range = 15f
			}).AddTickTransition(this.bellyFlop, fsmtransitionBase & new Trans_Cooldown
			{
				cooldown = 6f
			} & new Trans_TargetInFront
			{
				Angle = 45f
			} & new Trans_TargetInRange
			{
				Range = 5f,
				TimeToPredict = 0.46f
			} & rhs).AddTickTransition(this.intimidateTurn, fsmtransitionBase & new Trans_Cooldown
			{
				cooldown = 5f
			} & ~new Trans_TargetInFront
			{
				Angle = 80f
			} & new Trans_TargetInRange
			{
				Range = 5f
			} & rhs).AddTickTransition(this.staticAttack, fsmtransitionBase & new Trans_TargetInRange
			{
				Range = 2f,
				TimeToPredict = 0.5f
			} & rhs).AddTickTransition(this.swimAttack, trans_IsSwimming & new Trans_TargetInRange
			{
				Range = 5.65f,
				TimeToPredict = 0.85f
			} & rhs).AddFailureTransition(state_MoveToBreakFoundation, null) + this.intimidate.AddTickTransition(this.charge, this.HurtTrans).AddTickTransition(this.charge, new Trans_ElapsedTime
			{
				Duration = 0.25
			} & new Trans_TargetInRange
			{
				Range = 4f
			}).AddTickTransition(this.charge, new Trans_ElapsedTime
			{
				Duration = 1.5
			} & new Trans_TargetInRange
			{
				Range = 6f
			}).AddTickBranchingTrans(this.charge, ~new Trans_TargetInFront
			{
				Angle = 70f
			}, this.intimidateTurn, new Trans_Cooldown
			{
				cooldown = 5f
			}).AddEndTransition(this.charge, null)) + state_MoveToBreakFoundation.AddTickTransition(this.charge, new Trans_CanReachTarget_Slow()).AddFailureTransition(this.flee, null).AddEndTransition(state_CrocBreakFoundation, null)) + this.approachFood.AddTickBranchingTrans(this.charge, this.HurtTrans, this.flee, dstState2Trans).AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = 8f
			}).AddTickTransition(this.roam, ~new Trans_SeesFood()).AddFailureTransition(this.roam, null).AddEndTransition(this.bringFoodBackToWater, null) + this.bringFoodBackToWater.AddTickBranchingTrans(this.charge, this.HurtTrans, this.flee, dstState2Trans).AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = 8f
			}).AddFailureTransition(this.roam, null).AddEndTransition(this.roam, null) + this.bellyFlop.AddEndTransition(this.intimidateTurn, fsmtransitionBase & ~new Trans_TargetInFront
			{
				Angle = 30f
			}).AddEndTransition(this.intimidateSnap, fsmtransitionBase).AddEndTransition(this.charge, null) + state_CrocBreakFoundation.AddEndTransition(this.charge, null) + this.swimAttack.AddEndTransition(this.charge, null) + this.staticAttack.AddEndTransition(this.intimidateSnap, null) + this.intimidateSnap.AddEndTransition(this.intimidate, null) + this.intimidateTurn.AddEndTransition(this.intimidateSnap, new Trans_TargetInRange
			{
				Range = 6f
			}).AddEndTransition(this.charge, null) + this.flee.AddTickTransition(this.intimidate, fsmtransitionBase & new Trans_ElapsedTime
			{
				Duration = 3.0
			} & new Trans_TargetInRange
			{
				Range = 8f
			}).AddTickTransition(this.diveRoam, trans_IsSwimming).AddFailureTransition(this.dead, null).AddEndTransition(this.diveRoam, null) + this.diveRoam.AddTickTransition(this.charge, ~new Trans_IsTargetProtectedByMount() & (new Trans_IsTargetInWater() | (new Trans_TargetInRange
			{
				Range = 8f
			} & new Trans_IsTargetOnNavmesh_Slow()))).AddTickTransition(this.roam, ~new Trans_TargetInRange
			{
				Range = 50f
			}).AddFailureTransition(this.dead, null) + this.dead);
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x06009020 RID: 36896 RVA: 0x00332C70 File Offset: 0x00330E70
		public override void Hurt(global::HitInfo hitInfo)
		{
			if (!base.GetComponent<SenseComponent>().CanTarget(hitInfo.Initiator))
			{
				return;
			}
			base.GetComponent<RootMotionPlayer>().PlayServerAdditive(this.hurt.WeakHitAdditive);
			this.HurtTrans.Trigger(hitInfo);
			if (base.CurrentState == this.approach || base.CurrentState == this.approachFood || base.CurrentState == this.bringFoodBackToWater || base.CurrentState == this.intimidate)
			{
				base.ForceTickOnTheNextUpdate();
			}
		}

		// Token: 0x06009021 RID: 36897 RVA: 0x00332CF4 File Offset: 0x00330EF4
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008A32 RID: 35378
		public State_PlayRandomAnimation randomIdle = new State_PlayRandomAnimation();

		// Token: 0x04008A33 RID: 35379
		public State_Roam roam = new State_Roam();

		// Token: 0x04008A34 RID: 35380
		public State_CircleDynamic approach = new State_CircleDynamic();

		// Token: 0x04008A35 RID: 35381
		public State_CrocCharge charge = new State_CrocCharge();

		// Token: 0x04008A36 RID: 35382
		public State_CrocIntimidate intimidate = new State_CrocIntimidate();

		// Token: 0x04008A37 RID: 35383
		public State_CrocTurn intimidateTurn = new State_CrocTurn();

		// Token: 0x04008A38 RID: 35384
		public State_AttackWithTracking staticAttack = new State_AttackWithTracking();

		// Token: 0x04008A39 RID: 35385
		public State_AttackWithTracking bellyFlop = new State_AttackWithTracking();

		// Token: 0x04008A3A RID: 35386
		public State_AttackWithTracking intimidateSnap = new State_AttackWithTracking();

		// Token: 0x04008A3B RID: 35387
		public State_AttackWithTracking swimAttack = new State_AttackWithTracking();

		// Token: 0x04008A3C RID: 35388
		public State_GoBackToWater flee = new State_GoBackToWater();

		// Token: 0x04008A3D RID: 35389
		public State_HurtWithAdditive hurt = new State_HurtWithAdditive();

		// Token: 0x04008A3E RID: 35390
		public State_Dead dead = new State_Dead();

		// Token: 0x04008A3F RID: 35391
		public State_ApproachFood approachFood = new State_ApproachFood();

		// Token: 0x04008A40 RID: 35392
		public State_BringFoodBackToWater bringFoodBackToWater = new State_BringFoodBackToWater();

		// Token: 0x04008A41 RID: 35393
		public State_TryAmbushUnderwater diveRoam = new State_TryAmbushUnderwater();

		// Token: 0x04008A42 RID: 35394
		private Trans_Triggerable_HitInfo HurtTrans;

		// Token: 0x04008A43 RID: 35395
		private Trans_Triggerable_HitInfo DeathTrans;
	}
}
