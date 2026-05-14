using System;
using UnityEngine;

// Token: 0x02000792 RID: 1938
public interface IPet
{
	// Token: 0x0600454E RID: 17742
	bool IsPet();

	// Token: 0x0600454F RID: 17743
	void SetPetOwner(global::BasePlayer player);

	// Token: 0x06004550 RID: 17744
	bool IsOwnedBy(global::BasePlayer player);

	// Token: 0x06004551 RID: 17745
	bool IssuePetCommand(global::PetCommandType cmd, int param, Ray? ray);
}
