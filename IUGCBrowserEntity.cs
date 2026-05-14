using System;
using System.Collections.Generic;

// Token: 0x0200081A RID: 2074
public interface IUGCBrowserEntity
{
	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x06004870 RID: 18544
	uint[] GetContentCRCs { get; }

	// Token: 0x06004871 RID: 18545
	void ClearContent();

	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x06004872 RID: 18546
	global::UGCType ContentType { get; }

	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x06004873 RID: 18547
	List<ulong> EditingHistory { get; }

	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x06004874 RID: 18548
	global::BaseNetworkable UgcEntity { get; }

	// Token: 0x1700056C RID: 1388
	// (get) Token: 0x06004875 RID: 18549
	string ContentString { get; }
}
