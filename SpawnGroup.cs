using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000B5A RID: 2906
public class SpawnGroup : global::BaseMonoBehaviour, IServerComponent, global::ISpawnPointUser, global::ISpawnGroup
{
	// Token: 0x0600575F RID: 22367 RVA: 0x001EF76C File Offset: 0x001ED96C
	public bool DoesGroupContainNPCs()
	{
		foreach (global::SpawnGroup.SpawnEntry spawnEntry in this.prefabs)
		{
			global::GameObjectRef prefab = spawnEntry.prefab;
			GameObject gameObject = (prefab != null) ? prefab.Get() : null;
			if (!(gameObject == null))
			{
				global::BaseCombatEntity component = gameObject.GetComponent<global::BaseCombatEntity>();
				if (!(component == null) && component.IsNpc)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x06005760 RID: 22368 RVA: 0x001EF7F4 File Offset: 0x001ED9F4
	public int currentPopulation
	{
		get
		{
			return this.spawnInstances.Count;
		}
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x06005761 RID: 22369 RVA: 0x001EF804 File Offset: 0x001EDA04
	public IEnumerable<global::SpawnPointInstance> SpawnInstances
	{
		get
		{
			return this.spawnInstances;
		}
	}

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x06005762 RID: 22370 RVA: 0x001EF80C File Offset: 0x001EDA0C
	// (set) Token: 0x06005763 RID: 22371 RVA: 0x001EF814 File Offset: 0x001EDA14
	public int ObjectsAdded { get; private set; }

	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x06005764 RID: 22372 RVA: 0x001EF820 File Offset: 0x001EDA20
	// (set) Token: 0x06005765 RID: 22373 RVA: 0x001EF828 File Offset: 0x001EDA28
	public int ObjectsRemoved { get; private set; }

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06005766 RID: 22374 RVA: 0x001EF834 File Offset: 0x001EDA34
	public int ObjectsActive
	{
		get
		{
			return this.spawnInstances.Count;
		}
	}

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06005767 RID: 22375 RVA: 0x001EF844 File Offset: 0x001EDA44
	public int SpawnPointCount
	{
		get
		{
			return this.spawnPoints.Length;
		}
	}

	// Token: 0x06005768 RID: 22376 RVA: 0x001EF850 File Offset: 0x001EDA50
	public virtual bool WantsInitialSpawn()
	{
		return this.wantsInitialSpawn;
	}

	// Token: 0x06005769 RID: 22377 RVA: 0x001EF858 File Offset: 0x001EDA58
	public virtual bool WantsTimedSpawn()
	{
		return this.respawnDelayMax != float.PositiveInfinity;
	}

	// Token: 0x0600576A RID: 22378 RVA: 0x001EF86C File Offset: 0x001EDA6C
	public float GetSpawnDelta()
	{
		return (this.respawnDelayMax + this.respawnDelayMin) * 0.5f / global::SpawnHandler.PlayerScale(ConVar.Spawn.player_scale);
	}

	// Token: 0x0600576B RID: 22379 RVA: 0x001EF88C File Offset: 0x001EDA8C
	public float GetSpawnVariance()
	{
		return (this.respawnDelayMax - this.respawnDelayMin) * 0.5f / global::SpawnHandler.PlayerScale(ConVar.Spawn.player_scale);
	}

	// Token: 0x0600576C RID: 22380 RVA: 0x001EF8AC File Offset: 0x001EDAAC
	protected void Awake()
	{
		if (global::TerrainMeta.TopologyMap == null)
		{
			return;
		}
		int topology = global::TerrainMeta.TopologyMap.GetTopology(base.transform.position);
		int num = 469762048;
		int num2 = global::MonumentInfo.TierToMask(this.Tier);
		if (num2 != num && (num2 & topology) == 0)
		{
			return;
		}
		this.spawnPoints = base.GetComponentsInChildren<global::BaseSpawnPoint>();
		if (this.WantsTimedSpawn())
		{
			this.spawnClock.Add(this.GetSpawnDelta(), this.GetSpawnVariance(), new Action(this.Spawn));
		}
		if (!this.temporary && SingletonComponent<global::SpawnHandler>.Instance)
		{
			SingletonComponent<global::SpawnHandler>.Instance.SpawnGroups.Add(this);
		}
		if (this.forceInitialSpawn)
		{
			base.Invoke(new Action(this.SpawnInitial), 1f);
		}
		this.Monument = this.FindMonument();
	}

	// Token: 0x0600576D RID: 22381 RVA: 0x001EF980 File Offset: 0x001EDB80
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

	// Token: 0x0600576E RID: 22382 RVA: 0x001EF9CC File Offset: 0x001EDBCC
	public void Fill()
	{
		if (this.isSpawnerActive)
		{
			this.Spawn(this.maxPopulation);
		}
	}

	// Token: 0x0600576F RID: 22383 RVA: 0x001EF9E4 File Offset: 0x001EDBE4
	public void Clear()
	{
		for (int i = this.spawnInstances.Count - 1; i >= 0; i--)
		{
			global::SpawnPointInstance spawnPointInstance = this.spawnInstances[i];
			global::BaseEntity baseEntity = spawnPointInstance.gameObject.ToBaseEntity(false);
			if (this.setFreeIfMovedBeyond != null && !this.setFreeIfMovedBeyond.bounds.Contains(baseEntity.transform.position))
			{
				spawnPointInstance.Retire();
			}
			else if (baseEntity)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		this.spawnInstances.Clear();
	}

	// Token: 0x06005770 RID: 22384 RVA: 0x001EFA74 File Offset: 0x001EDC74
	public bool HasSpawnedAny()
	{
		return this.spawnInstances.Count > 0;
	}

	// Token: 0x06005771 RID: 22385 RVA: 0x001EFA84 File Offset: 0x001EDC84
	public bool HasSpawned(uint prefabID)
	{
		foreach (global::SpawnPointInstance spawnPointInstance in this.spawnInstances)
		{
			global::BaseEntity baseEntity = spawnPointInstance.gameObject.ToBaseEntity(false);
			if (baseEntity && baseEntity.prefabID == prefabID)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005772 RID: 22386 RVA: 0x001EFAF4 File Offset: 0x001EDCF4
	public virtual void SpawnInitial()
	{
		if (!this.wantsInitialSpawn)
		{
			return;
		}
		if (this.isSpawnerActive)
		{
			if (this.fillOnSpawn)
			{
				this.Spawn(this.maxPopulation);
				return;
			}
			this.Spawn();
		}
	}

	// Token: 0x06005773 RID: 22387 RVA: 0x001EFB24 File Offset: 0x001EDD24
	public void SpawnRepeating()
	{
		for (int i = 0; i < this.spawnClock.events.Count; i++)
		{
			global::LocalClock.TimedEvent timedEvent = this.spawnClock.events[i];
			if (UnityEngine.Time.time > timedEvent.time)
			{
				timedEvent.delta = this.GetSpawnDelta();
				timedEvent.variance = this.GetSpawnVariance();
				this.spawnClock.events[i] = timedEvent;
			}
		}
		this.spawnClock.Tick();
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x001EFBA4 File Offset: 0x001EDDA4
	public void ObjectSpawned(global::SpawnPointInstance instance)
	{
		this.spawnInstances.Add(instance);
		int objectsAdded = this.ObjectsAdded;
		this.ObjectsAdded = objectsAdded + 1;
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x001EFBD0 File Offset: 0x001EDDD0
	public void ObjectRetired(global::SpawnPointInstance instance)
	{
		this.spawnInstances.Remove(instance);
		int objectsRemoved = this.ObjectsRemoved;
		this.ObjectsRemoved = objectsRemoved + 1;
	}

	// Token: 0x06005776 RID: 22390 RVA: 0x001EFBFC File Offset: 0x001EDDFC
	public void DelayedSpawn()
	{
		base.Invoke(new Action(this.Spawn), 1f);
	}

	// Token: 0x06005777 RID: 22391 RVA: 0x001EFC18 File Offset: 0x001EDE18
	public void Spawn()
	{
		if (this.isSpawnerActive)
		{
			this.Spawn(UnityEngine.Random.Range(this.numToSpawnPerTickMin, this.numToSpawnPerTickMax + 1));
		}
	}

	// Token: 0x06005778 RID: 22392 RVA: 0x001EFC3C File Offset: 0x001EDE3C
	protected virtual void Spawn(int numToSpawn)
	{
		if (!ConVar.AI.scientist_spawners_enabled && this.prefabs != null)
		{
			foreach (global::SpawnGroup.SpawnEntry spawnEntry in this.prefabs)
			{
				global::BaseEntity baseEntity;
				if (spawnEntry == null)
				{
					baseEntity = null;
				}
				else
				{
					global::GameObjectRef prefab = spawnEntry.prefab;
					baseEntity = ((prefab != null) ? prefab.GetEntity() : null);
				}
				global::BaseEntity baseEntity2 = baseEntity;
				if (baseEntity2 is global::ScientistNPC || baseEntity2 is global::TunnelDweller || baseEntity2 is global::UnderwaterDweller)
				{
					base.enabled = false;
					return;
				}
			}
		}
		numToSpawn = Mathf.Min(numToSpawn, this.maxPopulation - this.currentPopulation);
		for (int i = 0; i < numToSpawn; i++)
		{
			global::GameObjectRef prefab2 = this.GetPrefab();
			if (prefab2 != null && !string.IsNullOrEmpty(prefab2.guid))
			{
				Vector3 pos;
				Quaternion rot;
				global::BaseSpawnPoint spawnPoint = this.GetSpawnPoint(prefab2, out pos, out rot);
				if (spawnPoint)
				{
					global::BaseEntity baseEntity3 = global::GameManager.server.CreateEntity(prefab2.resourcePath, pos, rot, false);
					if (baseEntity3)
					{
						if (baseEntity3.enableSaving && this.BlockSpawnedEntitySaving && !(spawnPoint is global::SpaceCheckingSpawnPoint))
						{
							baseEntity3.enableSaving = false;
						}
						baseEntity3.gameObject.AwakeFromInstantiate();
						baseEntity3.Spawn();
						this.PostSpawnProcess(baseEntity3, spawnPoint);
						global::SpawnPointInstance spawnPointInstance = baseEntity3.gameObject.AddComponent<global::SpawnPointInstance>();
						spawnPointInstance.parentSpawnPointUser = this;
						spawnPointInstance.parentSpawnPoint = spawnPoint;
						spawnPointInstance.Entity = baseEntity3;
						spawnPointInstance.Notify();
					}
				}
			}
		}
	}

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06005779 RID: 22393 RVA: 0x001EFDBC File Offset: 0x001EDFBC
	protected virtual bool BlockSpawnedEntitySaving
	{
		get
		{
			return this.shouldBlockSpawnedEntitySaving;
		}
	}

	// Token: 0x0600577A RID: 22394 RVA: 0x001EFDC4 File Offset: 0x001EDFC4
	protected virtual void PostSpawnProcess(global::BaseEntity entity, global::BaseSpawnPoint spawnPoint)
	{
		global::HumanNPC humanNPC = entity as global::HumanNPC;
		if (humanNPC != null)
		{
			Vector3 position = spawnPoint.transform.position;
			bool flag = global::TerrainMeta.BiomeMap.GetBiomeMaxType(position, -1) == 16;
			bool flag2 = global::EnvironmentManager.Check(position, global::EnvironmentType.TrainTunnels | global::EnvironmentType.UnderwaterLab | global::EnvironmentType.Submarine, 0.01f);
			bool topology = global::TerrainMeta.TopologyMap.GetTopology(position, 128);
			if (flag && !flag2 && !topology && SingletonComponent<global::SpawnHandler>.Instance.JungleLoadouts != null && SingletonComponent<global::SpawnHandler>.Instance.JungleLoadouts.Length != 0)
			{
				humanNPC.EquipLoadout(SingletonComponent<global::SpawnHandler>.Instance.JungleLoadouts);
			}
		}
	}

	// Token: 0x0600577B RID: 22395 RVA: 0x001EFE4C File Offset: 0x001EE04C
	protected global::GameObjectRef GetPrefab()
	{
		float num = (float)this.prefabs.Sum(delegate(global::SpawnGroup.SpawnEntry x)
		{
			if (!this.preventDuplicates || !this.HasSpawned(x.prefab.resourceID))
			{
				return x.weight;
			}
			return 0;
		});
		if (num == 0f)
		{
			return null;
		}
		float num2 = UnityEngine.Random.Range(0f, num);
		foreach (global::SpawnGroup.SpawnEntry spawnEntry in this.prefabs)
		{
			int num3 = (this.preventDuplicates && this.HasSpawned(spawnEntry.prefab.resourceID)) ? 0 : spawnEntry.weight;
			if ((num2 -= (float)num3) <= 0f)
			{
				return spawnEntry.prefab;
			}
		}
		return this.prefabs[this.prefabs.Count - 1].prefab;
	}

	// Token: 0x0600577C RID: 22396 RVA: 0x001EFF28 File Offset: 0x001EE128
	protected virtual global::BaseSpawnPoint GetSpawnPoint(global::GameObjectRef prefabRef, out Vector3 pos, out Quaternion rot)
	{
		pos = Vector3.zero;
		rot = Quaternion.identity;
		bool flag = global::SpawnGroup.DoesRequireNavmeshToSpawn(prefabRef.Get());
		Matrix4x4 matrix4x = Matrix4x4.identity;
		Matrix4x4 matrix4x2 = Matrix4x4.identity;
		if (flag)
		{
			global::BaseEntity baseEntity = base.transform.ToBaseEntity(false);
			if (baseEntity != null)
			{
				matrix4x = baseEntity.NavMeshToWorldSpace;
				matrix4x2 = baseEntity.WorldToNavMeshSpace;
			}
		}
		int num = UnityEngine.Random.Range(0, this.spawnPoints.Length);
		for (int i = 0; i < this.spawnPoints.Length; i++)
		{
			global::BaseSpawnPoint baseSpawnPoint = this.spawnPoints[(num + i) % this.spawnPoints.Length];
			if (!(baseSpawnPoint == null) && (baseSpawnPoint.IsAvailableTo(prefabRef.Get()) || this.AllowOverlappingSpawns) && !baseSpawnPoint.HasPlayersIntersecting())
			{
				baseSpawnPoint.GetLocation(out pos, out rot);
				if (!flag)
				{
					return baseSpawnPoint;
				}
				pos = matrix4x2.MultiplyPoint(pos);
				NavMeshHit navMeshHit;
				if (NavMesh.SamplePosition(pos, out navMeshHit, 2f, -1))
				{
					pos = matrix4x.MultiplyPoint(navMeshHit.position);
					Vector3 upwards = matrix4x.MultiplyVector(navMeshHit.normal);
					rot = Quaternion.LookRotation(rot * Vector3.forward, upwards);
					return baseSpawnPoint;
				}
				if (ConVar.AI.logIssues)
				{
					Debug.LogWarning(string.Format("Failed to spawn {0} at {1} - no navmesh found", prefabRef.Get(), pos));
				}
			}
		}
		return null;
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x0600577D RID: 22397 RVA: 0x001F00AC File Offset: 0x001EE2AC
	protected virtual bool AllowOverlappingSpawns
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600577E RID: 22398 RVA: 0x001F00B0 File Offset: 0x001EE2B0
	private static bool DoesRequireNavmeshToSpawn(GameObject prefab)
	{
		global::BaseNavigator baseNavigator;
		return ConVar.AI.npc_check_spawner_is_on_navmesh && ((prefab.GetComponent<global::BaseNavigator>().Is(out baseNavigator) && baseNavigator.CanUseNavMesh) || prefab.GetComponent<Rust.Ai.Gen2.LimitedTurnNavAgent>() != null);
	}

	// Token: 0x0600577F RID: 22399 RVA: 0x001F00F0 File Offset: 0x001EE2F0
	private global::MonumentInfo FindMonument()
	{
		return base.GetComponentInParent<global::MonumentInfo>();
	}

	// Token: 0x06005780 RID: 22400 RVA: 0x001F00F8 File Offset: 0x001EE2F8
	protected virtual void OnDrawGizmos()
	{
		Gizmos.color = new Color(1f, 1f, 0f, 1f);
		Gizmos.DrawSphere(base.transform.position, 0.25f);
	}

	// Token: 0x04004579 RID: 17785
	[InspectorFlags]
	public global::MonumentTier Tier = (global::MonumentTier)-1;

	// Token: 0x0400457A RID: 17786
	public List<global::SpawnGroup.SpawnEntry> prefabs;

	// Token: 0x0400457B RID: 17787
	public int maxPopulation = 5;

	// Token: 0x0400457C RID: 17788
	public int numToSpawnPerTickMin = 1;

	// Token: 0x0400457D RID: 17789
	public int numToSpawnPerTickMax = 2;

	// Token: 0x0400457E RID: 17790
	public float respawnDelayMin = 10f;

	// Token: 0x0400457F RID: 17791
	public float respawnDelayMax = 20f;

	// Token: 0x04004580 RID: 17792
	public bool wantsInitialSpawn = true;

	// Token: 0x04004581 RID: 17793
	public bool temporary;

	// Token: 0x04004582 RID: 17794
	public bool forceInitialSpawn;

	// Token: 0x04004583 RID: 17795
	public bool preventDuplicates;

	// Token: 0x04004584 RID: 17796
	public bool isSpawnerActive = true;

	// Token: 0x04004585 RID: 17797
	public bool shouldBlockSpawnedEntitySaving = true;

	// Token: 0x04004586 RID: 17798
	public global::SpawnGroupResetBehavior resetBehavior;

	// Token: 0x04004587 RID: 17799
	public BoxCollider setFreeIfMovedBeyond;

	// Token: 0x04004588 RID: 17800
	public string category;

	// Token: 0x04004589 RID: 17801
	[NonSerialized]
	public global::MonumentInfo Monument;

	// Token: 0x0400458A RID: 17802
	public bool fillOnSpawn;

	// Token: 0x0400458B RID: 17803
	public global::BaseSpawnPoint[] spawnPoints;

	// Token: 0x0400458C RID: 17804
	public List<global::SpawnPointInstance> spawnInstances = new List<global::SpawnPointInstance>();

	// Token: 0x0400458D RID: 17805
	public global::LocalClock spawnClock = new global::LocalClock();

	// Token: 0x02000B5B RID: 2907
	[Serializable]
	public class SpawnEntry
	{
		// Token: 0x04004590 RID: 17808
		public global::GameObjectRef prefab;

		// Token: 0x04004591 RID: 17809
		public int weight = 1;

		// Token: 0x04004592 RID: 17810
		public bool mobile;
	}
}
