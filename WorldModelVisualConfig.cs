using System;
using UnityEngine;

// Token: 0x02000BE0 RID: 3040
public class WorldModelVisualConfig : MonoBehaviour, IClientComponent
{
	// Token: 0x060059CC RID: 22988 RVA: 0x001FDA98 File Offset: 0x001FBC98
	public void Init(global::ItemDefinition itemDef)
	{
		if (this.VisualConfig == null)
		{
			return;
		}
		if (itemDef == null)
		{
			return;
		}
		this.VisualConfig.InitForItemDef(itemDef);
	}

	// Token: 0x040047BB RID: 18363
	public global::FoodViewModel.FoodVisualConfig VisualConfig;
}
