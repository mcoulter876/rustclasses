using System;
using UnityEngine;

// Token: 0x02000B50 RID: 2896
public class IndividualSpawner : global::BaseMonoBehaviour, IServerComponent, global::ISpawnPointUser, global::ISpawnGroup
{
	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x06005734 RID: 22324 RVA: 0x001EEE14 File Offset: 0x001ED014
	public int currentPopulation
	{
		get
		{
			if (!(this.spawnInstance == null))
			{
				return 1;
			}
			return 0;
		}
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x06005735 RID: 22325 RVA: 0x001EEE28 File Offset: 0x001ED028
	public bool IsSpawned
	{
		get
		{
			return this.spawnInstance != null;
		}
	}

	// Token: 0x06005736 RID: 22326 RVA: 0x001EEE38 File Offset: 0x001ED038
	protected void Awake()
	{
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			SingletonComponent<global::SpawnHandler>.Instance.SpawnGroups.Add(this);
			return;
		}
		Debug.LogWarning(base.GetType().Name + ": SpawnHandler instance not found.");
	}

	// Token: 0x06005737 RID: 22327 RVA: 0x001EEE74 File Offset: 0x001ED074
	protected void OnDestroy()
	{
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			SingletonComponent<global::SpawnHandler>.Instance.SpawnGroups.Remove(this);
			return;
		}
		Debug.LogWarning(base.GetType().Name + ": SpawnHandler instance not found.");
	}

	// Token: 0x06005738 RID: 22328 RVA: 0x001EEEB0 File Offset: 0x001ED0B0
	protected void OnDrawGizmosSelected()
	{
		Bounds bounds;
		if (this.TryGetEntityBounds(out bounds))
		{
			Gizmos.color = Color.yellow;
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawCube(bounds.center, bounds.size);
		}
	}

	// Token: 0x06005739 RID: 22329 RVA: 0x001EEEF4 File Offset: 0x001ED0F4
	public void ObjectSpawned(global::SpawnPointInstance instance)
	{
		this.spawnInstance = instance;
	}

	// Token: 0x0600573A RID: 22330 RVA: 0x001EEF00 File Offset: 0x001ED100
	public void ObjectRetired(global::SpawnPointInstance instance)
	{
		this.spawnInstance = null;
		this.nextSpawnTime = Time.time + UnityEngine.Random.Range(this.respawnDelayMin, this.respawnDelayMax);
	}

	// Token: 0x0600573B RID: 22331 RVA: 0x001EEF28 File Offset: 0x001ED128
	public void Fill()
	{
		if (this.oneTimeSpawner)
		{
			return;
		}
		this.TrySpawnEntity();
	}

	// Token: 0x0600573C RID: 22332 RVA: 0x001EEF3C File Offset: 0x001ED13C
	public void SpawnInitial()
	{
		this.TrySpawnEntity();
	}

	// Token: 0x0600573D RID: 22333 RVA: 0x001EEF44 File Offset: 0x001ED144
	public void Clear()
	{
		if (this.IsSpawned)
		{
			global::BaseEntity baseEntity = this.spawnInstance.gameObject.ToBaseEntity(false);
			if (baseEntity != null)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x0600573E RID: 22334 RVA: 0x001EEF7C File Offset: 0x001ED17C
	public void SpawnRepeating()
	{
		if (this.IsSpawned || this.oneTimeSpawner)
		{
			return;
		}
		if (Time.time >= this.nextSpawnTime)
		{
			this.TrySpawnEntity();
		}
	}

	// Token: 0x0600573F RID: 22335 RVA: 0x001EEFA4 File Offset: 0x001ED1A4
	public bool HasSpaceToSpawn()
	{
		if (this.useCustomBoundsCheckMask)
		{
			return global::SpawnHandler.CheckBounds(this.entityPrefab.Get(), base.transform.position, base.transform.rotation, Vector3.one, this.customBoundsCheckMask);
		}
		return SingletonComponent<global::SpawnHandler>.Instance.CheckBounds(this.entityPrefab.Get(), base.transform.position, base.transform.rotation, Vector3.one);
	}

	// Token: 0x06005740 RID: 22336 RVA: 0x001EF01C File Offset: 0x001ED21C
	public virtual void TrySpawnEntity()
	{
		if (!this.isSpawnerActive)
		{
			return;
		}
		if (this.IsSpawned)
		{
			return;
		}
		if (!this.HasSpaceToSpawn())
		{
			this.nextSpawnTime = Time.time + UnityEngine.Random.Range(this.respawnDelayMin, this.respawnDelayMax);
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityPrefab.resourcePath, base.transform.position, base.transform.rotation, false);
		if (baseEntity != null)
		{
			if (!this.oneTimeSpawner)
			{
				baseEntity.enableSaving = false;
			}
			baseEntity.gameObject.AwakeFromInstantiate();
			baseEntity.Spawn();
			global::SpawnPointInstance spawnPointInstance = baseEntity.gameObject.AddComponent<global::SpawnPointInstance>();
			spawnPointInstance.parentSpawnPointUser = this;
			spawnPointInstance.Notify();
			return;
		}
		Debug.LogError("IndividualSpawner failed to spawn entity.", base.gameObject);
	}

	// Token: 0x06005741 RID: 22337 RVA: 0x001EF0E0 File Offset: 0x001ED2E0
	public bool TryGetEntityBounds(out Bounds result)
	{
		if (this.entityPrefab != null)
		{
			GameObject gameObject = this.entityPrefab.Get();
			if (gameObject != null)
			{
				global::BaseEntity component = gameObject.GetComponent<global::BaseEntity>();
				if (component != null)
				{
					result = component.bounds;
					return true;
				}
			}
		}
		result = default(Bounds);
		return false;
	}

	// Token: 0x0400454C RID: 17740
	public global::GameObjectRef entityPrefab;

	// Token: 0x0400454D RID: 17741
	public float respawnDelayMin = 10f;

	// Token: 0x0400454E RID: 17742
	public float respawnDelayMax = 20f;

	// Token: 0x0400454F RID: 17743
	public bool useCustomBoundsCheckMask;

	// Token: 0x04004550 RID: 17744
	public LayerMask customBoundsCheckMask;

	// Token: 0x04004551 RID: 17745
	[Tooltip("Simply spawns the entity once. No respawning. Entity can be saved if desired.")]
	[SerializeField]
	public bool oneTimeSpawner;

	// Token: 0x04004552 RID: 17746
	internal bool isSpawnerActive = true;

	// Token: 0x04004553 RID: 17747
	public global::SpawnPointInstance spawnInstance;

	// Token: 0x04004554 RID: 17748
	public float nextSpawnTime = -1f;
}
