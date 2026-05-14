using System;

// Token: 0x02000A29 RID: 2601
public interface IIndustrialStorage
{
	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x060052C2 RID: 21186
	global::ItemContainer Container { get; }

	// Token: 0x060052C3 RID: 21187
	Vector2i InputSlotRange(int slotIndex);

	// Token: 0x060052C4 RID: 21188
	Vector2i OutputSlotRange(int slotIndex);

	// Token: 0x060052C5 RID: 21189
	void OnStorageItemTransferBegin();

	// Token: 0x060052C6 RID: 21190
	void OnStorageItemTransferEnd();

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x060052C7 RID: 21191
	global::BaseEntity IndustrialEntity { get; }
}
