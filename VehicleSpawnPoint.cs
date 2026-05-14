using System;
using UnityEngine;

// Token: 0x02000B5D RID: 2909
public class VehicleSpawnPoint : global::SpaceCheckingSpawnPoint
{
	// Token: 0x06005788 RID: 22408 RVA: 0x001F0258 File Offset: 0x001EE458
	public override void ObjectSpawned(global::SpawnPointInstance instance)
	{
		base.ObjectSpawned(instance);
		global::VehicleSpawnPoint.AddStartingFuel(instance.gameObject.ToBaseEntity(false) as global::VehicleSpawner.IVehicleSpawnUser);
	}

	// Token: 0x06005789 RID: 22409 RVA: 0x001F0278 File Offset: 0x001EE478
	public static void AddStartingFuel(global::VehicleSpawner.IVehicleSpawnUser vehicle)
	{
		if (vehicle == null)
		{
			return;
		}
		global::IFuelSystem fuelSystem = vehicle.GetFuelSystem();
		if (fuelSystem != null)
		{
			fuelSystem.AddFuel(vehicle.StartingFuelUnits());
		}
	}

	// Token: 0x0600578A RID: 22410 RVA: 0x001F02A0 File Offset: 0x001EE4A0
	public static void AddStartingFlares(global::ICanFireHelicopterFlares vehicleWithFlares)
	{
		if (vehicleWithFlares == null)
		{
			return;
		}
		global::HelicopterFlares flaresInstance = vehicleWithFlares.FlaresInstance;
		if (flaresInstance != null)
		{
			flaresInstance.RefillFlares();
		}
	}
}
