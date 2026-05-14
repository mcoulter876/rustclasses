using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001953 RID: 6483
	public class UI_SteamInventoryItemBaseModal : UI_Window
	{
		// Token: 0x04008EB0 RID: 36528
		[SerializeField]
		protected GameObject skinViewerGroup;

		// Token: 0x04008EB1 RID: 36529
		[SerializeField]
		protected GameObject staticIconGroup;

		// Token: 0x04008EB2 RID: 36530
		[Space]
		[SerializeField]
		protected HttpImage iconImage;

		// Token: 0x04008EB3 RID: 36531
		[SerializeField]
		protected RustText nameText;

		// Token: 0x04008EB4 RID: 36532
		[SerializeField]
		protected RustText descText;

		// Token: 0x04008EB5 RID: 36533
		[SerializeField]
		protected RustText itemTypeText;

		// Token: 0x04008EB6 RID: 36534
		[SerializeField]
		private UI_BackgroundAspectRatioFitter background;

		// Token: 0x04008EB7 RID: 36535
		[SerializeField]
		[Header("Marketable Tag")]
		private GameObject marketablePriceGroup;

		// Token: 0x04008EB8 RID: 36536
		[SerializeField]
		private GameObject marketableLockedGroup;

		// Token: 0x04008EB9 RID: 36537
		[SerializeField]
		protected RustText daysLeftText;

		// Token: 0x04008EBA RID: 36538
		[SerializeField]
		protected RustText priceText;

		// Token: 0x04008EBB RID: 36539
		[SerializeField]
		private List<UI_SteamInventoryItemBaseModal.Tag> tagDefinitions = new List<UI_SteamInventoryItemBaseModal.Tag>();

		// Token: 0x04008EBC RID: 36540
		[SerializeField]
		[Header("Gallery")]
		private GameObject gallery;

		// Token: 0x04008EBD RID: 36541
		[SerializeField]
		private RectTransform galleryItemParent;

		// Token: 0x04008EBE RID: 36542
		[SerializeField]
		private global::GameObjectRef galleryItemPrefab;

		// Token: 0x04008EBF RID: 36543
		[SerializeField]
		private ScrollRect galleryScrollRect;

		// Token: 0x04008EC0 RID: 36544
		[SerializeField]
		private CanvasGroup leftArrow;

		// Token: 0x04008EC1 RID: 36545
		[SerializeField]
		private CanvasGroup rightArrow;

		// Token: 0x04008EC2 RID: 36546
		[SerializeField]
		[Header("Skin Viewer")]
		private CoverImage skinViewerImage;

		// Token: 0x04008EC3 RID: 36547
		[SerializeField]
		private GameObject icon3D;

		// Token: 0x04008EC4 RID: 36548
		[SerializeField]
		private GameObject skinFullscreenButton;

		// Token: 0x04008EC5 RID: 36549
		[SerializeField]
		private GameObject loadingOverlay;

		// Token: 0x04008EC6 RID: 36550
		[SerializeField]
		private Color loadingColor;

		// Token: 0x04008EC7 RID: 36551
		[SerializeField]
		private AnimationCurve loadingCompletePunchCurve;

		// Token: 0x02001954 RID: 6484
		[Serializable]
		private struct Tag
		{
			// Token: 0x04008EC8 RID: 36552
			public string Name;

			// Token: 0x04008EC9 RID: 36553
			public GameObject GameObject;
		}
	}
}
