using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001986 RID: 6534
	public class UI_StoreCarrouselButton : MonoBehaviour
	{
		// Token: 0x0600946D RID: 37997 RVA: 0x0034A508 File Offset: 0x00348708
		public void UpdateGauge(float fillAmount)
		{
			if (fillAmount != 0f && !this.gaugeParent.activeInHierarchy)
			{
				this.gaugeParent.SetActive(true);
			}
			else if (fillAmount == 0f && this.gaugeParent.activeInHierarchy)
			{
				this.gaugeParent.SetActive(false);
			}
			this.gaugeImage.fillAmount = fillAmount;
		}

		// Token: 0x0600946E RID: 37998 RVA: 0x0034A568 File Offset: 0x00348768
		public void Init(UI_StoreItemOverlayPage.PageElement element, UI_StoreItemOverlayPage page)
		{
			if (!element.UseSkinViewer)
			{
				if (element.Name != null && !string.IsNullOrEmpty(element.Name.english))
				{
					this.titleText.SetPhrase(element.Name, Array.Empty<object>());
				}
				else if (element.Item != null)
				{
					this.titleText.SetPhrase(element.Item.displayName, Array.Empty<object>());
				}
			}
			this.skinViewerGroup.SetActive(element.UseSkinViewer);
			this.videoIcon.SetActive(element.isVideo);
			Sprite sprite = (element.GallerySprite == null) ? element.FullscreenSprite : element.GallerySprite;
			Sprite sprite2 = null;
			if (sprite != null && page.SmallAtlas != null && sprite.rect.width > 512f && sprite.rect.height > 512f)
			{
				sprite2 = page.SmallAtlas.GetSprite(sprite.name);
			}
			this.coverImage.sprite = ((sprite2 != null) ? sprite2 : sprite);
			this.variantGroup.SetActive(element.VariantCount > 0);
			this.variantText.SetText(element.VariantCount.ToString());
		}

		// Token: 0x0600946F RID: 37999 RVA: 0x0034A6B0 File Offset: 0x003488B0
		public void Init(string imageURL)
		{
			if (this.httpImage != null)
			{
				this.httpImage.Load(imageURL);
			}
		}

		// Token: 0x04008FDE RID: 36830
		public RustButton button;

		// Token: 0x04008FDF RID: 36831
		[Space]
		public RustText titleText;

		// Token: 0x04008FE0 RID: 36832
		public RustText subtitleText;

		// Token: 0x04008FE1 RID: 36833
		public CoverImage coverImage;

		// Token: 0x04008FE2 RID: 36834
		public GameObject videoIcon;

		// Token: 0x04008FE3 RID: 36835
		[Space]
		public GameObject gaugeParent;

		// Token: 0x04008FE4 RID: 36836
		public Image gaugeImage;

		// Token: 0x04008FE5 RID: 36837
		public GameObject variantGroup;

		// Token: 0x04008FE6 RID: 36838
		public RustText variantText;

		// Token: 0x04008FE7 RID: 36839
		[Space]
		public GameObject skinViewerGroup;

		// Token: 0x04008FE8 RID: 36840
		public HttpImage httpImage;
	}
}
