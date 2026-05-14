using System;
using UnityEngine;

// Token: 0x02000453 RID: 1107
public interface IAIPathInterestNode
{
	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x06003889 RID: 14473
	Vector3 Position { get; }

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x0600388A RID: 14474
	// (set) Token: 0x0600388B RID: 14475
	float NextVisitTime { get; set; }
}
