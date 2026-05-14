using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001969 RID: 6505
	public class UI_SettingsTweakKeyBind : UI_SettingsTweakBase
	{
		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x0600943F RID: 37951 RVA: 0x0034A0C8 File Offset: 0x003482C8
		// (set) Token: 0x06009440 RID: 37952 RVA: 0x0034A0D0 File Offset: 0x003482D0
		public static bool IsBinding { get; private set; }

		// Token: 0x04008F4D RID: 36685
		[Space]
		public GameObject blockingCanvas;

		// Token: 0x04008F4E RID: 36686
		public RustButton button;

		// Token: 0x04008F4F RID: 36687
		public RustText labelText;

		// Token: 0x04008F50 RID: 36688
		public UI_SettingsKeyBindButton btnA;

		// Token: 0x04008F51 RID: 36689
		public UI_SettingsKeyBindButton btnB;

		// Token: 0x04008F52 RID: 36690
		public CanvasGroup resetButton;

		// Token: 0x04008F53 RID: 36691
		public string bindString;
	}
}
