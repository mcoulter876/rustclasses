using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001970 RID: 6512
	public class UI_SafeModeWarning : UI_Popup, IClientComponent
	{
		// Token: 0x04008F6F RID: 36719
		[Space]
		[SerializeField]
		private GameObject yesButton;

		// Token: 0x04008F70 RID: 36720
		[SerializeField]
		private GameObject timer;

		// Token: 0x04008F71 RID: 36721
		[SerializeField]
		private RustText timerText;

		// Token: 0x04008F72 RID: 36722
		[SerializeField]
		private float timeToWait = 5f;
	}
}
