using System;
using UnityEngine;

// Token: 0x020008BE RID: 2238
public class TravellingVendorVisuals : global::VehicleChassisVisuals<global::TravellingVendor>, IClientComponent
{
	// Token: 0x04003845 RID: 14405
	[Header("References")]
	public Transform frontAxle;

	// Token: 0x04003846 RID: 14406
	public global::ModularCarChassisVisuals.Steering steering;

	// Token: 0x04003847 RID: 14407
	public global::ModularCarChassisVisuals.LookAtTarget transmission;

	// Token: 0x04003848 RID: 14408
	[Header("Settings")]
	public float wheelTurnLerpSpeed = 5f;
}
