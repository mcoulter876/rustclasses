using System;
using UnityEngine;

// Token: 0x02000331 RID: 817
public class PartyHatMaterialRandomiser : MonoBehaviour, global::IItemSetup
{
	// Token: 0x06003395 RID: 13205 RVA: 0x0014C868 File Offset: 0x0014AA68
	public void OnItemSetup(global::Item item)
	{
	}

	// Token: 0x06003396 RID: 13206 RVA: 0x0014C86C File Offset: 0x0014AA6C
	public void OnSetupSkin(ulong skin, global::ItemDefinition definition)
	{
	}

	// Token: 0x04001E8E RID: 7822
	public Material[] MaterialOptions;

	// Token: 0x04001E8F RID: 7823
	public Renderer[] TargetRenderers;
}
