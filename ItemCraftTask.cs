using System;
using System.Collections.Generic;
using ProtoBuf;

// Token: 0x02000BF2 RID: 3058
public class ItemCraftTask
{
	// Token: 0x0400482B RID: 18475
	public global::ItemBlueprint blueprint;

	// Token: 0x0400482C RID: 18476
	public float endTime;

	// Token: 0x0400482D RID: 18477
	public int taskUID;

	// Token: 0x0400482E RID: 18478
	public bool cancelled;

	// Token: 0x0400482F RID: 18479
	public ProtoBuf.Item.InstanceData instanceData;

	// Token: 0x04004830 RID: 18480
	public int amount = 1;

	// Token: 0x04004831 RID: 18481
	public int skinID;

	// Token: 0x04004832 RID: 18482
	public List<global::Item> takenItems;

	// Token: 0x04004833 RID: 18483
	public int numCrafted;

	// Token: 0x04004834 RID: 18484
	public float conditionScale = 1f;

	// Token: 0x04004835 RID: 18485
	public global::BaseEntity workbenchEntity;
}
