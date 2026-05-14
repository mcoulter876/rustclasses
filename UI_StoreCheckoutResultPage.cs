using System;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001989 RID: 6537
	public class UI_StoreCheckoutResultPage : UI_Window
	{
		// Token: 0x04008FF7 RID: 36855
		[SerializeField]
		[Space]
		private FlexTransition crossFadeTransition;

		// Token: 0x04008FF8 RID: 36856
		[SerializeField]
		private CoverImage coverBackground;

		// Token: 0x04008FF9 RID: 36857
		[SerializeField]
		private Sprite defaultBackground;

		// Token: 0x04008FFA RID: 36858
		[SerializeField]
		private RustText itemNameText;

		// Token: 0x04008FFB RID: 36859
		[SerializeField]
		private RustText itemSubtitleText;

		// Token: 0x04008FFC RID: 36860
		[SerializeField]
		[Space]
		private UI_StoreCheckoutResultButton carrouselButtonPrefab;

		// Token: 0x04008FFD RID: 36861
		[SerializeField]
		private RectTransform buttonsParent;

		// Token: 0x04008FFE RID: 36862
		[Space]
		[SerializeField]
		private GraphicRaycaster footerGraphicRaycaster;

		// Token: 0x04008FFF RID: 36863
		[SerializeField]
		private CanvasGroup arrowButtons;

		// Token: 0x04009000 RID: 36864
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x04009001 RID: 36865
		[SerializeField]
		private FlexElement scrollContentFlex;

		// Token: 0x04009002 RID: 36866
		[SerializeField]
		private CanvasGroup leftArrow;

		// Token: 0x04009003 RID: 36867
		[SerializeField]
		private CanvasGroup rightArrow;

		// Token: 0x04009004 RID: 36868
		[SerializeField]
		private bool autoCycleEnabled = true;

		// Token: 0x04009005 RID: 36869
		[SerializeField]
		private float autoCycleInterval = 10f;

		// Token: 0x04009006 RID: 36870
		[SerializeField]
		private UI_StoreTakeover localTakeovers;

		// Token: 0x04009007 RID: 36871
		[Space]
		[Header("Skin Viewer")]
		[SerializeField]
		private CoverImage skinViewerImage;

		// Token: 0x04009008 RID: 36872
		[SerializeField]
		private GameObject icon3D;

		// Token: 0x04009009 RID: 36873
		[SerializeField]
		private GameObject icon2D;

		// Token: 0x0400900A RID: 36874
		[SerializeField]
		private GameObject loadingOverlay;

		// Token: 0x0400900B RID: 36875
		[SerializeField]
		protected HttpImage iconImage;

		// Token: 0x0400900C RID: 36876
		[SerializeField]
		[Header("Intro Sequence")]
		private CanvasGroup fadeOverlay;

		// Token: 0x0400900D RID: 36877
		[SerializeField]
		private CanvasGroup inventoryButton;
	}
}
