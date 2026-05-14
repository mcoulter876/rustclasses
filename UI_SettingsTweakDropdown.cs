using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001966 RID: 6502
	public class UI_SettingsTweakDropdown : UI_SettingsTweakConvar
	{
		// Token: 0x04008F39 RID: 36665
		public RustText Current;

		// Token: 0x04008F3A RID: 36666
		public Image CurrentColor;

		// Token: 0x04008F3B RID: 36667
		public RustButton Opener;

		// Token: 0x04008F3C RID: 36668
		public RectTransform Dropdown;

		// Token: 0x04008F3D RID: 36669
		public RectTransform DropdownContainer;

		// Token: 0x04008F3E RID: 36670
		public GameObject DropdownItemPrefab;

		// Token: 0x04008F3F RID: 36671
		public UI_SettingsTweakDropdown.NameValue[] nameValues;

		// Token: 0x04008F40 RID: 36672
		public bool forceEnglish;

		// Token: 0x04008F41 RID: 36673
		[HideInInspector]
		public int currentValue;

		// Token: 0x02001967 RID: 6503
		[Serializable]
		public class NameValue
		{
			// Token: 0x04008F42 RID: 36674
			public string value;

			// Token: 0x04008F43 RID: 36675
			public Color imageColor;

			// Token: 0x04008F44 RID: 36676
			public Translate.Phrase label;

			// Token: 0x04008F45 RID: 36677
			public string untranslatedLabel;

			// Token: 0x04008F46 RID: 36678
			public bool rightToLeft;

			// Token: 0x04008F47 RID: 36679
			public bool useColorInsteadOfText;
		}
	}
}
