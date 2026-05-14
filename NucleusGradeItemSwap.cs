using System;
using ProtoBuf;

// Token: 0x0200039F RID: 927
public class NucleusGradeItemSwap : global::ItemModSwap
{
	// Token: 0x060035A5 RID: 13733 RVA: 0x001547C4 File Offset: 0x001529C4
	protected override void AugmentItem(global::Item item)
	{
		if (item.info == this.NucleusItem)
		{
			item.instanceData = new ProtoBuf.Item.InstanceData
			{
				ShouldPool = false,
				dataInt = 0
			};
		}
	}

	// Token: 0x0400208F RID: 8335
	public global::ItemDefinition NucleusItem;
}
