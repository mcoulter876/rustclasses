using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001962 RID: 6498
	public class UI_SettingsKeyBindButton : MonoBehaviour
	{
		// Token: 0x04008F25 RID: 36645
		[HideInInspector]
		public string currentBind;

		// Token: 0x04008F26 RID: 36646
		public RustButton button;

		// Token: 0x04008F27 RID: 36647
		public StyleAsset boundStyle;

		// Token: 0x04008F28 RID: 36648
		public StyleAsset notBoundStyle;

		// Token: 0x04008F29 RID: 36649
		public RustText text;
	}
}
