using System;
using UnityEngine;

// Token: 0x020003CB RID: 971
public class DiveSite : global::JunkPile
{
	// Token: 0x170003CC RID: 972
	// (get) Token: 0x06003616 RID: 13846 RVA: 0x001566A4 File Offset: 0x001548A4
	public override bool DespawnIfAnyLootTaken
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003617 RID: 13847 RVA: 0x001566A8 File Offset: 0x001548A8
	public override float TimeoutPlayerCheckRadius()
	{
		return 80f;
	}

	// Token: 0x04002198 RID: 8600
	public Transform bobber;
}
