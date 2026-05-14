using System;
using UnityEngine;

// Token: 0x0200043B RID: 1083
public class HorseSpawner : global::VehicleSpawner
{
	// Token: 0x060037DF RID: 14303 RVA: 0x0015F444 File Offset: 0x0015D644
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.RespawnHorse), UnityEngine.Random.Range(0f, 4f), this.respawnDelay, this.respawnDelayVariance);
	}

	// Token: 0x060037E0 RID: 14304 RVA: 0x0015F47C File Offset: 0x0015D67C
	public override int GetOccupyLayer()
	{
		return 2048;
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x0015F484 File Offset: 0x0015D684
	public void RespawnHorse()
	{
		if (base.GetVehicleOccupying() != null)
		{
			return;
		}
		global::VehicleSpawner.IVehicleSpawnUser vehicleSpawnUser = base.SpawnVehicle(this.objectsToSpawn[0].prefabToSpawn.resourcePath, null);
		if (this.spawnForSale)
		{
			global::RidableHorse ridableHorse = vehicleSpawnUser as global::RidableHorse;
			if (ridableHorse != null)
			{
				ridableHorse.SetForSale();
			}
		}
	}

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x060037E2 RID: 14306 RVA: 0x0015F4D4 File Offset: 0x0015D6D4
	protected override bool LogAnalytics
	{
		get
		{
			return false;
		}
	}

	// Token: 0x040023DF RID: 9183
	public float respawnDelay = 10f;

	// Token: 0x040023E0 RID: 9184
	public float respawnDelayVariance = 5f;

	// Token: 0x040023E1 RID: 9185
	public bool spawnForSale = true;
}
