using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001875 RID: 6261
	[global::SoftRequireComponent(typeof(NpcZoneComponent), typeof(NPCEncounterTimer), typeof(NpcShootingComponent))]
	[global::SoftRequireComponent(typeof(BlackboardComponent), typeof(NpcBarkManager))]
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent), typeof(RootMotionPlayer), typeof(SenseComponent))]
	public class Scientist2FSM : FSMComponent
	{
		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060090CD RID: 37069 RVA: 0x00336998 File Offset: 0x00334B98
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = base.baseEntity.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x060090CE RID: 37070 RVA: 0x003369C4 File Offset: 0x00334BC4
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
			this.HurtTrans = new Trans_Triggerable<global::HitInfo>();
			this.DeathTrans = new Trans_Triggerable<global::HitInfo>();
			this.RushPositionTrans = new Trans_Triggerable<ValueTuple<global::BaseEntity, Vector3>>();
			this.SearchTrans = new Trans_Triggerable();
			State_Nothing state_Nothing2 = new State_Nothing();
			state_Nothing2.Name = "Root";
			State_Nothing state_Nothing3 = new State_Nothing
			{
				Name = "Alive"
			};
			State_Nothing parent = new State_Nothing
			{
				Name = "OnNavmesh"
			};
			State_Nothing state_Nothing4 = new State_Nothing
			{
				Name = "No target"
			};
			State_Nothing state_Nothing5 = new State_Nothing
			{
				Name = "Has target"
			};
			State_Nothing state_Nothing6 = new State_Nothing
			{
				Name = "Searching"
			};
			State_Nothing state_Nothing7 = new State_Nothing
			{
				Name = "Ready to assist rush"
			};
			State_Nothing state_Nothing8 = new State_Nothing
			{
				Name = "Looking for grenade opportunities"
			};
			State_Search state_Search = this.search.Clone() as State_Search;
			state_Search.Name = "SearchPastLKP";
			state_Search.predict = true;
			state_Search.loop = false;
			FSMTransitionBase fsmtransitionBase = ~new Trans_IsReloading();
			Trans_IsReloading lhs = new Trans_IsReloading();
			Trans_CanSeeTarget trans_CanSeeTarget = new Trans_CanSeeTarget();
			FSMTransitionBase rhs = ~new Trans_CanSeeTarget();
			Trans_And trans_And = new Trans_TargetLkpInRange
			{
				Range = 50f
			} & new Trans_IsTargetLkpInOurZone();
			Trans_Or lhs2 = ~new Trans_TargetLkpInRange
			{
				Range = 50f
			} | ~new Trans_IsTargetLkpInOurZone();
			Trans_And trans_And2 = new Trans_Cooldown
			{
				cooldown = 5f
			} & new Trans_TargetSurprised();
			Trans_And transition = new Trans_Cooldown
			{
				cooldown = 5f
			} & trans_And;
			Trans_And transition2 = new Trans_Cooldown
			{
				cooldown = 5f
			} & rhs & (new Trans_TargetIsLowHealth() | (new Trans_TargetIsUndergeared() & trans_And));
			Trans_And transition3 = ~new Trans_HasBlackboardBool
			{
				Key = "ThrownGrenadeRecently"
			} & fsmtransitionBase & new Trans_TargetLost
			{
				minLostDuration = 2f
			} & new Trans_TargetCamping() & ~new Trans_TargetLkpInRange
			{
				Range = 6f
			} & new Trans_TargetLkpInRange
			{
				Range = 50f
			} & new Trans_CanThrowGrenade();
			state_Nothing2 + (state_Nothing3.AddTickTransition(this.dead, this.DeathTrans) + state_Nothing.AddTickTransition(this.patrol, new Trans_IsNavmeshReady()) + (parent + (state_Nothing4.AddTickTransition(this.surprised, new Trans_HasTarget() & trans_And2).AddTickTransition(this.dogFight, new Trans_HasTarget() & trans_CanSeeTarget & trans_And).AddTickTransition(this.goHide, new Trans_HasTarget()) + this.patrol.AddFailureTransition(this.dead, null).AddEndTransition(this.idle, null) + this.idle.AddTickTransition(this.patrol, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 10.0
			})) + (state_Nothing5.AddTickTransition(this.patrol, ~new Trans_HasTarget()) + (state_Nothing7.AddTickTransition(this.chase, fsmtransitionBase & this.RushPositionTrans) + (state_Nothing8.AddTickTransition(this.throwGrenade, transition3).AddTickTransition(this.search, this.SearchTrans & trans_And) + this.dogFight.AddTickTransition(this.goHide, lhs2 | (lhs & new Trans_Bark
			{
				category = ENPCVoicelineCategory.Reload
			})).AddTickTransition(this.chase, transition2).AddTickTransition(this.goHide, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 4.0
			}).AddFailureTransition(this.goHide, null) + this.goHide.AddTickBranchingTrans(this.dogFight, trans_CanSeeTarget & fsmtransitionBase & new Trans_TargetInRange
			{
				Range = 3f
			}, this.surprised, trans_And2).AddTickTransition(this.chase, transition2).AddFailureTransition(this.dogFight, null).AddEndTransition(this.popOut, new Trans_RandomChance
			{
				Chance = 0.5f
			} & fsmtransitionBase & trans_And).AddEndTransition(this.stayInCover, null) + this.stayInCover.AddTickTransition(this.goHide, lhs & (trans_CanSeeTarget | this.HurtTrans | (new Trans_IsTargetRunning() & new Trans_TargetInRange
			{
				Range = 20f
			}))).AddTickBranchingTrans(this.dogFight, fsmtransitionBase & (trans_CanSeeTarget | this.HurtTrans), this.surprised, trans_And2).AddTickTransition(this.popOut, trans_And & fsmtransitionBase & new Trans_ElapsedTimeRandomized
			{
				MinDuration = 5.0,
				MaxDuration = 10.0
			}) + this.popOut.AddTickBranchingTrans(this.dogFight, trans_CanSeeTarget, this.surprised, trans_And2).AddEndTransition(this.chase, new Trans_RandomChance
			{
				Chance = 0.1f
			} & new Trans_TargetLost() & trans_And).AddEndTransition(this.flank, transition).AddEndTransition(this.goHide, null) + this.flank.AddTickBranchingTrans(this.dogFight, trans_CanSeeTarget, this.surprised, trans_And2).AddFailureTransition(this.goHide, null).AddEndTransition(state_Search, null)) + this.surprised.AddEndTransition(this.dogFight, trans_CanSeeTarget & trans_And).AddEndTransition(this.goHide, null) + (state_Nothing6.AddTickBranchingTrans(this.dogFight, trans_CanSeeTarget, this.surprised, trans_And2).AddTickBranchingTrans(this.goHide, new Trans_Cooldown
			{
				cooldown = 5f
			} & rhs & new Trans_HeardNoise(), this.chase, trans_And).AddFailureTransition(this.goHide, null) + state_Search.AddEndTransition(this.search, new Trans_Bark
			{
				category = ENPCVoicelineCategory.Search
			}) + this.search)) + this.throwGrenade.AddFailureTransition(this.goHide, null).AddEndTransition(this.chase, null) + this.throwScriptedGrenade.AddFailureTransition(this.goHide, null).AddEndTransition(this.chase, null) + this.chase.AddTickBranchingTrans(this.dogFight, trans_CanSeeTarget, this.surprised, trans_And2).AddFailureTransition(this.goHide, null).AddEndTransition(state_Search, null)))) + this.dead;
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x060090CF RID: 37071 RVA: 0x003370E8 File Offset: 0x003352E8
		public override void Hurt(global::HitInfo hitInfo)
		{
			this.HurtTrans.Trigger(hitInfo);
		}

		// Token: 0x060090D0 RID: 37072 RVA: 0x003370F8 File Offset: 0x003352F8
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008AAF RID: 35503
		public State_PatrolIdle idle = new State_PatrolIdle();

		// Token: 0x04008AB0 RID: 35504
		public State_Patrol patrol = new State_Patrol();

		// Token: 0x04008AB1 RID: 35505
		public State_Search search = new State_Search();

		// Token: 0x04008AB2 RID: 35506
		public State_ScientistRush chase = new State_ScientistRush();

		// Token: 0x04008AB3 RID: 35507
		public State_ScientistDead dead = new State_ScientistDead();

		// Token: 0x04008AB4 RID: 35508
		public State_DogFight dogFight = new State_DogFight();

		// Token: 0x04008AB5 RID: 35509
		public State_MoveToCoverHiddenFromTarget goHide = new State_MoveToCoverHiddenFromTarget();

		// Token: 0x04008AB6 RID: 35510
		public State_MoveToPointWithLosOnTarget popOut = new State_MoveToPointWithLosOnTarget();

		// Token: 0x04008AB7 RID: 35511
		public State_StayInCover stayInCover = new State_StayInCover();

		// Token: 0x04008AB8 RID: 35512
		public State_ScientistSurprised surprised = new State_ScientistSurprised();

		// Token: 0x04008AB9 RID: 35513
		public State_Flank flank = new State_Flank();

		// Token: 0x04008ABA RID: 35514
		public State_ThrowGrenade throwGrenade = new State_ThrowGrenade();

		// Token: 0x04008ABB RID: 35515
		public State_ScriptedNade throwScriptedGrenade = new State_ScriptedNade();

		// Token: 0x04008ABC RID: 35516
		private Trans_Triggerable<global::HitInfo> HurtTrans;

		// Token: 0x04008ABD RID: 35517
		private Trans_Triggerable<global::HitInfo> DeathTrans;

		// Token: 0x04008ABE RID: 35518
		[NonSerialized]
		public Trans_Triggerable<ValueTuple<global::BaseEntity, Vector3>> RushPositionTrans;

		// Token: 0x04008ABF RID: 35519
		[NonSerialized]
		public Trans_Triggerable SearchTrans;

		// Token: 0x04008AC0 RID: 35520
		private NpcBarkComponent _barkComponent;
	}
}
