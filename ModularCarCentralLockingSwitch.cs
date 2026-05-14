using System;
using UnityEngine;

// Token: 0x020009B1 RID: 2481
[Serializable]
public class ModularCarCentralLockingSwitch : global::VehicleModuleButtonComponent
{
	// Token: 0x0600506E RID: 20590 RVA: 0x001D0444 File Offset: 0x001CE644
	public override void ServerUse(global::BasePlayer player, global::BaseVehicleModule parentModule)
	{
		global::ModularCar modularCar = parentModule.Vehicle as global::ModularCar;
		if (modularCar != null)
		{
			modularCar.CarLock.ToggleCentralLocking();
		}
	}

	// Token: 0x04003E5F RID: 15967
	public Transform centralLockingSwitch;

	// Token: 0x04003E60 RID: 15968
	public Vector3 switchOffPos;

	// Token: 0x04003E61 RID: 15969
	public Vector3 switchOnPos;
}
