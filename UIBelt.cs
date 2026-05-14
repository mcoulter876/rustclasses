using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200114B RID: 4427
public class UIBelt : SingletonComponent<global::UIBelt>
{
	// Token: 0x06006C21 RID: 27681 RVA: 0x0026E42C File Offset: 0x0026C62C
	protected override void Awake()
	{
		this.ItemIcons = (from s in base.GetComponentsInChildren<global::ItemIcon>()
		orderby s.slot
		select s).ToList<global::ItemIcon>();
	}

	// Token: 0x06006C22 RID: 27682 RVA: 0x0026E464 File Offset: 0x0026C664
	public global::ItemIcon GetItemIconAtSlot(int slot)
	{
		if (slot < 0 || slot >= this.ItemIcons.Count)
		{
			return null;
		}
		return this.ItemIcons[slot];
	}

	// Token: 0x040062E3 RID: 25315
	public List<global::ItemIcon> ItemIcons;
}
