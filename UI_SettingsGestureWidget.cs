using System;
using LeTai.TrueShadow;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200195E RID: 6494
	public class UI_SettingsGestureWidget : UI_SettingsGestureDraggable
	{
		// Token: 0x04008F17 RID: 36631
		[SerializeField]
		private StyleAsset boundStyle;

		// Token: 0x04008F18 RID: 36632
		[SerializeField]
		private StyleAsset emptyStyle;

		// Token: 0x04008F19 RID: 36633
		[SerializeField]
		[Space]
		private Image gestureIcon;

		// Token: 0x04008F1A RID: 36634
		[SerializeField]
		private GameObject emptyIcon;

		// Token: 0x04008F1B RID: 36635
		[SerializeField]
		private GameObject hoverImage;

		// Token: 0x04008F1C RID: 36636
		[SerializeField]
		private Canvas canvas;

		// Token: 0x04008F1D RID: 36637
		[SerializeField]
		private TrueShadow shadow;
	}
}
