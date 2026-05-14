using System;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x0200044F RID: 1103
public class BradleySpawner : MonoBehaviour, IServerComponent
{
	// Token: 0x06003874 RID: 14452 RVA: 0x00162214 File Offset: 0x00160414
	public void Start()
	{
		global::BradleySpawner.singleton = this;
		base.Invoke("DelayedStart", 3f);
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x0016222C File Offset: 0x0016042C
	public void DelayedStart()
	{
		if (this.initialSpawn)
		{
			this.DoRespawn();
		}
		base.InvokeRepeating("CheckIfRespawnNeeded", 0f, 5f);
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x00162254 File Offset: 0x00160454
	public void CheckIfRespawnNeeded()
	{
		if (!this.pendingRespawn && (this.spawned == null || !this.spawned.IsAlive()))
		{
			this.ScheduleRespawn();
		}
	}

	// Token: 0x06003877 RID: 14455 RVA: 0x00162280 File Offset: 0x00160480
	public void ScheduleRespawn()
	{
		base.CancelInvoke("DoRespawn");
		base.Invoke("DoRespawn", UnityEngine.Random.Range(ConVar.Bradley.respawnDelayMinutes - ConVar.Bradley.respawnDelayVariance, ConVar.Bradley.respawnDelayMinutes + ConVar.Bradley.respawnDelayVariance) * 60f);
		this.pendingRespawn = true;
	}

	// Token: 0x06003878 RID: 14456 RVA: 0x001622C0 File Offset: 0x001604C0
	public void DoRespawn()
	{
		if (!Rust.Application.isLoading && !Rust.Application.isLoadingSave)
		{
			this.SpawnBradley();
		}
		this.pendingRespawn = false;
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x001622E0 File Offset: 0x001604E0
	public void SpawnBradley()
	{
		if (this.spawned != null)
		{
			Debug.LogWarning("Bradley attempting to spawn but one already exists!");
			return;
		}
		if (!ConVar.Bradley.enabled)
		{
			return;
		}
		Vector3 position = this.path.interestZones[UnityEngine.Random.Range(0, this.path.interestZones.Count)].Position;
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.bradleyPrefab.resourcePath, position, default(Quaternion), true);
		global::BradleyAPC component = baseEntity.GetComponent<global::BradleyAPC>();
		component.RoadSpawned = false;
		if (component)
		{
			baseEntity.Spawn();
			component.InstallPatrolPath(this.path);
		}
		else
		{
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		string str = "BradleyAPC Spawned at :";
		Vector3 vector = position;
		Debug.Log(str + vector.ToString());
		this.spawned = component;
	}

	// Token: 0x04002450 RID: 9296
	public global::BasePath path;

	// Token: 0x04002451 RID: 9297
	public global::GameObjectRef bradleyPrefab;

	// Token: 0x04002452 RID: 9298
	[NonSerialized]
	public global::BradleyAPC spawned;

	// Token: 0x04002453 RID: 9299
	public bool initialSpawn;

	// Token: 0x04002454 RID: 9300
	public float minRespawnTimeMinutes = 5f;

	// Token: 0x04002455 RID: 9301
	public float maxRespawnTimeMinutes = 5f;

	// Token: 0x04002456 RID: 9302
	public static global::BradleySpawner singleton;

	// Token: 0x04002457 RID: 9303
	private bool pendingRespawn;
}
