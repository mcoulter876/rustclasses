using System;
using UnityEngine;

// Token: 0x02000339 RID: 825
public class BeehiveLootPanel : global::LootPanel
{
	// Token: 0x04001EC3 RID: 7875
	[Header("Info Bars")]
	public global::InfoBar Indoors;

	// Token: 0x04001EC4 RID: 7876
	public global::InfoBar Humidity;

	// Token: 0x04001EC5 RID: 7877
	public global::InfoBar Temperature;

	// Token: 0x04001EC6 RID: 7878
	public global::InfoBar Overall;

	// Token: 0x04001EC7 RID: 7879
	[Header("Grids")]
	public global::LootGrid LootGrid_Input;

	// Token: 0x04001EC8 RID: 7880
	public global::LootGrid LootGrid_Output;

	// Token: 0x04001EC9 RID: 7881
	[Header("Status")]
	public global::StatusPanel status;

	// Token: 0x04001ECA RID: 7882
	public static readonly Translate.Phrase YesIndoors = new Translate.Phrase("beehive.indoors.yes", "YES");

	// Token: 0x04001ECB RID: 7883
	public static readonly Translate.Phrase NoIndoors = new Translate.Phrase("beehive.indoors.no", "NO");
}
