using System;
using System.Collections.Generic;
using Rust.UI;
using UnityEngine;

// Token: 0x02000387 RID: 903
public class LootPanelToolCupboard : global::LootPanel
{
	// Token: 0x04001FD5 RID: 8149
	public List<global::VirtualItemIcon> costIcons;

	// Token: 0x04001FD6 RID: 8150
	public RustText protectedText;

	// Token: 0x04001FD7 RID: 8151
	public GameObject baseNotProtectedObj;

	// Token: 0x04001FD8 RID: 8152
	public GameObject baseProtectedObj;

	// Token: 0x04001FD9 RID: 8153
	public Translate.Phrase protectedPrefix;

	// Token: 0x04001FDA RID: 8154
	public global::Tooltip costToolTip;

	// Token: 0x04001FDB RID: 8155
	public Translate.Phrase blocksPhrase;

	// Token: 0x04001FDC RID: 8156
	public Translate.Phrase blocksAndDoorsPhrase;

	// Token: 0x04001FDD RID: 8157
	public GameObject toolsRow;
}
