using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200198C RID: 6540
	public class UI_StoreItemDLC : MonoBehaviour
	{
		// Token: 0x04009010 RID: 36880
		public int appID;

		// Token: 0x04009011 RID: 36881
		public UI_StoreItemOverlayPage overlayPagePrefab;

		// Token: 0x04009012 RID: 36882
		public UI_StoreAddCartButton cartButton;

		// Token: 0x04009013 RID: 36883
		private IPlayerItemDefinition _item;
	}
}
