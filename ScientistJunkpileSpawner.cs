using System;
using System.Collections.Generic;
using ConVar;
using UnityEngine;

namespace Rust.Ai.HTN.ScientistJunkpile
{
	// Token: 0x02001848 RID: 6216
	public class ScientistJunkpileSpawner : MonoBehaviour, IServerComponent, global::ISpawnGroup
	{
		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06008FEF RID: 36847 RVA: 0x00330AAC File Offset: 0x0032ECAC
		public int currentPopulation
		{
			get
			{
				return this.Spawned.Count;
			}
		}

		// Token: 0x06008FF0 RID: 36848 RVA: 0x00330ABC File Offset: 0x0032ECBC
		private void Awake()
		{
			this.SpawnPoints = base.GetComponentsInChildren<global::BaseSpawnPoint>();
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				SingletonComponent<global::SpawnHandler>.Instance.SpawnGroups.Add(this);
			}
		}

		// Token: 0x06008FF1 RID: 36849 RVA: 0x00330AE8 File Offset: 0x0032ECE8
		protected void OnDestroy()
		{
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				SingletonComponent<global::SpawnHandler>.Instance.SpawnGroups.Remove(this);
				return;
			}
			if (ConVar.AI.logIssues)
			{
				Debug.LogWarning(base.GetType().Name + ": SpawnHandler instance not found.");
			}
		}

		// Token: 0x06008FF2 RID: 36850 RVA: 0x00330B34 File Offset: 0x0032ED34
		public void Fill()
		{
			this.DoRespawn();
		}

		// Token: 0x06008FF3 RID: 36851 RVA: 0x00330B3C File Offset: 0x0032ED3C
		public void Clear()
		{
			if (this.Spawned == null)
			{
				return;
			}
			foreach (global::BaseCombatEntity baseCombatEntity in this.Spawned)
			{
				if (!(baseCombatEntity == null) && !(baseCombatEntity.gameObject == null) && !(baseCombatEntity.transform == null))
				{
					global::BaseEntity baseEntity = baseCombatEntity.gameObject.ToBaseEntity(false);
					if (baseEntity)
					{
						baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
			}
			this.Spawned.Clear();
		}

		// Token: 0x06008FF4 RID: 36852 RVA: 0x00330BE0 File Offset: 0x0032EDE0
		public void SpawnInitial()
		{
			this.nextRespawnTime = UnityEngine.Time.time + UnityEngine.Random.Range(3f, 4f);
			this.pendingRespawn = true;
		}

		// Token: 0x06008FF5 RID: 36853 RVA: 0x00330C04 File Offset: 0x0032EE04
		public void SpawnRepeating()
		{
			this.CheckIfRespawnNeeded();
		}

		// Token: 0x06008FF6 RID: 36854 RVA: 0x00330C0C File Offset: 0x0032EE0C
		public void CheckIfRespawnNeeded()
		{
			if (!this.pendingRespawn)
			{
				if (this.Spawned == null || this.Spawned.Count == 0 || this.IsAllSpawnedDead())
				{
					this.ScheduleRespawn();
					return;
				}
			}
			else if ((this.Spawned == null || this.Spawned.Count == 0 || this.IsAllSpawnedDead()) && UnityEngine.Time.time >= this.nextRespawnTime)
			{
				this.DoRespawn();
			}
		}

		// Token: 0x06008FF7 RID: 36855 RVA: 0x00330C78 File Offset: 0x0032EE78
		private bool IsAllSpawnedDead()
		{
			for (int i = 0; i < this.Spawned.Count; i++)
			{
				global::BaseCombatEntity baseCombatEntity = this.Spawned[i];
				if (!(baseCombatEntity == null) && !(baseCombatEntity.transform == null) && !baseCombatEntity.IsDestroyed && !baseCombatEntity.IsDead())
				{
					return false;
				}
				this.Spawned.RemoveAt(i);
				i--;
			}
			return true;
		}

		// Token: 0x06008FF8 RID: 36856 RVA: 0x00330CE4 File Offset: 0x0032EEE4
		public void ScheduleRespawn()
		{
			this.nextRespawnTime = UnityEngine.Time.time + UnityEngine.Random.Range(this.MinRespawnTimeMinutes, this.MaxRespawnTimeMinutes) * 60f;
			this.pendingRespawn = true;
		}

		// Token: 0x06008FF9 RID: 36857 RVA: 0x00330D10 File Offset: 0x0032EF10
		public void DoRespawn()
		{
			if (!Application.isLoading && !Application.isLoadingSave)
			{
				this.SpawnScientist();
			}
			this.pendingRespawn = false;
		}

		// Token: 0x06008FFA RID: 36858 RVA: 0x00330D30 File Offset: 0x0032EF30
		public void SpawnScientist()
		{
			if (!ConVar.AI.npc_enable)
			{
				return;
			}
			if (this.Spawned == null || this.Spawned.Count >= this.MaxPopulation)
			{
				return;
			}
			float num = this.SpawnBaseChance;
			ScientistJunkpileSpawner.JunkpileType spawnType = this.SpawnType;
			if (spawnType != ScientistJunkpileSpawner.JunkpileType.A)
			{
				if (spawnType == ScientistJunkpileSpawner.JunkpileType.G)
				{
					num = ConVar.AI.npc_junkpilespawn_chance;
				}
			}
			else
			{
				num = ConVar.AI.npc_junkpilespawn_chance;
			}
			if (UnityEngine.Random.value > num)
			{
				return;
			}
			int num2 = this.MaxPopulation - this.Spawned.Count;
			for (int i = 0; i < num2; i++)
			{
				Vector3 pos;
				Quaternion rot;
				if (!(this.GetSpawnPoint(out pos, out rot) == null))
				{
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.ScientistPrefab.resourcePath, pos, rot, false);
					if (!(baseEntity != null))
					{
						return;
					}
					baseEntity.enableSaving = false;
					baseEntity.gameObject.AwakeFromInstantiate();
					baseEntity.Spawn();
					this.Spawned.Add((global::BaseCombatEntity)baseEntity);
				}
			}
		}

		// Token: 0x06008FFB RID: 36859 RVA: 0x00330E18 File Offset: 0x0032F018
		private global::BaseSpawnPoint GetSpawnPoint(out Vector3 pos, out Quaternion rot)
		{
			global::BaseSpawnPoint baseSpawnPoint = null;
			pos = Vector3.zero;
			rot = Quaternion.identity;
			int num = UnityEngine.Random.Range(0, this.SpawnPoints.Length);
			for (int i = 0; i < this.SpawnPoints.Length; i++)
			{
				baseSpawnPoint = this.SpawnPoints[(num + i) % this.SpawnPoints.Length];
				if (baseSpawnPoint && baseSpawnPoint.gameObject.activeSelf)
				{
					break;
				}
			}
			if (baseSpawnPoint)
			{
				baseSpawnPoint.GetLocation(out pos, out rot);
			}
			return baseSpawnPoint;
		}

		// Token: 0x040089DF RID: 35295
		public global::GameObjectRef ScientistPrefab;

		// Token: 0x040089E0 RID: 35296
		[NonSerialized]
		public List<global::BaseCombatEntity> Spawned = new List<global::BaseCombatEntity>();

		// Token: 0x040089E1 RID: 35297
		[NonSerialized]
		public global::BaseSpawnPoint[] SpawnPoints;

		// Token: 0x040089E2 RID: 35298
		public int MaxPopulation = 1;

		// Token: 0x040089E3 RID: 35299
		public bool InitialSpawn;

		// Token: 0x040089E4 RID: 35300
		public float MinRespawnTimeMinutes = 120f;

		// Token: 0x040089E5 RID: 35301
		public float MaxRespawnTimeMinutes = 120f;

		// Token: 0x040089E6 RID: 35302
		public float MovementRadius = -1f;

		// Token: 0x040089E7 RID: 35303
		public bool ReducedLongRangeAccuracy;

		// Token: 0x040089E8 RID: 35304
		public ScientistJunkpileSpawner.JunkpileType SpawnType;

		// Token: 0x040089E9 RID: 35305
		[Range(0f, 1f)]
		public float SpawnBaseChance = 1f;

		// Token: 0x040089EA RID: 35306
		private float nextRespawnTime;

		// Token: 0x040089EB RID: 35307
		private bool pendingRespawn;

		// Token: 0x02001849 RID: 6217
		public enum JunkpileType
		{
			// Token: 0x040089ED RID: 35309
			A,
			// Token: 0x040089EE RID: 35310
			B,
			// Token: 0x040089EF RID: 35311
			C,
			// Token: 0x040089F0 RID: 35312
			D,
			// Token: 0x040089F1 RID: 35313
			E,
			// Token: 0x040089F2 RID: 35314
			F,
			// Token: 0x040089F3 RID: 35315
			G
		}
	}
}
