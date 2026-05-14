using System;
using UnityEngine;

// Token: 0x02000993 RID: 2451
public class HorseSaddle : global::BaseVehicleSeat
{
	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x06004FD0 RID: 20432 RVA: 0x001CE75C File Offset: 0x001CC95C
	protected global::RidableHorse Owner
	{
		get
		{
			if (this._owner == null)
			{
				this._owner = base.GetComponentInParent<global::RidableHorse>();
			}
			return this._owner;
		}
	}

	// Token: 0x06004FD1 RID: 20433 RVA: 0x001CE780 File Offset: 0x001CC980
	public override void VehicleFixedUpdate()
	{
	}

	// Token: 0x06004FD2 RID: 20434 RVA: 0x001CE784 File Offset: 0x001CC984
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null)
		{
			global::BaseVehicle baseVehicle = this.VehicleParent();
			if (baseVehicle != null)
			{
				baseVehicle.PlayerMounted(mounted, this);
			}
		}
	}

	// Token: 0x04003DA4 RID: 15780
	[SerializeField]
	private bool isDriver;

	// Token: 0x04003DA5 RID: 15781
	[SerializeField]
	private Transform eyePosRef;

	// Token: 0x04003DA6 RID: 15782
	private global::RidableHorse _owner;
}
