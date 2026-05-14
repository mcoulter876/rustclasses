using System;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200197E RID: 6526
	public class UI_StoreGeneralTab : UI_StoreTabBase
	{
		// Token: 0x04008FAE RID: 36782
		[SerializeField]
		[Space]
		private ScrollRect scrollRect;

		// Token: 0x04008FAF RID: 36783
		[SerializeField]
		private RectTransform content;

		// Token: 0x04008FB0 RID: 36784
		[SerializeField]
		private FlexElement scrollRectContentFlex;

		// Token: 0x04008FB1 RID: 36785
		[Space]
		[SerializeField]
		private UI_StoreGeneralTab.Section[] sections;

		// Token: 0x04008FB2 RID: 36786
		[SerializeField]
		private RectMask2D mask;

		// Token: 0x0200197F RID: 6527
		[Serializable]
		public struct Section
		{
			// Token: 0x04008FB3 RID: 36787
			public string Name;

			// Token: 0x04008FB4 RID: 36788
			public GameObject Group;

			// Token: 0x04008FB5 RID: 36789
			public RectTransform MarkdownTarget;

			// Token: 0x04008FB6 RID: 36790
			public RustButton Button;
		}
	}
}
