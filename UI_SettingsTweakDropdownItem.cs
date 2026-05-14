using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001968 RID: 6504
	public class UI_SettingsTweakDropdownItem : MonoBehaviour
	{
		// Token: 0x0600943D RID: 37949 RVA: 0x0034A094 File Offset: 0x00348294
		public void SetSelected(bool selected)
		{
			this.Button.Styles = (selected ? this.SelectedStyle : this.DefaultStyle);
			this.Button.ApplyStyles();
		}

		// Token: 0x04008F48 RID: 36680
		public Image Image;

		// Token: 0x04008F49 RID: 36681
		public RustText Text;

		// Token: 0x04008F4A RID: 36682
		[Space]
		public StyleAsset DefaultStyle;

		// Token: 0x04008F4B RID: 36683
		public StyleAsset SelectedStyle;

		// Token: 0x04008F4C RID: 36684
		public RustButton Button;
	}
}
