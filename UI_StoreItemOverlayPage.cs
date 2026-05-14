using System;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001994 RID: 6548
	public class UI_StoreItemOverlayPage : UI_Window
	{
		// Token: 0x0400904C RID: 36940
		[Header("Page Content")]
		[Space]
		[SerializeField]
		private CanvasGroup bodyCanvasGroup;

		// Token: 0x0400904D RID: 36941
		[SerializeField]
		private FlexTransition crossFadeTransition;

		// Token: 0x0400904E RID: 36942
		[SerializeField]
		private CoverVideo coverVideo;

		// Token: 0x0400904F RID: 36943
		[SerializeField]
		private CoverImage coverImage;

		// Token: 0x04009050 RID: 36944
		[SerializeField]
		private UI_BackgroundAspectRatioFitter coverBackground;

		// Token: 0x04009051 RID: 36945
		[SerializeField]
		private Canvas backButtonCanvas;

		// Token: 0x04009052 RID: 36946
		[SerializeField]
		private GameObject textContainerGroup;

		// Token: 0x04009053 RID: 36947
		[SerializeField]
		private RustText titleText;

		// Token: 0x04009054 RID: 36948
		[SerializeField]
		private GameObject itemGroup;

		// Token: 0x04009055 RID: 36949
		[SerializeField]
		private RustText itemNameText;

		// Token: 0x04009056 RID: 36950
		[SerializeField]
		private Image itemIconImage;

		// Token: 0x04009057 RID: 36951
		[SerializeField]
		private GameObject variantGroup;

		// Token: 0x04009058 RID: 36952
		[SerializeField]
		private RustText variantCoutText;

		// Token: 0x04009059 RID: 36953
		[Header("Gallery")]
		public SpriteAtlas SmallAtlas;

		// Token: 0x0400905A RID: 36954
		[SerializeField]
		private Transform galleryParent;

		// Token: 0x0400905B RID: 36955
		[SerializeField]
		private Canvas galleryCanvas;

		// Token: 0x0400905C RID: 36956
		[SerializeField]
		private CanvasGroup arrowButtons;

		// Token: 0x0400905D RID: 36957
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x0400905E RID: 36958
		[SerializeField]
		private CanvasGroup leftArrow;

		// Token: 0x0400905F RID: 36959
		[SerializeField]
		private CanvasGroup rightArrow;

		// Token: 0x04009060 RID: 36960
		[SerializeField]
		private UI_StoreAddCartButton cartButton;

		// Token: 0x04009061 RID: 36961
		[SerializeField]
		private GameObject ownedButton;

		// Token: 0x04009062 RID: 36962
		[SerializeField]
		[Space]
		private bool autoCycleEnabled = true;

		// Token: 0x04009063 RID: 36963
		[SerializeField]
		private float autoCycleInterval = 10f;

		// Token: 0x04009064 RID: 36964
		[SerializeField]
		[Header("Skin Viewer")]
		private global::UI_SkinViewerControls skinViewerControls;

		// Token: 0x04009065 RID: 36965
		[SerializeField]
		private CoverImage skinViewerImage;

		// Token: 0x04009066 RID: 36966
		[SerializeField]
		private UI_StoreCarrouselButton carouselButtonPrefab;

		// Token: 0x04009067 RID: 36967
		[SerializeField]
		[Space]
		private UI_StoreItemOverlayPage.PageContent pageContent;

		// Token: 0x02001995 RID: 6549
		[Serializable]
		public struct PageElement
		{
			// Token: 0x0600947D RID: 38013 RVA: 0x0034A7F8 File Offset: 0x003489F8
			public Translate.Phrase GetTitle()
			{
				if (this.Name != null && !string.IsNullOrEmpty(this.Name.english))
				{
					return this.Name;
				}
				if (this.Item != null)
				{
					return this.Item.displayName;
				}
				return string.Empty;
			}

			// Token: 0x0600947E RID: 38014 RVA: 0x0034A84C File Offset: 0x00348A4C
			public Translate.Phrase GetRedirectItemName()
			{
				if (this.Item != null && this.Item.isRedirectOf != null)
				{
					return this.Item.isRedirectOf.displayName;
				}
				if (this.overrideItem)
				{
					return this.ItemName;
				}
				return null;
			}

			// Token: 0x0600947F RID: 38015 RVA: 0x0034A89C File Offset: 0x00348A9C
			public Sprite GetRedirectItemIcon()
			{
				if (this.Item != null && this.Item.isRedirectOf != null)
				{
					return this.Item.isRedirectOf.iconSprite;
				}
				if (this.overrideItem)
				{
					return this.ItemIcon;
				}
				return null;
			}

			// Token: 0x04009068 RID: 36968
			public Translate.Phrase Name;

			// Token: 0x04009069 RID: 36969
			[global::ItemSelector]
			public global::ItemDefinition Item;

			// Token: 0x0400906A RID: 36970
			public bool isVideo;

			// Token: 0x0400906B RID: 36971
			public string videoURL;

			// Token: 0x0400906C RID: 36972
			public Sprite FullscreenSprite;

			// Token: 0x0400906D RID: 36973
			public Sprite GallerySprite;

			// Token: 0x0400906E RID: 36974
			[Min(0f)]
			public int VariantCount;

			// Token: 0x0400906F RID: 36975
			public bool overrideItem;

			// Token: 0x04009070 RID: 36976
			public Translate.Phrase ItemName;

			// Token: 0x04009071 RID: 36977
			public Sprite ItemIcon;

			// Token: 0x04009072 RID: 36978
			public bool UseSkinViewer;
		}

		// Token: 0x02001996 RID: 6550
		[Serializable]
		public struct PageContent
		{
			// Token: 0x04009073 RID: 36979
			public UI_StoreItemOverlayPage.PageElement[] Elements;
		}
	}
}
