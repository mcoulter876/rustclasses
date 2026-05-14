using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001946 RID: 6470
	public class UI_InteractionToast : UI_Window
	{
		// Token: 0x04008E6B RID: 36459
		[SerializeField]
		[Header("Interaction Modal")]
		private RustText _text;

		// Token: 0x04008E6C RID: 36460
		[SerializeField]
		private GameObject _informationPanel;

		// Token: 0x04008E6D RID: 36461
		[SerializeField]
		private RustText _informationTitle;

		// Token: 0x04008E6E RID: 36462
		[SerializeField]
		private RustText _informationText;

		// Token: 0x04008E6F RID: 36463
		[SerializeField]
		private RustButton _firstButton;

		// Token: 0x04008E70 RID: 36464
		[SerializeField]
		private RustButton _secondButton;

		// Token: 0x04008E71 RID: 36465
		[SerializeField]
		private RustIcon _firstIcon;

		// Token: 0x04008E72 RID: 36466
		[SerializeField]
		private RustIcon _secondIcon;
	}
}
