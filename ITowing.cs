using System;
using UnityEngine;

// Token: 0x020009D5 RID: 2517
public interface ITowing
{
	// Token: 0x1700062C RID: 1580
	// (get) Token: 0x06005103 RID: 20739
	bool IsTowing { get; }

	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06005104 RID: 20740
	bool IsTowingAllowed { get; }

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06005105 RID: 20741
	global::BaseEntity TowEntity { get; }

	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06005106 RID: 20742
	Transform TowAnchor { get; }

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06005107 RID: 20743
	Rigidbody TowBody { get; }

	// Token: 0x06005108 RID: 20744
	void OnTowAttach();

	// Token: 0x06005109 RID: 20745
	void OnTowDetach();
}
