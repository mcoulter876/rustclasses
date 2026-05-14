using System;

// Token: 0x02000BFD RID: 3069
public interface IItemSetup
{
	// Token: 0x06005A8E RID: 23182
	void OnItemSetup(global::Item item);

	// Token: 0x06005A8F RID: 23183
	void OnSetupSkin(ulong skin, global::ItemDefinition definition);
}
