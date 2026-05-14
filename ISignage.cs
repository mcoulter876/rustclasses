using System;
using UnityEngine;

// Token: 0x02000819 RID: 2073
public interface ISignage
{
	// Token: 0x06004868 RID: 18536
	bool CanUpdateSign(global::BasePlayer player);

	// Token: 0x06004869 RID: 18537
	float Distance(Vector3 position);

	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x0600486A RID: 18538
	Vector2i TextureSize { get; }

	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x0600486B RID: 18539
	int TextureCount { get; }

	// Token: 0x0600486C RID: 18540
	uint[] GetTextureCRCs();

	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x0600486D RID: 18541
	NetworkableId NetworkID { get; }

	// Token: 0x17000567 RID: 1383
	// (get) Token: 0x0600486E RID: 18542
	global::FileStorage.Type FileType { get; }

	// Token: 0x0600486F RID: 18543
	void SetTextureCRCs(uint[] crcs);
}
