using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000886 RID: 2182
public class ConvarTimedPrefabSpawner : global::BaseMonoBehaviour, IServerComponent
{
	// Token: 0x06004A1A RID: 18970 RVA: 0x001B04B4 File Offset: 0x001AE6B4
	public void FixedUpdate()
	{
		if (global::ConvarTimedPrefabSpawner.prefab_spawn_interval == 0f || this.prefabsToSpawn.Count == 0)
		{
			return;
		}
		if (this.timeSinceLastSpawn >= global::ConvarTimedPrefabSpawner.prefab_spawn_interval + this.randomIntervalOffset)
		{
			this.timeSinceLastSpawn = 0f;
			this.randomIntervalOffset = UnityEngine.Random.Range(-global::ConvarTimedPrefabSpawner.prefab_spawn_interval_variance, global::ConvarTimedPrefabSpawner.prefab_spawn_interval_variance);
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.prefabsToSpawn[UnityEngine.Random.Range(0, this.prefabsToSpawn.Count)].resourcePath, base.transform.position + UnityEngine.Random.insideUnitSphere * global::ConvarTimedPrefabSpawner.prefab_spawn_random_position_offset, global::ConvarTimedPrefabSpawner.prefab_spawn_random_rotation ? UnityEngine.Random.rotation : base.transform.rotation, true);
			if (baseEntity != null)
			{
				baseEntity.Spawn();
				if (global::ConvarTimedPrefabSpawner.prefab_despawn_time > 0f)
				{
					global::EntityTimedDestroy entityTimedDestroy = baseEntity.gameObject.AddComponent<global::EntityTimedDestroy>();
					if (entityTimedDestroy != null)
					{
						entityTimedDestroy.SetTime(global::ConvarTimedPrefabSpawner.prefab_despawn_time);
					}
				}
			}
		}
	}

	// Token: 0x04003697 RID: 13975
	[Tooltip("A random prefab from this list will be spawned each interval")]
	public List<global::GameObjectRef> prefabsToSpawn = new List<global::GameObjectRef>();

	// Token: 0x04003698 RID: 13976
	[HideInInspector]
	[ServerVar(Help = "Time in seconds between prefab spawns. Set to 0 to disable spawning.")]
	public static float prefab_spawn_interval = 0f;

	// Token: 0x04003699 RID: 13977
	[HideInInspector]
	[ServerVar(Saved = true, Help = "Variance in seconds to add/subtract from the spawn interval")]
	public static float prefab_spawn_interval_variance = 3f;

	// Token: 0x0400369A RID: 13978
	[HideInInspector]
	[ServerVar(Saved = true, Help = "If true, spawned prefabs will have a random rotation")]
	public static bool prefab_spawn_random_rotation = true;

	// Token: 0x0400369B RID: 13979
	[HideInInspector]
	[ServerVar(Saved = true, Help = "Maximum random offset (sphere radius) from the spawner's position when spawning prefabs")]
	public static float prefab_spawn_random_position_offset = 0f;

	// Token: 0x0400369C RID: 13980
	[HideInInspector]
	[ServerVar(Saved = true, Help = "Time in seconds before spawned prefabs are despawned. Set to 0 to disable despawning.")]
	public static float prefab_despawn_time = 20f;

	// Token: 0x0400369D RID: 13981
	private TimeSince timeSinceLastSpawn;

	// Token: 0x0400369E RID: 13982
	private float randomIntervalOffset;
}
