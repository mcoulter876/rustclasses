using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200199F RID: 6559
	public class UI_Popup : UI_Window
	{
		// Token: 0x040090A2 RID: 37026
		[Space]
		[SerializeField]
		private Transform buttonsParent;

		// Token: 0x040090A3 RID: 37027
		[SerializeField]
		private RustText titleText;

		// Token: 0x040090A4 RID: 37028
		[SerializeField]
		private RustText messageText;

		// Token: 0x040090A5 RID: 37029
		[SerializeField]
		private RustButton buttonTemplate;

		// Token: 0x040090A6 RID: 37030
		[SerializeField]
		private RustButton[] buttons;
	}
}
