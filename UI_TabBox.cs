using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193F RID: 6463
	public class UI_TabBox : MonoBehaviour
	{
		// Token: 0x04008E31 RID: 36401
		[SerializeField]
		private bool _autoClose = true;

		// Token: 0x04008E32 RID: 36402
		[SerializeField]
		private RustText _filterEnabledText;

		// Token: 0x04008E33 RID: 36403
		[SerializeField]
		private RustButton _collapseButton;

		// Token: 0x04008E34 RID: 36404
		[SerializeField]
		private Image _spacerImage;

		// Token: 0x04008E35 RID: 36405
		public static readonly Translate.Phrase FiltersPhrase = new Translate.Phrase("tabbox.filters", "{0} filters");

		// Token: 0x04008E36 RID: 36406
		public static readonly Translate.Phrase EnabledPhrase = new Translate.Phrase("tabbox.filters.enabled", "enabled");

		// Token: 0x04008E37 RID: 36407
		public static readonly Translate.Phrase DisabledPhrase = new Translate.Phrase("tabbox.filters.disabled", "disabled");
	}
}
