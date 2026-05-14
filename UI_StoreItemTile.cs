using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001997 RID: 6551
	public class UI_StoreItemTile : global::BaseMonoBehaviour
	{
		// Token: 0x04009074 RID: 36980
		public RustButton button;

		// Token: 0x04009075 RID: 36981
		[SerializeField]
		public CanvasGroup animatedParent;

		// Token: 0x04009076 RID: 36982
		[SerializeField]
		private RustText skinNameText;

		// Token: 0x04009077 RID: 36983
		[SerializeField]
		private RustText itemTypeText;

		// Token: 0x04009078 RID: 36984
		[SerializeField]
		[Space]
		private CanvasGroup imageGroup;

		// Token: 0x04009079 RID: 36985
		[SerializeField]
		protected HttpImage httpImage;

		// Token: 0x0400907A RID: 36986
		[SerializeField]
		private CoverVideo coverVideo;

		// Token: 0x0400907B RID: 36987
		[SerializeField]
		public CoverImage coverImage;

		// Token: 0x0400907C RID: 36988
		[Space]
		[SerializeField]
		[Header("Header")]
		private GameObject headerTextGroup;

		// Token: 0x0400907D RID: 36989
		[SerializeField]
		private RustText headerText;

		// Token: 0x0400907E RID: 36990
		[SerializeField]
		private FlexElement paddedContainer;

		// Token: 0x0400907F RID: 36991
		[SerializeField]
		private UI_StoreAddCartButton cartButton;

		// Token: 0x04009080 RID: 36992
		[SerializeField]
		[Space]
		private GameObject ownedOverlay;

		// Token: 0x04009081 RID: 36993
		[SerializeField]
		private GameObject ownedTag;

		// Token: 0x04009082 RID: 36994
		[SerializeField]
		private bool disableCartWhenOwned;

		// Token: 0x04009083 RID: 36995
		[SerializeField]
		private bool fadeIconWhenOwned = true;
	}
}
