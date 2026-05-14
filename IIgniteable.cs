using System;
using UnityEngine;

// Token: 0x0200088F RID: 2191
public interface IIgniteable
{
	// Token: 0x06004A48 RID: 19016
	void Ignite(Vector3 fromPos);

	// Token: 0x06004A49 RID: 19017
	bool CanIgnite();
}
