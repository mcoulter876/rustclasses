using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Facepunch;
using Spatial;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F0 RID: 6384
	public class NpcNoiseManager : SingletonComponent<NpcNoiseManager>, IServerComponent
	{
		// Token: 0x060092C4 RID: 37572 RVA: 0x003431AC File Offset: 0x003413AC
		public void AddNoise(global::BaseEntity initiator, Vector3 position, NpcNoiseIntensity intensity, bool guessInitiatorPosition = false)
		{
			if (!base.IsInvoking(new Action(this.RemoveOldNoises)))
			{
				base.InvokeRepeating(new Action(this.RemoveOldNoises), 0f, 0f);
			}
			int num = this.nextNoiseId;
			this.nextNoiseId = num + 1;
			NpcNoiseEvent npcNoiseEvent = new NpcNoiseEvent(num, initiator, position, guessInitiatorPosition ? initiator.transform.position : position, intensity, Time.timeAsDouble);
			this.noiseGrid.Add(npcNoiseEvent, npcNoiseEvent.NoisePosition.x, npcNoiseEvent.NoisePosition.z);
			this.noises.Enqueue(npcNoiseEvent);
		}

		// Token: 0x060092C5 RID: 37573 RVA: 0x0034324C File Offset: 0x0034144C
		private void RemoveOldNoises()
		{
			using (TimeWarning.New("RemoveOldNoises", 0))
			{
				while (this.noises.Count > 0)
				{
					NpcNoiseEvent npcNoiseEvent = this.noises.Peek();
					if (Time.timeAsDouble - npcNoiseEvent.EventTime <= 10.0)
					{
						break;
					}
					this.noises.Dequeue();
					this.noiseGrid.Remove(npcNoiseEvent);
				}
			}
		}

		// Token: 0x060092C6 RID: 37574 RVA: 0x003432D0 File Offset: 0x003414D0
		public void GetNoisesAround(Vector3 position, float range, List<NpcNoiseEvent> results)
		{
			if (this.noiseGrid == null)
			{
				return;
			}
			this.noiseGrid.Query(position.x, position.z, range, results);
		}

		// Token: 0x060092C7 RID: 37575 RVA: 0x003432F4 File Offset: 0x003414F4
		public void OnServerProjectileHit(global::BaseEntity entity, global::ServerProjectile projectile, RaycastHit hit)
		{
			this.AddNoise(entity, projectile.transform.position, NpcNoiseIntensity.High, false);
		}

		// Token: 0x060092C8 RID: 37576 RVA: 0x0034330C File Offset: 0x0034150C
		public void OnProjectileHit(global::BaseEntity entity, global::HitInfo hit)
		{
			using (TimeWarning.New("NpcNoiseManager.OnProjectileHit", 0))
			{
				global::BaseProjectile baseProjectile;
				global::BaseMelee baseMelee;
				if (hit.Weapon.Is(out baseProjectile) || hit.Weapon.Is(out baseMelee))
				{
					global::BaseProjectile baseProjectile2;
					global::BowWeapon bowWeapon;
					if (hit.Weapon.Is(out baseProjectile2) && !hit.Weapon.Is(out bowWeapon))
					{
						this.AddNoise(entity, hit.HitPositionWorld, baseProjectile2.IsSilenced() ? NpcNoiseIntensity.Medium : NpcNoiseIntensity.High, true);
					}
					else
					{
						this.AddNoise(entity, hit.HitPositionWorld, NpcNoiseIntensity.Low, false);
					}
				}
			}
		}

		// Token: 0x060092C9 RID: 37577 RVA: 0x003433AC File Offset: 0x003415AC
		public void OnWeaponShot(global::BasePlayer player, global::BaseProjectile weapon)
		{
			using (TimeWarning.New("NpcNoiseManager.OnWeaponShot", 0))
			{
				NpcNoiseIntensity intensity = NpcNoiseIntensity.High;
				global::BowWeapon bowWeapon;
				if (weapon.Is(out bowWeapon))
				{
					intensity = NpcNoiseIntensity.Low;
				}
				else if (weapon != null && weapon.IsSilenced())
				{
					intensity = NpcNoiseIntensity.Medium;
				}
				this.AddNoise(player, player.transform.position, intensity, false);
			}
		}

		// Token: 0x060092CA RID: 37578 RVA: 0x00343418 File Offset: 0x00341618
		public void OnNpcWeaponShot(global::BaseEntity npc, global::BaseEntity target, Vector3 impactLocation)
		{
			using (TimeWarning.New("NpcNoiseManager.OnNpcWeaponShot", 0))
			{
				this.AddNoise(target, impactLocation, NpcNoiseIntensity.High, true);
			}
		}

		// Token: 0x060092CB RID: 37579 RVA: 0x00343458 File Offset: 0x00341658
		public void OnWeaponThrown(global::BasePlayer player, global::BaseMelee weapon, bool canAiHearIt)
		{
			if (canAiHearIt)
			{
				this.AddNoise(player, player.transform.position, NpcNoiseIntensity.Low, false);
			}
		}

		// Token: 0x060092CC RID: 37580 RVA: 0x00343474 File Offset: 0x00341674
		public void OnExplosion(global::BaseEntity creatorEntity, global::TimedExplosive explosive)
		{
			if (!creatorEntity.IsValid())
			{
				return;
			}
			this.AddNoise(creatorEntity, explosive.transform.position, NpcNoiseIntensity.High, true);
		}

		// Token: 0x060092CD RID: 37581 RVA: 0x00343494 File Offset: 0x00341694
		public void OnVoiceChat(global::BasePlayer player)
		{
			this.recentVoiceChatEvents[player] = Time.timeAsDouble;
			this.AddNoise(player, player.transform.position, NpcNoiseIntensity.Low, false);
		}

		// Token: 0x060092CE RID: 37582 RVA: 0x003434BC File Offset: 0x003416BC
		public void OnMeleeHit(global::BaseMelee weapon, global::HitInfo info)
		{
			global::BasePlayer ownerPlayer = weapon.GetOwnerPlayer();
			if (ownerPlayer != null)
			{
				this.AddNoise(ownerPlayer, ownerPlayer.transform.position, NpcNoiseIntensity.Low, false);
			}
		}

		// Token: 0x060092CF RID: 37583 RVA: 0x003434F0 File Offset: 0x003416F0
		public bool HasPlayerSpokenNear(global::BaseEntity querier, global::BasePlayer targetPlayer, float maxDistance = 16f)
		{
			bool result;
			using (TimeWarning.New("NpcNoiseManager.HasPlayerSpokenNear", 0))
			{
				double num;
				result = (this.recentVoiceChatEvents.TryGetValue(targetPlayer, out num) && Vector3.Distance(querier.transform.position, targetPlayer.transform.position) <= maxDistance);
			}
			return result;
		}

		// Token: 0x060092D0 RID: 37584 RVA: 0x0034355C File Offset: 0x0034175C
		public void Tick()
		{
			if (Time.timeAsDouble < this.nextTickTime)
			{
				return;
			}
			this.nextTickTime = Time.timeAsDouble + (double)UnityEngine.Random.Range(4f, 6f);
			using (TimeWarning.New("NpcNoiseManager.RemoveStaleEntries", 0))
			{
				using (PooledList<global::BasePlayer> pooledList = Pool.Get<PooledList<global::BasePlayer>>())
				{
					foreach (KeyValuePair<global::BasePlayer, double> keyValuePair in this.recentVoiceChatEvents)
					{
						global::BasePlayer basePlayer;
						double num;
						keyValuePair.Deconstruct(out basePlayer, out num);
						global::BasePlayer basePlayer2 = basePlayer;
						double num2 = num;
						if (!basePlayer2.IsValid() || Time.timeAsDouble - num2 > 1.0)
						{
							pooledList.Add(basePlayer2);
						}
					}
					foreach (global::BasePlayer key in pooledList)
					{
						double num;
						this.recentVoiceChatEvents.Remove(key, out num);
					}
				}
			}
		}

		// Token: 0x04008C59 RID: 35929
		private const float voiceChatEventMaxAge = 1f;

		// Token: 0x04008C5A RID: 35930
		private const float noiseMaxAge = 10f;

		// Token: 0x04008C5B RID: 35931
		private const float worldSize = 8096f;

		// Token: 0x04008C5C RID: 35932
		private const int cellSize = 32;

		// Token: 0x04008C5D RID: 35933
		private ConcurrentDictionary<global::BasePlayer, double> recentVoiceChatEvents = new ConcurrentDictionary<global::BasePlayer, double>();

		// Token: 0x04008C5E RID: 35934
		private Grid<NpcNoiseEvent> noiseGrid = new Grid<NpcNoiseEvent>(32, 8096f);

		// Token: 0x04008C5F RID: 35935
		private Queue<NpcNoiseEvent> noises = new Queue<NpcNoiseEvent>();

		// Token: 0x04008C60 RID: 35936
		private double nextTickTime;

		// Token: 0x04008C61 RID: 35937
		private int nextNoiseId = 1;
	}
}
