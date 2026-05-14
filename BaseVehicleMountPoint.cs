using System;
using UnityEngine;

// Token: 0x02000943 RID: 2371
public class BaseVehicleMountPoint : global::BaseMountable
{
	// Token: 0x06004E1C RID: 19996 RVA: 0x001C4CBC File Offset: 0x001C2EBC
	public override bool DirectlyMountable()
	{
		return false;
	}

	// Token: 0x06004E1D RID: 19997 RVA: 0x001C4CC0 File Offset: 0x001C2EC0
	public override global::BaseVehicle VehicleParent()
	{
		if (this.ignoreVehicleParent)
		{
			return null;
		}
		global::BaseVehicle baseVehicle = base.GetParentEntity() as global::BaseVehicle;
		while (baseVehicle != null && !baseVehicle.IsVehicleRoot())
		{
			global::BaseVehicle baseVehicle2 = baseVehicle.GetParentEntity() as global::BaseVehicle;
			if (baseVehicle2 == null)
			{
				return baseVehicle;
			}
			baseVehicle = baseVehicle2;
		}
		return baseVehicle;
	}

	// Token: 0x06004E1E RID: 19998 RVA: 0x001C4D10 File Offset: 0x001C2F10
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle == null)
		{
			info = default(global::WaterLevel.WaterInfo);
			return 0f;
		}
		return baseVehicle.WaterFactorForPlayer(player, out info);
	}

	// Token: 0x06004E1F RID: 19999 RVA: 0x001C4D44 File Offset: 0x001C2F44
	public override float AirFactor()
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle == null)
		{
			return 0f;
		}
		return baseVehicle.AirFactor();
	}

	// Token: 0x04003B41 RID: 15169
	[Tooltip("Only Set this if you definitely need a VehicleFixedUpdate tick on the seat for some reason")]
	[Header("BaseVehicleMountPoint")]
	public bool RequiresVehicleFixedUpdateOnSeat;
}
