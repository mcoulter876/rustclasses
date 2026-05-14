using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000450 RID: 1104
public interface IAIPath
{
	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x0600387B RID: 14459
	ReadOnlySpan<global::IAIPathSpeedZone> SpeedZones { get; }

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x0600387C RID: 14460
	ReadOnlySpan<global::IAIPathInterestNode> InterestNodes { get; }

	// Token: 0x0600387D RID: 14461
	void GetNodesNear(Vector3 point, ref List<global::IAIPathNode> nearNodes, float dist = 10f);

	// Token: 0x0600387E RID: 14462
	global::IAIPathInterestNode GetRandomInterestNodeAwayFrom(Vector3 from, float dist = 10f);

	// Token: 0x0600387F RID: 14463
	global::IAIPathNode GetClosestToPoint(Vector3 point);

	// Token: 0x06003880 RID: 14464
	void AddInterestNode(global::IAIPathInterestNode interestNode);

	// Token: 0x06003881 RID: 14465
	void AddSpeedZone(global::IAIPathSpeedZone speedZone);
}
