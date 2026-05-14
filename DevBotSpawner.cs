using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006DC RID: 1756
public class DevBotSpawner : FacepunchBehaviour
{
	// Token: 0x06004307 RID: 17159 RVA: 0x00193474 File Offset: 0x00191674
	public bool HasFreePopulation()
	{
		for (int i = this._spawned.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this._spawned[i];
			if (baseEntity == null || baseEntity.Health() <= 0f)
			{
				this._spawned.Remove(baseEntity);
			}
		}
		return this._spawned.Count < this.maxPopulation;
	}

	// Token: 0x06004308 RID: 17160 RVA: 0x001934E0 File Offset: 0x001916E0
	public void SpawnBot()
	{
		while (this.HasFreePopulation())
		{
			Vector3 position = this.waypoints[0].position;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.bot.resourcePath, position, default(Quaternion), true);
			if (baseEntity == null)
			{
				return;
			}
			this._spawned.Add(baseEntity);
			baseEntity.SendMessage("SetWaypoints", this.waypoints, SendMessageOptions.DontRequireReceiver);
			baseEntity.Spawn();
		}
	}

	// Token: 0x06004309 RID: 17161 RVA: 0x00193554 File Offset: 0x00191754
	public void Start()
	{
		this.waypoints = this.waypointParent.GetComponentsInChildren<Transform>();
		base.InvokeRepeating(new Action(this.SpawnBot), 5f, this.spawnRate);
	}

	// Token: 0x04003002 RID: 12290
	public global::GameObjectRef bot;

	// Token: 0x04003003 RID: 12291
	public Transform waypointParent;

	// Token: 0x04003004 RID: 12292
	public bool autoSelectLatestSpawnedGameObject = true;

	// Token: 0x04003005 RID: 12293
	public float spawnRate = 1f;

	// Token: 0x04003006 RID: 12294
	public int maxPopulation = 1;

	// Token: 0x04003007 RID: 12295
	private Transform[] waypoints;

	// Token: 0x04003008 RID: 12296
	private List<global::BaseEntity> _spawned = new List<global::BaseEntity>();
}
