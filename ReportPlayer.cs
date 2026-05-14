using System;
using UnityEngine;

namespace Rust.UI
{
	// Token: 0x0200190F RID: 6415
	public class ReportPlayer : global::UIDialog
	{
		// Token: 0x04008D2A RID: 36138
		public const string BreakServerRulesKey = "break_server_rules";

		// Token: 0x04008D2B RID: 36139
		public GameObject FindPlayer;

		// Token: 0x04008D2C RID: 36140
		public GameObject GetInformation;

		// Token: 0x04008D2D RID: 36141
		public GameObject Finished;

		// Token: 0x04008D2E RID: 36142
		public GameObject RecentlyReported;

		// Token: 0x04008D2F RID: 36143
		public Dropdown ReasonDropdown;

		// Token: 0x04008D30 RID: 36144
		public RustInput Subject;

		// Token: 0x04008D31 RID: 36145
		public RustInput Message;

		// Token: 0x04008D32 RID: 36146
		public RustButton ReportButton;

		// Token: 0x04008D33 RID: 36147
		public global::SteamUserButton SteamUserButton;

		// Token: 0x04008D34 RID: 36148
		public RustIcon ProgressIcon;

		// Token: 0x04008D35 RID: 36149
		public RustText ProgressText;

		// Token: 0x04008D36 RID: 36150
		public static Option[] ReportReasons = new Option[]
		{
			new Option(new Translate.Phrase("report.reason.none", "Select an option"), "none", false, Icons.Bars),
			new Option(new Translate.Phrase("report.reason.abuse", "Racism/Sexism/Abusive"), "abusive", false, Icons.Angry),
			new Option(new Translate.Phrase("report.reason.cheat", "Cheating"), "cheat", false, Icons.Crosshairs),
			new Option(new Translate.Phrase("report.reason.spam", "Spamming"), "spam", false, Icons.Bullhorn),
			new Option(new Translate.Phrase("report.reason.name", "Offensive Name"), "name", false, Icons.Radiation),
			new Option(new Translate.Phrase("report.reason.server_rules", "Breaking Server Rules"), "break_server_rules", false, Icons.ExclamationCircle)
		};
	}
}
