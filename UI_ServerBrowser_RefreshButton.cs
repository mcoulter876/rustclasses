using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193C RID: 6460
	public class UI_ServerBrowser_RefreshButton : RustButton
	{
		// Token: 0x06009406 RID: 37894 RVA: 0x00349A9C File Offset: 0x00347C9C
		public void SetRefreshState(bool state)
		{
			if (this.loadingRotate == null)
			{
				return;
			}
			if (state)
			{
				this.loadingRotate.ContinuouslyRotate(true);
				base.SetToggleVisualOn();
				this.text.SetPhrase(this._cancelPhrase, Array.Empty<object>());
				return;
			}
			this.loadingRotate.Reset();
			this.loadingRotate.ContinuouslyRotate(false);
			base.SetToggleVisualOff();
			this.text.SetPhrase(this._refreshPhrase, Array.Empty<object>());
		}

		// Token: 0x04008E0F RID: 36367
		[SerializeField]
		private global::UI_LoadingRotate loadingRotate;

		// Token: 0x04008E10 RID: 36368
		[SerializeField]
		private Image refreshOverview;

		// Token: 0x04008E11 RID: 36369
		[SerializeField]
		private RustText text;

		// Token: 0x04008E12 RID: 36370
		private global::Translate.Phrase _refreshPhrase = new global::Translate.Phrase("serverbrowser.refresh", "Refresh");

		// Token: 0x04008E13 RID: 36371
		private global::Translate.Phrase _cancelPhrase = new global::Translate.Phrase("serverbrowser.cancel", "Cancel");
	}
}
