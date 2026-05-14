using System;
using ConVar;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001843 RID: 6211
	public class AiLocationSpawner : global::SpawnGroup
	{
		// Token: 0x06008FE6 RID: 36838 RVA: 0x003306A4 File Offset: 0x0032E8A4
		public override void SpawnInitial()
		{
			if (this.IsMainSpawner)
			{
				if (this.Location == AiLocationSpawner.SquadSpawnerLocation.MilitaryTunnels)
				{
					this.maxPopulation = ConVar.AI.npc_max_population_military_tunnels;
					this.numToSpawnPerTickMax = ConVar.AI.npc_spawn_per_tick_max_military_tunnels;
					this.numToSpawnPerTickMin = ConVar.AI.npc_spawn_per_tick_min_military_tunnels;
					this.respawnDelayMax = ConVar.AI.npc_respawn_delay_max_military_tunnels;
					this.respawnDelayMin = ConVar.AI.npc_respawn_delay_min_military_tunnels;
				}
				else
				{
					this.defaultMaxPopulation = this.maxPopulation;
					this.defaultNumToSpawnPerTickMax = this.numToSpawnPerTickMax;
					this.defaultNumToSpawnPerTickMin = this.numToSpawnPerTickMin;
				}
			}
			else
			{
				this.defaultMaxPopulation = this.maxPopulation;
				this.defaultNumToSpawnPerTickMax = this.numToSpawnPerTickMax;
				this.defaultNumToSpawnPerTickMin = this.numToSpawnPerTickMin;
			}
			base.SpawnInitial();
		}

		// Token: 0x06008FE7 RID: 36839 RVA: 0x0033074C File Offset: 0x0032E94C
		protected override void Spawn(int numToSpawn)
		{
			if (!ConVar.AI.npc_enable)
			{
				this.maxPopulation = 0;
				this.numToSpawnPerTickMax = 0;
				this.numToSpawnPerTickMin = 0;
				return;
			}
			if (numToSpawn == 0)
			{
				if (this.IsMainSpawner)
				{
					if (this.Location == AiLocationSpawner.SquadSpawnerLocation.MilitaryTunnels)
					{
						this.maxPopulation = ConVar.AI.npc_max_population_military_tunnels;
						this.numToSpawnPerTickMax = ConVar.AI.npc_spawn_per_tick_max_military_tunnels;
						this.numToSpawnPerTickMin = ConVar.AI.npc_spawn_per_tick_min_military_tunnels;
						numToSpawn = UnityEngine.Random.Range(this.numToSpawnPerTickMin, this.numToSpawnPerTickMax + 1);
					}
					else
					{
						this.maxPopulation = this.defaultMaxPopulation;
						this.numToSpawnPerTickMax = this.defaultNumToSpawnPerTickMax;
						this.numToSpawnPerTickMin = this.defaultNumToSpawnPerTickMin;
						numToSpawn = UnityEngine.Random.Range(this.numToSpawnPerTickMin, this.numToSpawnPerTickMax + 1);
					}
				}
				else
				{
					this.maxPopulation = this.defaultMaxPopulation;
					this.numToSpawnPerTickMax = this.defaultNumToSpawnPerTickMax;
					this.numToSpawnPerTickMin = this.defaultNumToSpawnPerTickMin;
					numToSpawn = UnityEngine.Random.Range(this.numToSpawnPerTickMin, this.numToSpawnPerTickMax + 1);
				}
			}
			float npc_junkpilespawn_chance = this.chance;
			AiLocationSpawner.SquadSpawnerLocation location = this.Location;
			if (location != AiLocationSpawner.SquadSpawnerLocation.JunkpileA)
			{
				if (location == AiLocationSpawner.SquadSpawnerLocation.JunkpileG)
				{
					npc_junkpilespawn_chance = ConVar.AI.npc_junkpilespawn_chance;
				}
			}
			else
			{
				npc_junkpilespawn_chance = ConVar.AI.npc_junkpilespawn_chance;
			}
			if (numToSpawn == 0 || UnityEngine.Random.value > npc_junkpilespawn_chance)
			{
				return;
			}
			numToSpawn = Mathf.Min(numToSpawn, this.maxPopulation - base.currentPopulation);
			for (int i = 0; i < numToSpawn; i++)
			{
				global::GameObjectRef prefab = base.GetPrefab();
				Vector3 pos;
				Quaternion rot;
				global::BaseSpawnPoint spawnPoint = this.GetSpawnPoint(prefab, out pos, out rot);
				if (spawnPoint)
				{
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefab.resourcePath, pos, rot, true);
					if (baseEntity)
					{
						baseEntity.Spawn();
						global::SpawnPointInstance spawnPointInstance = baseEntity.gameObject.AddComponent<global::SpawnPointInstance>();
						spawnPointInstance.parentSpawnPointUser = this;
						spawnPointInstance.parentSpawnPoint = spawnPoint;
						spawnPointInstance.Entity = baseEntity;
						spawnPointInstance.Notify();
					}
				}
			}
		}

		// Token: 0x06008FE8 RID: 36840 RVA: 0x003308FC File Offset: 0x0032EAFC
		protected override global::BaseSpawnPoint GetSpawnPoint(global::GameObjectRef prefabRef, out Vector3 pos, out Quaternion rot)
		{
			return base.GetSpawnPoint(prefabRef, out pos, out rot);
		}

		// Token: 0x040089C5 RID: 35269
		public AiLocationSpawner.SquadSpawnerLocation Location;

		// Token: 0x040089C6 RID: 35270
		public AiLocationManager Manager;

		// Token: 0x040089C7 RID: 35271
		public global::JunkPile Junkpile;

		// Token: 0x040089C8 RID: 35272
		public bool IsMainSpawner = true;

		// Token: 0x040089C9 RID: 35273
		public float chance = 1f;

		// Token: 0x040089CA RID: 35274
		private int defaultMaxPopulation;

		// Token: 0x040089CB RID: 35275
		private int defaultNumToSpawnPerTickMax;

		// Token: 0x040089CC RID: 35276
		private int defaultNumToSpawnPerTickMin;

		// Token: 0x02001844 RID: 6212
		public enum SquadSpawnerLocation
		{
			// Token: 0x040089CE RID: 35278
			MilitaryTunnels,
			// Token: 0x040089CF RID: 35279
			JunkpileA,
			// Token: 0x040089D0 RID: 35280
			JunkpileG,
			// Token: 0x040089D1 RID: 35281
			CH47,
			// Token: 0x040089D2 RID: 35282
			None,
			// Token: 0x040089D3 RID: 35283
			Compound,
			// Token: 0x040089D4 RID: 35284
			BanditTown,
			// Token: 0x040089D5 RID: 35285
			CargoShip
		}
	}
}
