using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200194E RID: 6478
	public class Hero : SingletonComponent<Hero>
	{
		// Token: 0x04008E9E RID: 36510
		public CanvasGroup CanvasGroup;

		// Token: 0x04008E9F RID: 36511
		public Video VideoPlayer;

		// Token: 0x04008EA0 RID: 36512
		public RustText TitleText;

		// Token: 0x04008EA1 RID: 36513
		public RustText ButtonText;

		// Token: 0x04008EA2 RID: 36514
		public HttpImage TitleImage;

		// Token: 0x04008EA3 RID: 36515
		[Header("Item Store Links")]
		public RustButton ItemStoreButton;

		// Token: 0x04008EA4 RID: 36516
		public RustButton LimitedTabButton;

		// Token: 0x04008EA5 RID: 36517
		public RustButton GeneralTabButton;
	}
}
