using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200196F RID: 6511
	public class UI_Popup_CrosshairImportExport : UI_Popup
	{
		// Token: 0x04008F64 RID: 36708
		[SerializeField]
		private bool isExport;

		// Token: 0x04008F65 RID: 36709
		[SerializeField]
		private RustInput inputField;

		// Token: 0x04008F66 RID: 36710
		[SerializeField]
		private RustText placeHolderTextField;

		// Token: 0x04008F67 RID: 36711
		[SerializeField]
		private RustText copyButtonTextField;

		// Token: 0x04008F68 RID: 36712
		[SerializeField]
		private Image inputFieldBackgroundImage;

		// Token: 0x04008F69 RID: 36713
		[SerializeField]
		private Color defaultBackgroundColor;

		// Token: 0x04008F6A RID: 36714
		[SerializeField]
		private Color failedBackgroundColor;

		// Token: 0x04008F6B RID: 36715
		public Translate.Phrase placeHolderPhrase;

		// Token: 0x04008F6C RID: 36716
		public Translate.Phrase invalidCodePhrase;

		// Token: 0x04008F6D RID: 36717
		public Translate.Phrase copyCodePhrase;

		// Token: 0x04008F6E RID: 36718
		public Translate.Phrase copiedPhrase;
	}
}
