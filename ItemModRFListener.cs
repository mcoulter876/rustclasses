using System;

// Token: 0x02000475 RID: 1141
public class ItemModRFListener : global::ItemModAssociatedEntity<global::BaseEntity>
{
	// Token: 0x0600393B RID: 14651 RVA: 0x00164CF4 File Offset: 0x00162EF4
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		base.ServerCommand(item, command, player);
	}

	// Token: 0x04002502 RID: 9474
	public static readonly Translate.Phrase SetFreqTitle = new Translate.Phrase("setfreq", "Set Frequency");

	// Token: 0x04002503 RID: 9475
	public static readonly Translate.Phrase SetFreqDesc = new Translate.Phrase("setfreq_desc", "Configure which frequency to listen to");

	// Token: 0x04002504 RID: 9476
	public global::GameObjectRef frequencyPanelPrefab;
}
