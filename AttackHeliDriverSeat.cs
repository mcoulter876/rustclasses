using System;
using UnityEngine;

// Token: 0x02000971 RID: 2417
public class AttackHeliDriverSeat : global::BaseVehicleSeat
{
	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x06004F00 RID: 20224 RVA: 0x001CABD0 File Offset: 0x001C8DD0
	private global::AttackHelicopter Owner
	{
		get
		{
			if (this._owner == null)
			{
				this._owner = base.GetComponentInParent<global::AttackHelicopter>();
			}
			return this._owner;
		}
	}

	// Token: 0x04003CCB RID: 15563
	[SerializeField]
	private Sprite rocketCrosshair;

	// Token: 0x04003CCC RID: 15564
	[SerializeField]
	private Sprite incendRocketCrosshair;

	// Token: 0x04003CCD RID: 15565
	[SerializeField]
	private Sprite hvRocketCrosshair;

	// Token: 0x04003CCE RID: 15566
	[SerializeField]
	private Sprite reloadingCrosshair;

	// Token: 0x04003CCF RID: 15567
	[SerializeField]
	private global::GameObjectRef rocketHVItem;

	// Token: 0x04003CD0 RID: 15568
	[SerializeField]
	private global::GameObjectRef rocketIncenItem;

	// Token: 0x04003CD1 RID: 15569
	private global::AttackHelicopter _owner;
}
