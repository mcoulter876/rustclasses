using System;
using ProtoBuf;

// Token: 0x0200039E RID: 926
public class ItemModBeehiveNucleus : global::ItemMod
{
	// Token: 0x060035A3 RID: 13731 RVA: 0x00154798 File Offset: 0x00152998
	public override void OnVirginItem(global::Item item, global::BasePlayer creatingPlayer)
	{
		base.OnVirginItem(item, creatingPlayer);
		item.instanceData = new ProtoBuf.Item.InstanceData
		{
			ShouldPool = false,
			dataInt = 0
		};
	}
}
