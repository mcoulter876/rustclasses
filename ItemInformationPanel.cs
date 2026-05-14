using System;
using UnityEngine;

// Token: 0x02001113 RID: 4371
public class ItemInformationPanel : MonoBehaviour
{
	// Token: 0x06006BD7 RID: 27607 RVA: 0x0026D6AC File Offset: 0x0026B8AC
	public bool ForceHidden(global::ItemDefinition info)
	{
		return !(info == null) && info.GetComponent<global::ItemModHideInfoPanel>() != null;
	}

	// Token: 0x06006BD8 RID: 27608 RVA: 0x0026D6C8 File Offset: 0x0026B8C8
	public virtual bool EligableForDisplay(global::ItemDefinition info)
	{
		return false;
	}

	// Token: 0x06006BD9 RID: 27609 RVA: 0x0026D6CC File Offset: 0x0026B8CC
	public virtual void SetupForItem(global::ItemDefinition info, global::Item item = null)
	{
	}
}
