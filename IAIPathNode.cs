using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000451 RID: 1105
public interface IAIPathNode
{
	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06003882 RID: 14466
	Vector3 Position { get; }

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06003883 RID: 14467
	bool Straightaway { get; }

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06003884 RID: 14468
	IEnumerable<global::IAIPathNode> Linked { get; }

	// Token: 0x06003885 RID: 14469
	bool IsValid();

	// Token: 0x06003886 RID: 14470
	void AddLink(global::IAIPathNode link);
}
