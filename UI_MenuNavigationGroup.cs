using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001949 RID: 6473
	public class UI_MenuNavigationGroup : UI_RustButtonGroup
	{
		// Token: 0x04008E79 RID: 36473
		[Header("Navigation Groups (IGNORE BUTTON GROUPS - Just Add Here)")]
		[SerializeField]
		private List<UI_MenuNavigationGroup.TabButton> _navigationGroups = new List<UI_MenuNavigationGroup.TabButton>();

		// Token: 0x0200194A RID: 6474
		[Serializable]
		private class TabButton
		{
			// Token: 0x04008E7A RID: 36474
			public RustButton Button;

			// Token: 0x04008E7B RID: 36475
			public string Path;
		}
	}
}
