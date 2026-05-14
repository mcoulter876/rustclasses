using System;
using UnityEngine;

// Token: 0x0200006E RID: 110
public class RHIBVisuals : FacepunchBehaviour, global::INotifyLOD, IClientComponent
{
	// Token: 0x04000264 RID: 612
	[SerializeField]
	[Header("RHIB")]
	private global::RHIB _owner;

	// Token: 0x04000265 RID: 613
	[SerializeField]
	[Header("References")]
	private Transform _compass;

	// Token: 0x04000266 RID: 614
	[SerializeField]
	[Header("References - Screens")]
	private global::RHIBScreen[] _mapScreens;
}
