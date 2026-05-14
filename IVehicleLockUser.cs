using System;

// Token: 0x020009B5 RID: 2485
public interface IVehicleLockUser
{
	// Token: 0x06005073 RID: 20595
	bool PlayerCanDestroyLock(global::BasePlayer player, global::BaseVehicleModule viaModule);

	// Token: 0x06005074 RID: 20596
	bool PlayerHasUnlockPermission(global::BasePlayer player);

	// Token: 0x06005075 RID: 20597
	bool PlayerCanUseThis(global::BasePlayer player, global::ModularCarCodeLock.LockType lockType);

	// Token: 0x06005076 RID: 20598
	void RemoveLock();
}
