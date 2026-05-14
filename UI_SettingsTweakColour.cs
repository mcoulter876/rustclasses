using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001964 RID: 6500
	public class UI_SettingsTweakColour : UI_SettingsTweakConvar
	{
		// Token: 0x04008F2E RID: 36654
		public Image BackgroundImage;

		// Token: 0x04008F2F RID: 36655
		public RustButton Opener;

		// Token: 0x04008F30 RID: 36656
		public RectTransform Dropdown;

		// Token: 0x04008F31 RID: 36657
		public RectTransform DropdownContainer;

		// Token: 0x04008F32 RID: 36658
		public GameObject DropdownItemPrefab;

		// Token: 0x04008F33 RID: 36659
		public global::AccessibilityColourCollection forColourCollection;

		// Token: 0x04008F34 RID: 36660
		public global::AccessibilityMaterialCollection forMaterialCollection;

		// Token: 0x04008F35 RID: 36661
		public int currentValue;
	}
}
