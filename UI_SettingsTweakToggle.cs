using System;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200196E RID: 6510
	public class UI_SettingsTweakToggle : UI_SettingsTweakConvar
	{
		// Token: 0x04008F60 RID: 36704
		public RustButton buttonControl;

		// Token: 0x04008F61 RID: 36705
		public bool inverse;

		// Token: 0x04008F62 RID: 36706
		public static string lastConVarChanged;

		// Token: 0x04008F63 RID: 36707
		public static TimeSince timeSinceLastConVarChange;
	}
}
