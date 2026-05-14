using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000C29 RID: 3113
public class ItemModConditionHasContents : global::ItemMod
{
	// Token: 0x06005B5C RID: 23388 RVA: 0x00205DEC File Offset: 0x00203FEC
	public override bool Passes(global::Item item)
	{
		if (item.contents == null)
		{
			return !this.requiredState;
		}
		if (item.contents.itemList.Count == 0)
		{
			return !this.requiredState;
		}
		if (this.itemDef && !item.contents.itemList.Any((global::Item x) => x.info == this.itemDef))
		{
			return !this.requiredState;
		}
		return this.requiredState;
	}

	// Token: 0x0400497C RID: 18812
	[Tooltip("Can be null to mean any item")]
	public global::ItemDefinition itemDef;

	// Token: 0x0400497D RID: 18813
	public bool requiredState;
}
