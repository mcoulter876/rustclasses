using System;
using UnityEngine;

// Token: 0x0200054F RID: 1359
public interface IAITarget
{
	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06003E19 RID: 15897
	Vector3? Position { get; }

	// Token: 0x06003E1A RID: 15898
	bool IsValid(global::BoatAI self);

	// Token: 0x06003E1B RID: 15899
	bool IsReached(global::BoatAI self);
}
