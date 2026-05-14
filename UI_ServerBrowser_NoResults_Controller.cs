using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193B RID: 6459
	public class UI_ServerBrowser_NoResults_Controller : MonoBehaviour
	{
		// Token: 0x04008E0C RID: 36364
		[SerializeField]
		private CanvasGroup _noServersFound;

		// Token: 0x04008E0D RID: 36365
		[SerializeField]
		private RustButton _button;

		// Token: 0x04008E0E RID: 36366
		[SerializeField]
		private FlexTransition _transition;
	}
}
