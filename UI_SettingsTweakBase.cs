using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001963 RID: 6499
	public abstract class UI_SettingsTweakBase : MonoBehaviour
	{
		// Token: 0x04008F2A RID: 36650
		public Translate.Phrase tooltip;

		// Token: 0x04008F2B RID: 36651
		public Sprite tooltipImage;

		// Token: 0x04008F2C RID: 36652
		public string tooltipVideoURL;

		// Token: 0x04008F2D RID: 36653
		[Tooltip("For any clickable URL in the tooltip.")]
		public string tooltipExternalURL;
	}
}
