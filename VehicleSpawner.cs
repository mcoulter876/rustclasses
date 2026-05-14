using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Rust;
using UnityEngine;

// Token: 0x02000443 RID: 1091
public class VehicleSpawner : global::BaseEntity
{
	// Token: 0x06003815 RID: 14357 RVA: 0x0015FEDC File Offset: 0x0015E0DC
	public virtual int GetOccupyLayer()
	{
		return 32768;
	}

	// Token: 0x06003816 RID: 14358 RVA: 0x0015FEE4 File Offset: 0x0015E0E4
	public global::VehicleSpawner.IVehicleSpawnUser GetVehicleOccupying()
	{
		global::VehicleSpawner.IVehicleSpawnUser result = null;
		List<global::VehicleSpawner.IVehicleSpawnUser> list = Pool.Get<List<global::VehicleSpawner.IVehicleSpawnUser>>();
		global::Vis.Entities<global::VehicleSpawner.IVehicleSpawnUser>(this.spawnOffset.transform.position, this.occupyRadius, list, this.GetOccupyLayer(), QueryTriggerInteraction.Ignore);
		if (list.Count > 0)
		{
			result = list[0];
		}
		Pool.FreeUnmanaged<global::VehicleSpawner.IVehicleSpawnUser>(ref list);
		return result;
	}

	// Token: 0x06003817 RID: 14359 RVA: 0x0015FF38 File Offset: 0x0015E138
	public bool IsPadOccupied()
	{
		global::VehicleSpawner.IVehicleSpawnUser vehicleOccupying = this.GetVehicleOccupying();
		return vehicleOccupying != null && !vehicleOccupying.IsDespawnEligable();
	}

	// Token: 0x06003818 RID: 14360 RVA: 0x0015FF5C File Offset: 0x0015E15C
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		global::BasePlayer newOwner = null;
		global::NPCTalking component = from.GetComponent<global::NPCTalking>();
		if (component)
		{
			newOwner = component.GetActionPlayer();
		}
		foreach (global::VehicleSpawner.SpawnPair spawnPair in this.objectsToSpawn)
		{
			if (msg == spawnPair.message)
			{
				this.SpawnVehicle(spawnPair.prefabToSpawn.resourcePath, newOwner);
				return;
			}
		}
	}

	// Token: 0x06003819 RID: 14361 RVA: 0x0015FFC0 File Offset: 0x0015E1C0
	public global::VehicleSpawner.IVehicleSpawnUser SpawnVehicle(string prefabToSpawn, global::BasePlayer newOwner)
	{
		this.CleanupArea(this.cleanupRadius);
		this.NudgePlayersInRadius(this.spawnNudgeRadius);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefabToSpawn, this.spawnOffset.transform.position, this.spawnOffset.transform.rotation, true);
		baseEntity.Spawn();
		global::VehicleSpawner.IVehicleSpawnUser component = baseEntity.GetComponent<global::VehicleSpawner.IVehicleSpawnUser>();
		if (newOwner != null)
		{
			component.SetupOwner(newOwner, this.spawnOffset.transform.position, this.safeRadius);
		}
		global::VehicleSpawnPoint.AddStartingFuel(component);
		global::VehicleSpawnPoint.AddStartingFlares(baseEntity.GetComponent<global::ICanFireHelicopterFlares>());
		if (newOwner != null)
		{
			Facepunch.Rust.Analytics.Azure.OnVehiclePurchased(newOwner, baseEntity);
		}
		return component;
	}

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x0600381A RID: 14362 RVA: 0x00160068 File Offset: 0x0015E268
	protected virtual bool LogAnalytics
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600381B RID: 14363 RVA: 0x0016006C File Offset: 0x0015E26C
	public void CleanupArea(float radius)
	{
		List<global::VehicleSpawner.IVehicleSpawnUser> list = Pool.Get<List<global::VehicleSpawner.IVehicleSpawnUser>>();
		global::Vis.Entities<global::VehicleSpawner.IVehicleSpawnUser>(this.spawnOffset.transform.position, radius, list, 32768, QueryTriggerInteraction.Collide);
		foreach (global::VehicleSpawner.IVehicleSpawnUser vehicleSpawnUser in list)
		{
			if (!vehicleSpawnUser.IsClient && !vehicleSpawnUser.IsDestroyed)
			{
				vehicleSpawnUser.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		List<global::ServerGib> list2 = Pool.Get<List<global::ServerGib>>();
		global::Vis.Entities<global::ServerGib>(this.spawnOffset.transform.position, radius, list2, -2147483647, QueryTriggerInteraction.Collide);
		foreach (global::ServerGib serverGib in list2)
		{
			if (!serverGib.isClient)
			{
				serverGib.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Pool.FreeUnmanaged<global::VehicleSpawner.IVehicleSpawnUser>(ref list);
		Pool.FreeUnmanaged<global::ServerGib>(ref list2);
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x00160168 File Offset: 0x0015E368
	public void NudgePlayersInRadius(float radius)
	{
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(this.spawnOffset.transform.position, radius, list, 131072, QueryTriggerInteraction.Collide);
		foreach (global::BasePlayer basePlayer in list)
		{
			if ((!this.additionalNudgeTrigger || (this.additionalNudgeTrigger.HasAnyEntityContents && this.additionalNudgeTrigger.entityContents.Contains(basePlayer))) && !basePlayer.IsNpc && !basePlayer.isMounted && basePlayer.IsConnected)
			{
				Vector3 vector = this.spawnOffset.transform.position;
				vector += Vector3Ex.Direction2D(basePlayer.transform.position, this.spawnOffset.transform.position) * radius;
				vector += Vector3.up * 0.1f;
				basePlayer.MovePosition(vector, true);
				basePlayer.ClientRPC(global::RpcTarget.Player("ForcePositionTo", basePlayer), vector);
			}
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x040023F3 RID: 9203
	public float spawnNudgeRadius = 6f;

	// Token: 0x040023F4 RID: 9204
	public float cleanupRadius = 10f;

	// Token: 0x040023F5 RID: 9205
	public float occupyRadius = 5f;

	// Token: 0x040023F6 RID: 9206
	public global::TriggerBase additionalNudgeTrigger;

	// Token: 0x040023F7 RID: 9207
	public global::VehicleSpawner.SpawnPair[] objectsToSpawn;

	// Token: 0x040023F8 RID: 9208
	public Transform spawnOffset;

	// Token: 0x040023F9 RID: 9209
	public float safeRadius = 10f;

	// Token: 0x02000444 RID: 1092
	public interface IVehicleSpawnUser
	{
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600381E RID: 14366
		string ShortPrefabName { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600381F RID: 14367
		bool IsClient { get; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06003820 RID: 14368
		bool IsDestroyed { get; }

		// Token: 0x06003821 RID: 14369
		void SetupOwner(global::BasePlayer owner, Vector3 newSafeAreaOrigin, float newSafeAreaRadius);

		// Token: 0x06003822 RID: 14370
		bool IsDespawnEligable();

		// Token: 0x06003823 RID: 14371
		global::IFuelSystem GetFuelSystem();

		// Token: 0x06003824 RID: 14372
		int StartingFuelUnits();

		// Token: 0x06003825 RID: 14373
		void Kill(global::BaseNetworkable.DestroyMode mode);
	}

	// Token: 0x02000445 RID: 1093
	[Serializable]
	public class SpawnPair
	{
		// Token: 0x040023FA RID: 9210
		public string message;

		// Token: 0x040023FB RID: 9211
		public global::GameObjectRef prefabToSpawn;
	}
}
