using System;
using UnityEngine;

// Token: 0x02000A37 RID: 2615
public interface IRFObject
{
	// Token: 0x0600530A RID: 21258
	Vector3 GetPosition();

	// Token: 0x0600530B RID: 21259
	float GetMaxRange();

	// Token: 0x0600530C RID: 21260
	void RFSignalUpdate(bool on);

	// Token: 0x0600530D RID: 21261
	int GetFrequency();
}
