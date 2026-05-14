using System;
using UnityEngine;

// Token: 0x02000350 RID: 848
public interface IEaselPaintable
{
	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06003424 RID: 13348
	GameObject GameObject { get; }

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06003425 RID: 13349
	// (set) Token: 0x06003426 RID: 13350
	NetworkableId EaselId { get; set; }

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06003427 RID: 13351
	global::EaselDeployable parentEasel { get; }

	// Token: 0x06003428 RID: 13352
	void AddToEasel(global::BaseEntity parent);

	// Token: 0x06003429 RID: 13353
	void RemoveFromEasel();

	// Token: 0x0600342A RID: 13354
	void SaveSignageToItem(global::Item createdItem);
}
