using System;

// Token: 0x0200105E RID: 4190
public class ContainerSourceLocalPlayer : global::ItemContainerSource
{
	// Token: 0x06006AB7 RID: 27319 RVA: 0x0026AAEC File Offset: 0x00268CEC
	public override global::ItemContainer GetItemContainer()
	{
		return null;
	}

	// Token: 0x04005C8C RID: 23692
	public global::PlayerInventory.Type type;

	// Token: 0x04005C8D RID: 23693
	public bool hideInvalidIcons;

	// Token: 0x04005C8E RID: 23694
	private global::ItemIcon[] allIcons;
}
