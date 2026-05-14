using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x020009BB RID: 2491
public class ModularCarSeat : global::MouseSteerableSeat
{
	// Token: 0x06005099 RID: 20633 RVA: 0x001D0B68 File Offset: 0x001CED68
	public override bool CanSwapToThis(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanSwapToSeat", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (this.associatedSeatingModule.DoorsAreLockable)
		{
			global::ModularCar modularCar = this.associatedSeatingModule.Vehicle as global::ModularCar;
			if (modularCar != null)
			{
				return modularCar.PlayerCanUseThis(player, global::ModularCarCodeLock.LockType.Door);
			}
		}
		return true;
	}

	// Token: 0x0600509A RID: 20634 RVA: 0x001D0BC4 File Offset: 0x001CEDC4
	public override float GetComfort()
	{
		return this.providesComfort;
	}

	// Token: 0x04003E83 RID: 16003
	[SerializeField]
	public Vector3 leftFootIKPos;

	// Token: 0x04003E84 RID: 16004
	[SerializeField]
	public Vector3 rightFootIKPos;

	// Token: 0x04003E85 RID: 16005
	[SerializeField]
	private Vector3 leftHandIKPos;

	// Token: 0x04003E86 RID: 16006
	[SerializeField]
	private Vector3 rightHandIKPos;

	// Token: 0x04003E87 RID: 16007
	public float providesComfort;

	// Token: 0x04003E88 RID: 16008
	[NonSerialized]
	public global::VehicleModuleSeating associatedSeatingModule;
}
