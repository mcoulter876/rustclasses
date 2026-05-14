using System;

// Token: 0x02000474 RID: 1140
public class ItemModPager : global::ItemModRFListener
{
	// Token: 0x06003938 RID: 14648 RVA: 0x00164BFC File Offset: 0x00162DFC
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		base.ServerCommand(item, command, player);
		global::PagerEntity component = global::ItemModAssociatedEntity<global::BaseEntity>.GetAssociatedEntity(item, true).GetComponent<global::PagerEntity>();
		if (component)
		{
			if (command == "stop")
			{
				component.SetOff();
				return;
			}
			if (command == "silenton")
			{
				component.SetSilentMode(true);
				return;
			}
			if (command == "silentoff")
			{
				component.SetSilentMode(false);
			}
		}
	}

	// Token: 0x040024FC RID: 9468
	public static readonly Translate.Phrase SilentOffTitle = new Translate.Phrase("silent_off", "Silent OFF");

	// Token: 0x040024FD RID: 9469
	public static readonly Translate.Phrase SilentOffDesc = new Translate.Phrase("silent_off_desc", "Emits a small buzzing sound at short distance");

	// Token: 0x040024FE RID: 9470
	public static readonly Translate.Phrase SilentOnTitle = new Translate.Phrase("silent_on", "Silent ON");

	// Token: 0x040024FF RID: 9471
	public static readonly Translate.Phrase SilentOnDesc = new Translate.Phrase("silent_on_desc", "Emits an audible sound at a distance");

	// Token: 0x04002500 RID: 9472
	public static readonly Translate.Phrase StopTitle = new Translate.Phrase("stop", "Stop");

	// Token: 0x04002501 RID: 9473
	public static readonly Translate.Phrase StopDesc = new Translate.Phrase("stop_desc", "Stop the alert");
}
