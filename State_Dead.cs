using System;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018AD RID: 6317
	[Serializable]
	public class State_Dead : FSMStateBase, IParametrized<global::HitInfo>
	{
		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060091B4 RID: 37300 RVA: 0x0033E4B8 File Offset: 0x0033C6B8
		private Action StartRagdollAction
		{
			get
			{
				Action result;
				if ((result = this._startRagdollAction) == null)
				{
					result = (this._startRagdollAction = new Action(this.StartRagdoll));
				}
				return result;
			}
		}

		// Token: 0x060091B5 RID: 37301 RVA: 0x0033E4E4 File Offset: 0x0033C6E4
		public void SetParameter(global::HitInfo parameter)
		{
			if (this.HitInfo != null)
			{
				Facepunch.Pool.Free<global::HitInfo>(ref this.HitInfo);
			}
			if (parameter == null)
			{
				Debug.LogWarning("No parameter set for death state");
			}
			this.HitInfo = Facepunch.Pool.Get<global::HitInfo>();
			this.HitInfo.CopyFrom(parameter);
		}

		// Token: 0x060091B6 RID: 37302 RVA: 0x0033E520 File Offset: 0x0033C720
		public override EFSMStateStatus OnStateEnter()
		{
			if (this.HitInfo != null && this.HitInfo.InitiatorPlayer != null && !this.HitInfo.InitiatorPlayer.IsNpc)
			{
				global::BasePlayer initiatorPlayer = this.HitInfo.InitiatorPlayer;
				BaseNPC2 baseNPC;
				if (this.Owner.Is(out baseNPC) && baseNPC.IsAnimal)
				{
					initiatorPlayer.GiveAchievement("KILL_ANIMAL", false);
				}
				if (!string.IsNullOrEmpty(this.deathStatName))
				{
					initiatorPlayer.stats.Add(this.deathStatName, 1, (global::Stats)5);
					initiatorPlayer.stats.Save(false);
				}
				global::BaseCombatEntity baseCombatEntity = this.Owner as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					initiatorPlayer.LifeStoryKill(baseCombatEntity);
				}
			}
			if (!this.CorpsePrefab.isValid)
			{
				this.Owner.Kill(global::BaseNetworkable.DestroyMode.None);
				return base.OnStateEnter();
			}
			if (this.forwardMotionDeathAnim != null && base.Agent.IsSpeedGTE(LimitedTurnNavAgent.Speeds.Run))
			{
				this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.forwardMotionDeathAnim);
				float num = Mathf.Max(0f, this.forwardMotionDeathAnim.inPlaceAnimation.length - this.ragdollWhenAnimRemainingTimeIsBelow);
				this.Owner.Invoke(this.StartRagdollAction, num + ConVar.AI.defaultInterpolationDelay);
			}
			else if (this.staticDeathAnim != null && this.HitInfo != null && Vector3.Dot(this.HitInfo.attackNormal, this.Owner.transform.forward) < 0f)
			{
				this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.staticDeathAnim);
				float num2 = Mathf.Max(0f, this.staticDeathAnim.inPlaceAnimation.length - this.ragdollWhenAnimRemainingTimeIsBelow);
				this.Owner.Invoke(this.StartRagdollAction, num2 + ConVar.AI.defaultInterpolationDelay);
			}
			else
			{
				this.StartRagdoll();
			}
			return base.OnStateEnter();
		}

		// Token: 0x060091B7 RID: 37303 RVA: 0x0033E704 File Offset: 0x0033C904
		private void StartRagdoll()
		{
			global::BaseCorpse baseCorpse = this.Owner.DropCorpse(this.CorpsePrefab.resourcePath, (global::BasePlayer.PlayerFlags)0, null);
			global::LootableCorpse lootableCorpse;
			if (baseCorpse.Is(out lootableCorpse))
			{
				lootableCorpse.TakeFrom(this.Owner, this.CreateInventory());
				global::PrefabInformation prefabInformation = global::PrefabAttribute.server.Find<global::PrefabInformation>(this.Owner.prefabID);
				if (prefabInformation != null && prefabInformation.title.IsValid())
				{
					lootableCorpse.playerName = prefabInformation.title.translated;
				}
				else
				{
					lootableCorpse.playerName = this.Owner.GetType().Name;
				}
				lootableCorpse.Spawn();
				baseCorpse.TakeChildren(this.Owner);
				if (this.LootSpawnSlots.Length != 0)
				{
					foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot in this.LootSpawnSlots)
					{
						for (int j = 0; j < lootSpawnSlot.numberToSpawn; j++)
						{
							if (UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot.probability)
							{
								lootSpawnSlot.definition.SpawnIntoContainer(lootableCorpse.containers[0], default(global::ItemOwnershipShare), null);
							}
						}
					}
				}
			}
			else if (baseCorpse != null)
			{
				baseCorpse.Spawn();
				baseCorpse.TakeChildren(this.Owner);
			}
			this.Owner.Invoke(new Action(this.Owner.KillMessage), 0.5f);
		}

		// Token: 0x060091B8 RID: 37304 RVA: 0x0033E86C File Offset: 0x0033CA6C
		public override void OnStateExit()
		{
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
			Facepunch.Pool.Free<global::HitInfo>(ref this.HitInfo);
			base.OnStateExit();
		}

		// Token: 0x060091B9 RID: 37305 RVA: 0x0033E894 File Offset: 0x0033CA94
		private global::ItemContainer CreateInventory()
		{
			global::ItemContainer itemContainer = new global::ItemContainer
			{
				entityOwner = this.Owner
			};
			itemContainer.ServerInitialize(null, 24);
			if (!itemContainer.uid.IsValid)
			{
				itemContainer.GiveUID();
			}
			return itemContainer;
		}

		// Token: 0x04008BAC RID: 35756
		[SerializeField]
		private string deathStatName;

		// Token: 0x04008BAD RID: 35757
		[SerializeField]
		private global::GameObjectRef CorpsePrefab;

		// Token: 0x04008BAE RID: 35758
		[SerializeField]
		private global::RootMotionData staticDeathAnim;

		// Token: 0x04008BAF RID: 35759
		[SerializeField]
		private global::RootMotionData forwardMotionDeathAnim;

		// Token: 0x04008BB0 RID: 35760
		[SerializeField]
		private float ragdollWhenAnimRemainingTimeIsBelow = 0.5f;

		// Token: 0x04008BB1 RID: 35761
		[SerializeField]
		private global::LootContainer.LootSpawnSlot[] LootSpawnSlots;

		// Token: 0x04008BB2 RID: 35762
		private global::HitInfo HitInfo;

		// Token: 0x04008BB3 RID: 35763
		private RootMotionPlayer.PlayServerState animState;

		// Token: 0x04008BB4 RID: 35764
		private Action _startRagdollAction;
	}
}
