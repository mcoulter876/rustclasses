using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001988 RID: 6536
	public class UI_StoreCheckoutResultButton : MonoBehaviour
	{
		// Token: 0x04008FEF RID: 36847
		public RustButton button;

		// Token: 0x04008FF0 RID: 36848
		[Space]
		[SerializeField]
		private RustText titleText;

		// Token: 0x04008FF1 RID: 36849
		[SerializeField]
		private RustText subtitleText;

		// Token: 0x04008FF2 RID: 36850
		[Space]
		[SerializeField]
		private CoverImage takeoverImage;

		// Token: 0x04008FF3 RID: 36851
		[SerializeField]
		private HttpImage httpImage;

		// Token: 0x04008FF4 RID: 36852
		[Space]
		[SerializeField]
		private GameObject gaugeParent;

		// Token: 0x04008FF5 RID: 36853
		[SerializeField]
		private Image gaugeImage;

		// Token: 0x04008FF6 RID: 36854
		[Space]
		[Header("Animation")]
		[SerializeField]
		private CanvasGroup canvasGroup;
	}
}
