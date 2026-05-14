using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001891 RID: 6289
	[global::SoftRequireComponent(typeof(BlackboardComponent), typeof(NpcBarkManager))]
	[global::SoftRequireComponent(typeof(NpcZoneComponent), typeof(NPCEncounterTimer), typeof(NpcShootingComponent))]
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent), typeof(RootMotionPlayer), typeof(SenseComponent))]
	public class Scientist2FSM_Shotgun : FSMComponent
	{
		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06009152 RID: 37202 RVA: 0x0033ADE0 File Offset: 0x00338FE0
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

		// Token: 0x06009153 RID: 37203 RVA: 0x0033AE0C File Offset: 0x0033900C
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
			State_Nothing state_Nothing2 = new State_Nothing
			{
				Name = "ReadyToChase"
			};
			this.HurtTrans = new Trans_Triggerable<global::HitInfo>();
			this.DeathTrans = new Trans_Triggerable<global::HitInfo>();
			this.RushPositionTrans = new Trans_Triggerable<Vector3>();
			State_Nothing state_Nothing3 = new State_Nothing();
			state_Nothing3.Name = "Root";
			State_Nothing state_Nothing4 = new State_Nothing
			{
				Name = "Alive"
			};
			State_Nothing parent = new State_Nothing
			{
				Name = "OnNavmesh"
			};
			State_Nothing state_Nothing5 = new State_Nothing
			{
				Name = "Roaming"
			};
			State_Nothing state_Nothing6 = new State_Nothing
			{
				Name = "Has target"
			};
			State_Nothing state_Nothing7 = new State_Nothing
			{
				Name = "Searching"
			};
			State_Nothing state_Nothing8 = new State_Nothing
			{
				Name = "See target switch"
			};
			State_Search state_Search = this.search.Clone() as State_Search;
			state_Search.Name = "SearchPastLKP";
			state_Search.predict = true;
			FSMTransitionBase fsmtransitionBase = ~new Trans_IsReloading();
			Trans_IsReloading trans_IsReloading = new Trans_IsReloading();
			Trans_CanSeeTarget trans_CanSeeTarget = new Trans_CanSeeTarget();
			FSMTransitionBase rhs = ~new Trans_CanSeeTarget();
			float num = 7f;
			Trans_And dstState2Trans = new Trans_Cooldown
			{
				cooldown = 5f
			} & new Trans_TargetLkpInRange
			{
				Range = num + 1f
			} & new Trans_TargetSurprised();
			Trans_And trans_And = new Trans_Cooldown
			{
				cooldown = 5f
			} & new Trans_IsTargetLkpInOurZone();
			Trans_And transition = new Trans_Cooldown
			{
				cooldown = 5f
			} & ~new Trans_CanSeeTarget() & (new Trans_TargetIsLowHealth() | new Trans_TargetIsUndergeared());
			state_Nothing3 + (state_Nothing4.AddTickTransition(this.dead, this.DeathTrans) + state_Nothing.AddTickTransition(this.patrol, new Trans_IsNavmeshReady()) + (parent + (state_Nothing5.AddTickBranchingTrans(this.goHide, new Trans_HasTarget(), this.surprised, dstState2Trans) + this.patrol.AddFailureTransition(this.dead, null).AddEndTransition(this.idle, null) + this.idle.AddTickTransition(this.patrol, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 10.0
			})) + (state_Nothing6.AddTickTransition(this.patrol, ~new Trans_HasTarget()) + (state_Nothing2.AddTickTransition(this.chase, fsmtransitionBase & this.RushPositionTrans) + state_Nothing8.AddTickTransition(this.goHide, trans_IsReloading | ~new Trans_TargetLkpInRange
			{
				Range = 30f
			}).AddTickTransition(this.chase, new Trans_TargetLkpInRange
			{
				Range = 20f
			}).AddTickTransition(this.dogFight, new Trans_TargetLkpInRange
			{
				Range = num
			}) + this.dogFight.AddTickTransition(this.goHide, ~new Trans_TargetLkpInRange
			{
				Range = 50f
			} | (trans_IsReloading & new Trans_Bark
			{
				category = ENPCVoicelineCategory.Reload
			})).AddTickTransition(this.chase, transition).AddTickTransition(this.chase, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 4.0
			} & fsmtransitionBase).AddFailureTransition(this.goHide, null) + this.goHide.AddTickBranchingTrans(this.dogFight, fsmtransitionBase & trans_CanSeeTarget & new Trans_TargetInRange
			{
				Range = 3f
			}, this.surprised, dstState2Trans).AddTickTransition(this.chase, transition).AddFailureTransition(this.chase, null).AddEndTransition(this.stayInCover, ~new Trans_TargetLkpInRange
			{
				Range = 50f
			} | trans_IsReloading | new Trans_RandomChance
			{
				Chance = 0.5f
			}).AddEndTransition(this.flank, trans_And) + this.stayInCover.AddTickBranchingTrans(this.chase, trans_CanSeeTarget | this.HurtTrans | (new Trans_IsTargetRunning() & new Trans_TargetInRange
			{
				Range = 20f
			}), this.goHide, trans_IsReloading).AddTickBranchingTrans(this.chase, new Trans_TargetLkpInRange
			{
				Range = 50f
			} & fsmtransitionBase & new Trans_ElapsedTimeRandomized
			{
				MinDuration = 5.0,
				MaxDuration = 10.0
			}, this.flank, trans_And).AddTickBranchingTrans(state_Nothing8, trans_CanSeeTarget, this.surprised, dstState2Trans) + this.flank.AddTickBranchingTrans(state_Nothing8, trans_CanSeeTarget, this.surprised, dstState2Trans).AddFailureTransition(this.chase, null).AddEndTransition(state_Search, null) + (state_Nothing7.AddTickBranchingTrans(state_Nothing8, trans_CanSeeTarget, this.surprised, dstState2Trans).AddTickTransition(this.flank, new Trans_Cooldown
			{
				cooldown = 5f
			} & rhs & new Trans_HeardNoise()).AddFailureTransition(this.goHide, null).AddEndTransition(this.search, new Trans_Bark
			{
				category = ENPCVoicelineCategory.Search
			}) + state_Search + this.search) + this.surprised.AddEndTransition(state_Nothing8, null)) + this.chase.AddTickBranchingTrans(this.dogFight, new Trans_CanSeeTarget() & new Trans_TargetLkpInRange
			{
				Range = num
			}, this.surprised, dstState2Trans).AddFailureTransition(this.goHide, null).AddEndTransition(state_Search, null)))) + this.dead;
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x06009154 RID: 37204 RVA: 0x0033B400 File Offset: 0x00339600
		public override void Hurt(global::HitInfo hitInfo)
		{
			this.HurtTrans.Trigger(hitInfo);
		}

		// Token: 0x06009155 RID: 37205 RVA: 0x0033B410 File Offset: 0x00339610
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008B2E RID: 35630
		public State_PatrolIdle idle = new State_PatrolIdle();

		// Token: 0x04008B2F RID: 35631
		public State_Patrol patrol = new State_Patrol();

		// Token: 0x04008B30 RID: 35632
		public State_Search search = new State_Search();

		// Token: 0x04008B31 RID: 35633
		public State_ScientistRush chase = new State_ScientistRush();

		// Token: 0x04008B32 RID: 35634
		public State_Dead dead = new State_Dead();

		// Token: 0x04008B33 RID: 35635
		public State_DogFight dogFight = new State_DogFight();

		// Token: 0x04008B34 RID: 35636
		public State_MoveToCoverHiddenFromTarget goHide = new State_MoveToCoverHiddenFromTarget();

		// Token: 0x04008B35 RID: 35637
		public State_StayInCover stayInCover = new State_StayInCover();

		// Token: 0x04008B36 RID: 35638
		public State_ScientistSurprised surprised = new State_ScientistSurprised();

		// Token: 0x04008B37 RID: 35639
		public State_Flank flank = new State_Flank();

		// Token: 0x04008B38 RID: 35640
		private Trans_Triggerable<global::HitInfo> HurtTrans;

		// Token: 0x04008B39 RID: 35641
		private Trans_Triggerable<global::HitInfo> DeathTrans;

		// Token: 0x04008B3A RID: 35642
		public Trans_Triggerable<Vector3> RushPositionTrans;

		// Token: 0x04008B3B RID: 35643
		private NpcBarkComponent _barkComponent;
	}
}
