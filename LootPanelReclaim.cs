using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200112F RID: 4399
public class LootPanelReclaim : global::LootPanel
{
	// Token: 0x04006204 RID: 25092
	public int oldOverflow = -1;

	// Token: 0x04006205 RID: 25093
	public Text overflowText;

	// Token: 0x04006206 RID: 25094
	public GameObject overflowObject;

	// Token: 0x04006207 RID: 25095
	public static readonly Translate.Phrase MorePhrase = new Translate.Phrase("reclaim.more", "additional items...");
}
