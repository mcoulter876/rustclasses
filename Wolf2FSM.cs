using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A5 RID: 6309
	public class Wolf2FSM : FSMComponent
	{
		// Token: 0x06009191 RID: 37265 RVA: 0x0033CB70 File Offset: 0x0033AD70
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
			State_Circle state_Circle = new State_Circle
			{
				radius = 2f,
				speed = LimitedTurnNavAgent.Speeds.Sprint,
				Name = "Combo circle"
			};
			State_MoveToTarget state_MoveToTarget = new State_MoveToTarget
			{
				speed = LimitedTurnNavAgent.Speeds.Walk,
				decelerationOverride = 6f,
				Name = "Step forward"
			};
			State_MoveToLastReachablePointNearTarget state_MoveToLastReachablePointNearTarget = new State_MoveToLastReachablePointNearTarget
			{
				speed = LimitedTurnNavAgent.Speeds.Sprint,
				succeedWhenDestinationIsReached = true,
				Name = "Go to last destination"
			};
			FSMStateBase fsmstateBase = this.leapAway.Clone();
			fsmstateBase.Name = "Leap away unreachable";
			State_Flee state_Flee = new State_Flee
			{
				distance = 8f,
				desiredDistance = 16f,
				Name = "Flee fire after attack"
			};
			FSMStateBase fsmstateBase2 = state_Circle.Clone();
			fsmstateBase2.Name = "Circle short fire";
			FSMStateBase fsmstateBase3 = this.charge.Clone();
			fsmstateBase3.Name = "Charge fire";
			FSMStateBase fsmstateBase4 = this.attack.Clone();
			fsmstateBase4.Name = "Attack fire";
			this.DeathTrans = new Trans_Triggerable_HitInfo();
			this.HurtTrans = new Trans_Triggerable_HitInfo();
			Trans_Triggerable PathFailedTrans = new Trans_Triggerable();
			base.baseEntity.GetComponent<LimitedTurnNavAgent>().onPathFailed.AddListener(delegate()
			{
				PathFailedTrans.Trigger();
			});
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
			this.BarkTrans = new Trans_Triggerable<global::BaseEntity>();
			this.AllyGotHurtNearby = new Trans_Triggerable<global::BaseEntity>();
			this.HowlTrans = new Trans_Triggerable<global::BaseEntity>();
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
				Name = "Not hurt"
			};
			State_Nothing state_Nothing9 = new State_Nothing
			{
				Name = "No fire"
			};
			State_Nothing state_Nothing10 = new State_Nothing
			{
				Name = "Reachable"
			};
			State_Nothing state_Nothing11 = new State_Nothing
			{
				Name = "Unreachable"
			};
			State_Nothing state_Nothing12 = new State_Nothing
			{
				Name = "Fire"
			};
			State_Nothing state_Nothing13 = new State_Nothing
			{
				Name = "Fire melee reac"
			};
			State_Nothing state_Nothing14 = new State_Nothing
			{
				Name = "Ready to help"
			};
			State_Nothing state_Nothing15 = new State_Nothing
			{
				Name = "Fire entry"
			};
			State_Nothing state_Nothing16 = new State_Nothing
			{
				Name = "Combat entry"
			};
			State_Nothing state_Nothing17 = new State_Nothing
			{
				Name = "Random post idle wait"
			};
			state_Nothing2.AddChildren(state_Nothing3.AddTickTransition(this.dead, this.DeathTrans).AddChildren(state_Nothing.AddTickTransition(this.roam, new Trans_IsNavmeshReady()), state_Nothing4.AddTickTransition(state_Nothing, new Trans_IsNavmeshReady
			{
				Inverted = true
			}).AddChildren(state_Nothing8.AddTickTransition(this.hurt, this.HurtTrans).AddChildren(state_Nothing6.AddTickTransition(this.dead, PathFailedTrans).AddTickTransition(this.approach, this.HowlTrans).AddTickTransition(state_Nothing16, new Trans_HasTarget()).AddTickTransition(this.approachFood, new Trans_SeesFood()).AddChildren(this.roam.AddEndTransition(this.sleep, new Trans_RandomChance
			{
				Chance = 0.25f
			}).AddEndTransition(this.randomIdle, null), this.sleep.AddEndTransition(this.roam, null), this.randomIdle.AddEndTransition(state_Nothing17, null), state_Nothing17.AddTickTransition(this.roam, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 0.0,
				MaxDuration = 3.0
			}), null, null, null, null, null, null), state_Nothing7.AddTickTransition(this.roam, new Trans_HasTarget
			{
				Inverted = true
			}).AddTickTransition(this.flee, EncounterEndTrans).AddTickTransition(this.flee, new Trans_TargetIsInSafeZone()).AddChildren(state_Nothing10.AddTickTransition(this.flee, new Trans_IsInWater_Slow() | new Trans_IsTargetInWater()).AddTickTransition(state_MoveToLastReachablePointNearTarget, PathFailedTrans).AddChildren(state_Nothing9.AddTickTransition(state_Nothing15, new Trans_TargetIsNearFire
			{
				onlySeeFireWhenClose = true
			}).AddChildren(state_Nothing16.AddTickTransition(this.howl, new Trans_HasBlackboardBool
			{
				Key = "WolfNearbyAlreadyHowled",
				Inverted = true
			}).AddTickTransition(this.approach, new Trans_AlwaysValid()), state_Nothing14.AddTickTransition(this.flee, new Trans_And
			{
				this.AllyGotHurtNearby,
				new Trans_TargetIsNearFire()
			}).AddTickTransition(this.fastApproach, this.AllyGotHurtNearby).AddTickTransition(this.charge, this.BarkTrans).AddChildren(this.howl.AddTickTransition(this.approach, new Trans_TargetInRange
			{
				Range = 12f
			}).AddEndTransition(this.approach, null), this.approach.AddTickBranchingTrans(this.charge, new Trans_TargetInRange
			{
				Range = 12f
			}, this.bark, new Trans_HasBlackboardBool
			{
				Key = "WolfNearbyAlreadyBarked",
				Inverted = true
			}).AddTickTransition(this.approachFood, new Trans_And
			{
				new Trans_SeesFood(),
				new Trans_HasBlackboardBool
				{
					Key = "TriedToApproachUnreachableFood",
					Inverted = true
				}
			}), null, null, null, null, null, null, null, null), this.bark.AddTickTransition(this.charge, new Trans_TargetInRange
			{
				Range = 2f
			}).AddEndTransition(this.charge, null), this.charge.AddTickTransition(this.fastApproach, this.AllyGotHurtNearby).AddTickTransition(this.attack, new Trans_TargetInRange
			{
				Range = 2f
			}).AddTickTransition(this.approach, new Trans_ElapsedTime
			{
				Duration = 5.0
			}).AddFailureTransition(state_MoveToLastReachablePointNearTarget, null), this.attack.AddEndTransition(this.leapAway, new Trans_TargetInFront
			{
				Angle = 120f,
				Inverted = true
			}).AddEndTransition(state_Circle, null), this.leapAway.AddEndTransition(state_Circle, null), state_Circle.AddTickTransition(this.charge, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 0.75,
				MaxDuration = 1.5
			}).AddEndTransition(this.charge, null), this.reacCircle.AddTickTransition(this.reacCircle, this.AllyGotHurtNearby).AddTickTransition(this.charge, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 2.0,
				MaxDuration = 4.0
			}).AddEndTransition(this.charge, null), this.fastApproach.AddTickTransition(this.reacCircle, new Trans_TargetInRange
			{
				Range = this.reacCircle.radius + 5f
			}).AddTickTransition(this.charge, this.BarkTrans), this.fleeForHowl.AddEndTransition(this.howl, null)), state_Nothing12.AddTickTransition(this.flee, PathFailedTrans).AddTickTransition(this.flee, this.AllyGotHurtNearby).AddChildren(state_Nothing15.AddTickTransition(this.intimidated, new Trans_TargetInRange
			{
				Range = 12f
			}).AddTickTransition(this.growlFire, new Trans_HasBlackboardBool
			{
				Key = "AlreadyGrowled",
				Inverted = true
			}).AddTickTransition(this.approachFire, new Trans_AlwaysValid()), state_Nothing13.AddTickBranchingTrans(this.intimidated, FireMeleeTrans, this.growlFire, new Trans_RandomChance
			{
				Chance = 0.75f
			}).AddChildren(this.approachFire.AddTickTransition(fsmstateBase2, new Trans_TargetInRange
			{
				Range = 5f
			}).AddTickTransition(this.fastApproach, new Trans_TargetIsNearFire
			{
				Inverted = true
			}).AddTickTransition(this.fastApproach, new Trans_TargetInRange
			{
				Range = 21f,
				Inverted = true
			}), state_MoveToTarget.AddTickTransition(fsmstateBase2, new Trans_TargetInRange
			{
				Range = 5f
			}).AddTickTransition(this.approachFire, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 3.0
			}), null, null, null, null, null, null, null, null), this.growlFire.AddTickTransition(this.intimidated, FireMeleeTrans).AddTickTransition(fsmstateBase2, new Trans_TargetInRange
			{
				Range = 5f
			}).AddEndTransition(this.approachFire, null), fsmstateBase2.AddTickTransition(fsmstateBase3, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 0.5,
				MaxDuration = 1.25
			}).AddEndTransition(fsmstateBase3, null), fsmstateBase3.AddTickTransition(fsmstateBase4, new Trans_TargetInRange
			{
				Range = 2f
			}), fsmstateBase4.AddEndTransition(state_Flee, null), this.intimidated.AddEndTransition(this.fleeFire, null), this.fleeFire.AddEndTransition(state_MoveToTarget, null), state_Flee.AddEndTransition(state_MoveToTarget, null), null), null, null, null, null, null, null, null, null), state_Nothing11.AddChildren(state_MoveToLastReachablePointNearTarget.AddFailureTransition(this.flee, null).AddTickTransition(this.flee, FireMeleeTrans).AddTickTransition(this.charge, new Trans_CanReachTarget_Slow()).AddEndTransition(this.charge, new Trans_CanReachTarget_Slow()).AddEndTransition(this.attackUnreachable, null).AddEndTransition(this.flee, null), fsmstateBase.AddEndTransition(state_MoveToLastReachablePointNearTarget, null), null, null, null, null, null, null, null, null), this.flee.AddTickTransition(this.dead, PathFailedTrans).AddEndTransition(this.fastApproach, new Trans_TargetInRange
			{
				Range = this.flee.desiredDistance
			}).AddEndTransition(this.roam, null), null, null, null, null, null, null, null), state_Nothing5.AddTickTransition(state_Nothing15, new Trans_TargetIsNearFire
			{
				onlySeeFireWhenClose = true
			}).AddTickTransition(this.approach, this.HowlTrans).AddTickTransition(this.fastApproach, this.AllyGotHurtNearby).AddTickTransition(this.charge, this.BarkTrans).AddTickTransition(this.roam, new Trans_SeesFood
			{
				Inverted = true
			}).AddChildren(this.approachFood.AddTickTransition(this.growlFood, new Trans_TargetInRange
			{
				Range = 12f
			}).AddFailureTransition(this.roam, null).AddEndTransition(this.eatFood, null), this.eatFood.AddTickTransition(this.growlFood, new Trans_TargetInRange
			{
				Range = 12f
			}).AddFailureTransition(this.roam, null).AddEndTransition(this.roam, null), this.growlFood.AddTickTransition(this.bark, new Trans_TargetInRange
			{
				Range = 5f
			}).AddEndTransition(this.bark, new Trans_TargetInRange
			{
				Range = 12f
			}).AddEndTransition(this.approachFood, null), null, null, null, null, null, null, null), null, null, null, null, null, null, null), this.hurt.AddEndTransition(this.flee, new Trans_IsHealthBelowPercentage()).AddEndTransition(this.flee, new Trans_HasBlackboardBool
			{
				Key = "HitByFire"
			}).AddEndTransition(this.flee, new Trans_TargetIsNearFire()).AddEndTransition(this.flee, new Trans_TargetInRange
			{
				Range = 50f,
				Inverted = true
			}).AddEndTransition(this.fleeForHowl, new Trans_InitialAlliesNotFighting()).AddEndTransition(this.charge, new Trans_And
			{
				new Trans_RandomChance
				{
					Chance = 0.5f
				},
				new Trans_TargetInRange
				{
					Range = 12f
				}
			}).AddEndTransition(this.reacCircle, new Trans_TargetInRange
			{
				Range = this.reacCircle.radius + 5f
			}).AddEndTransition(this.fastApproach, null), null, null, null, null, null, null, null, null), this.attackUnreachable.AddFailureTransition(this.flee, null).AddEndTransition(this.flee, new Trans_TargetIsNearFire()).AddEndTransition(fsmstateBase, null), null, null, null, null, null, null, null), this.dead, null, null, null, null, null, null, null, null);
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x06009192 RID: 37266 RVA: 0x0033D810 File Offset: 0x0033BA10
		public override void Hurt(global::HitInfo hitInfo)
		{
			if (!base.GetComponent<SenseComponent>().CanTarget(hitInfo.Initiator))
			{
				return;
			}
			if (!hitInfo.Initiator.IsNonNpcPlayer() && UnityEngine.Random.value > 0.5f)
			{
				return;
			}
			this.HurtTrans.Trigger(hitInfo);
			if (base.CurrentState != this.hurt && base.CurrentState != this.dead)
			{
				base.ForceTickOnTheNextUpdate();
			}
		}

		// Token: 0x06009193 RID: 37267 RVA: 0x0033D87C File Offset: 0x0033BA7C
		public void Intimidate(global::BaseEntity target)
		{
			this.AllyGotHurtNearby.Trigger(target);
		}

		// Token: 0x06009194 RID: 37268 RVA: 0x0033D88C File Offset: 0x0033BA8C
		public void Howl(global::BaseEntity target)
		{
			this.HowlTrans.Trigger(target);
		}

		// Token: 0x06009195 RID: 37269 RVA: 0x0033D89C File Offset: 0x0033BA9C
		public void Bark(global::BaseEntity target)
		{
			this.BarkTrans.Trigger(target);
		}

		// Token: 0x06009196 RID: 37270 RVA: 0x0033D8AC File Offset: 0x0033BAAC
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008B76 RID: 35702
		public State_PlayRandomAnimation randomIdle = new State_PlayRandomAnimation();

		// Token: 0x04008B77 RID: 35703
		public State_Roam roam = new State_Roam();

		// Token: 0x04008B78 RID: 35704
		public State_Howl howl = new State_Howl();

		// Token: 0x04008B79 RID: 35705
		public State_CircleDynamic approach = new State_CircleDynamic();

		// Token: 0x04008B7A RID: 35706
		public State_Bark bark = new State_Bark();

		// Token: 0x04008B7B RID: 35707
		public State_Growl growlFire = new State_Growl();

		// Token: 0x04008B7C RID: 35708
		public State_ApproachFire approachFire = new State_ApproachFire();

		// Token: 0x04008B7D RID: 35709
		public State_FleeFire fleeFire = new State_FleeFire();

		// Token: 0x04008B7E RID: 35710
		public State_MoveToTarget charge = new State_MoveToTarget();

		// Token: 0x04008B7F RID: 35711
		public State_Attack attack = new State_Attack();

		// Token: 0x04008B80 RID: 35712
		public State_PlayAnimationRM leapAway = new State_PlayAnimationRM();

		// Token: 0x04008B81 RID: 35713
		public State_Circle reacCircle = new State_Circle();

		// Token: 0x04008B82 RID: 35714
		public State_CircleDynamic fastApproach = new State_CircleDynamic();

		// Token: 0x04008B83 RID: 35715
		public State_WolfHurt hurt = new State_WolfHurt();

		// Token: 0x04008B84 RID: 35716
		public State_Intimidated intimidated = new State_Intimidated();

		// Token: 0x04008B85 RID: 35717
		public State_Flee flee = new State_Flee();

		// Token: 0x04008B86 RID: 35718
		public State_Flee fleeForHowl = new State_Flee();

		// Token: 0x04008B87 RID: 35719
		public State_Dead dead = new State_Dead();

		// Token: 0x04008B88 RID: 35720
		public State_ApproachFood approachFood = new State_ApproachFood();

		// Token: 0x04008B89 RID: 35721
		public State_EatFood eatFood = new State_EatFood();

		// Token: 0x04008B8A RID: 35722
		public State_PlayAnimationRM growlFood = new State_PlayAnimationRM();

		// Token: 0x04008B8B RID: 35723
		public State_PlayAnimLoop sleep = new State_PlayAnimLoop();

		// Token: 0x04008B8C RID: 35724
		public State_AttackUnreachable attackUnreachable = new State_AttackUnreachable();

		// Token: 0x04008B8D RID: 35725
		private Trans_Triggerable_HitInfo HurtTrans;

		// Token: 0x04008B8E RID: 35726
		private Trans_Triggerable_HitInfo DeathTrans;

		// Token: 0x04008B8F RID: 35727
		private Trans_Triggerable<global::BaseEntity> AllyGotHurtNearby;

		// Token: 0x04008B90 RID: 35728
		private Trans_Triggerable<global::BaseEntity> HowlTrans;

		// Token: 0x04008B91 RID: 35729
		private Trans_Triggerable<global::BaseEntity> BarkTrans;
	}
}
