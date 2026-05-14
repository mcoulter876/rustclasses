using System;
using UnityEngine;

// Token: 0x020009BE RID: 2494
public abstract class VehicleModuleButtonComponent : MonoBehaviour
{
	// Token: 0x060050A0 RID: 20640
	public abstract void ServerUse(global::BasePlayer player, global::BaseVehicleModule parentModule);

	// Token: 0x04003E8D RID: 16013
	public string interactionColliderName = "MyCollider";

	// Token: 0x04003E8E RID: 16014
	public global::SoundDefinition pressSoundDef;
}
