using System;

// Token: 0x0200099C RID: 2460
public interface IFuelSystem
{
	// Token: 0x06004FF4 RID: 20468
	bool HasValidInstance(bool isServer);

	// Token: 0x06004FF5 RID: 20469
	NetworkableId GetInstanceID();

	// Token: 0x06004FF6 RID: 20470
	void SetInstanceID(NetworkableId uid);

	// Token: 0x06004FF7 RID: 20471
	bool CheckNewChild(global::BaseEntity child);

	// Token: 0x06004FF8 RID: 20472
	int GetFuelAmount();

	// Token: 0x06004FF9 RID: 20473
	float GetFuelFraction();

	// Token: 0x06004FFA RID: 20474
	bool HasFuel(bool forceCheck = false);

	// Token: 0x06004FFB RID: 20475
	int TryUseFuel(float seconds, float fuelUsedPerSecond);

	// Token: 0x06004FFC RID: 20476
	int GetFuelCapacity();

	// Token: 0x06004FFD RID: 20477
	void LootFuel(global::BasePlayer player);

	// Token: 0x06004FFE RID: 20478
	void AddFuel(int amount);

	// Token: 0x06004FFF RID: 20479
	void RemoveFuel(int amount);

	// Token: 0x06005000 RID: 20480
	void FillFuel();
}
