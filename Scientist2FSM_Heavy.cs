using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001890 RID: 6288
	[global::SoftRequireComponent(typeof(NpcZoneComponent), typeof(NPCEncounterTimer), typeof(NpcShootingComponent))]
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent), typeof(RootMotionPlayer), typeof(SenseComponent))]
	[global::SoftRequireComponent(typeof(BlackboardComponent), typeof(NpcBarkManager))]
	public class Scientist2FSM_Heavy : FSMComponent
	{
		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x0600914D RID: 37197 RVA: 0x0033A8EC File Offset: 0x00338AEC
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

		// Token: 0x0600914E RID: 37198 RVA: 0x0033A918 File Offset: 0x00338B18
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
			this.RushPositionTrans = new Trans_Triggerable<Vector3>();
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
				Name = "Roaming"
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
				Name = "Shoot while still"
			};
			State_Search state_Search = this.search.Clone() as State_Search;
			state_Search.Name = "SearchPastLKP";
			state_Search.predict = true;
			Trans_CanSeeTarget trans_CanSeeTarget = new Trans_CanSeeTarget();
			FSMTransitionBase fsmtransitionBase = ~new Trans_CanSeeTarget();
			Trans_And dstState2Trans = new Trans_Cooldown
			{
				cooldown = 5f
			} & new Trans_TargetSurprised();
			state_Nothing2 + (state_Nothing3.AddTickTransition(this.dead, this.DeathTrans) + state_Nothing.AddTickTransition(this.patrol, new Trans_IsNavmeshReady()) + (parent + (state_Nothing4.AddTickBranchingTrans(this.chase, new Trans_HasTarget(), this.surprised, dstState2Trans) + this.patrol.AddFailureTransition(this.dead, null).AddEndTransition(this.idle, null) + this.idle.AddTickTransition(this.patrol, new Trans_ElapsedTimeRandomized
			{
				MinDuration = 1.0,
				MaxDuration = 10.0
			})) + (state_Nothing5.AddTickTransition(this.patrol, ~new Trans_HasTarget()) + this.surprised.AddEndTransition(this.chase, null) + this.chase.AddTickTransition(state_Nothing7, trans_CanSeeTarget & new Trans_TargetLkpInRange
			{
				Range = 8f
			} & new Trans_IsMuzzleClear_Slow()).AddEndTransition(this.popOut, ~new Trans_TargetLkpInRange
			{
				Range = 3f,
				Predict = true
			}).AddEndTransition(state_Search, null) + this.popOut.AddEndTransition(state_Nothing7, trans_CanSeeTarget).AddEndTransition(state_Search, null) + state_Nothing7.AddTickTransition(this.chase, fsmtransitionBase | ~new Trans_TargetLkpInRange
			{
				Range = 10f
			} | ~new Trans_IsMuzzleClear_Slow()) + (state_Nothing6.AddTickTransition(this.chase, this.RushPositionTrans).AddTickBranchingTrans(this.chase, trans_CanSeeTarget, this.surprised, dstState2Trans).AddTickTransition(this.chase, new Trans_Cooldown
			{
				cooldown = 5f
			} & fsmtransitionBase & new Trans_HeardNoise()).AddFailureTransition(this.patrol, null).AddEndTransition(this.search, new Trans_Bark
			{
				category = ENPCVoicelineCategory.Search
			}) + state_Search + this.search)))) + this.dead;
			base.SetState(state_Nothing);
			base.SetFsmActive(true);
		}

		// Token: 0x0600914F RID: 37199 RVA: 0x0033AC78 File Offset: 0x00338E78
		public override void Hurt(global::HitInfo hitInfo)
		{
			this.HurtTrans.Trigger(hitInfo);
			if (hitInfo.HitBone == global::StringPool.Get("backpack_col"))
			{
				this.backPackHealth -= hitInfo.damageTypes.Total();
				hitInfo.damageTypes.Clear();
				if (this.explosionPrefab != null && this.backPackHealth <= 0f)
				{
					hitInfo.damageTypes.Add(DamageType.Explosion, 99999f);
					global::GameManager.server.CreateEntity(this.explosionPrefab.resourcePath, hitInfo.HitPositionWorld, Quaternion.LookRotation(hitInfo.HitNormalWorld), true).Spawn();
				}
				return;
			}
			if (!this.spokeDistractedByHeavyVoiceline && (hitInfo.damageTypes.Has(DamageType.Bullet) || hitInfo.damageTypes.Has(DamageType.Arrow)) && this.BarkComponent.PlayVoicelineFromCategory(ENPCVoicelineCategory.DistractedByHeavy, null))
			{
				this.spokeDistractedByHeavyVoiceline = true;
			}
		}

		// Token: 0x06009150 RID: 37200 RVA: 0x0033AD58 File Offset: 0x00338F58
		public override bool OnDied(global::HitInfo hitInfo)
		{
			this.DeathTrans.Trigger(hitInfo);
			return false;
		}

		// Token: 0x04008B1D RID: 35613
		public State_PatrolIdle idle = new State_PatrolIdle();

		// Token: 0x04008B1E RID: 35614
		public State_Patrol patrol = new State_Patrol();

		// Token: 0x04008B1F RID: 35615
		public State_Search search = new State_Search();

		// Token: 0x04008B20 RID: 35616
		public State_ScientistRush chase = new State_ScientistRush();

		// Token: 0x04008B21 RID: 35617
		public State_MoveToPointWithLosOnTarget popOut = new State_MoveToPointWithLosOnTarget();

		// Token: 0x04008B22 RID: 35618
		public State_Dead dead = new State_Dead();

		// Token: 0x04008B23 RID: 35619
		public State_ScientistSurprised surprised = new State_ScientistSurprised();

		// Token: 0x04008B24 RID: 35620
		private Trans_Triggerable<global::HitInfo> HurtTrans;

		// Token: 0x04008B25 RID: 35621
		private Trans_Triggerable<global::HitInfo> DeathTrans;

		// Token: 0x04008B26 RID: 35622
		public Trans_Triggerable<Vector3> RushPositionTrans;

		// Token: 0x04008B27 RID: 35623
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008B28 RID: 35624
		private bool spokeDistractedByHeavyVoiceline;

		// Token: 0x04008B29 RID: 35625
		public global::GameObjectRef explosionPrefab;

		// Token: 0x04008B2A RID: 35626
		public global::GameObjectRef bulletEffect;

		// Token: 0x04008B2B RID: 35627
		public global::SoundDefinition backpackHitSound;

		// Token: 0x04008B2C RID: 35628
		public float bulletSpeed = 35f;

		// Token: 0x04008B2D RID: 35629
		public float backPackHealth = 110f;
	}
}
