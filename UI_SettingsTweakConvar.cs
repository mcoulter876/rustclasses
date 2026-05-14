using System;
using UnityEngine.Events;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001965 RID: 6501
	public class UI_SettingsTweakConvar : UI_SettingsTweakBase
	{
		// Token: 0x04008F36 RID: 36662
		public string convarName;

		// Token: 0x04008F37 RID: 36663
		public bool ApplyImmediatelyOnChange = true;

		// Token: 0x04008F38 RID: 36664
		public UnityEvent onValueChanged = new UnityEvent();
	}
}
