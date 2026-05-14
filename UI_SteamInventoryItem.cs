using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001959 RID: 6489
	public class UI_SteamInventoryItem : MonoBehaviour
	{
		// Token: 0x04008EEA RID: 36586
		public RustButton button;

		// Token: 0x04008EEB RID: 36587
		[SerializeField]
		private HttpImage image;

		// Token: 0x04008EEC RID: 36588
		[SerializeField]
		private GameObject takeoverGroup;

		// Token: 0x04008EED RID: 36589
		[SerializeField]
		private CoverImage takeoverImage;

		// Token: 0x04008EEE RID: 36590
		[SerializeField]
		private RustText nameText;

		// Token: 0x04008EEF RID: 36591
		[SerializeField]
		private RustText subtitleText;

		// Token: 0x04008EF0 RID: 36592
		[SerializeField]
		private GameObject twitchDropTag;

		// Token: 0x04008EF1 RID: 36593
		public IPlayerItem PlayerItem;
	}
}
