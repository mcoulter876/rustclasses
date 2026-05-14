using System;
using UnityEngine;

namespace Rust.UI.MainMenu.Workshop
{
	// Token: 0x020019A1 RID: 6561
	public class UI_Workshop : UI_Page
	{
		// Token: 0x040090B1 RID: 37041
		public static UI_Workshop Instance;

		// Token: 0x040090B2 RID: 37042
		[SerializeField]
		private UI_WorkshopItemList itemList;

		// Token: 0x040090B3 RID: 37043
		[SerializeField]
		private RustButton initialTabButton;

		// Token: 0x040090B4 RID: 37044
		public static Translate.Phrase loading_workshop = new global::TokenisedPhrase("loading.workshop", "Loading Workshop");

		// Token: 0x040090B5 RID: 37045
		public static Translate.Phrase loading_workshop_setup = new global::TokenisedPhrase("loading.workshop.initializing", "Setting Up Scene");

		// Token: 0x040090B6 RID: 37046
		public static Translate.Phrase loading_workshop_skinnables = new global::TokenisedPhrase("loading.workshop.skinnables", "Getting Skinnables");

		// Token: 0x040090B7 RID: 37047
		public static Translate.Phrase loading_workshop_item = new global::TokenisedPhrase("loading.workshop.item", "Loading Item Data");

		// Token: 0x040090B8 RID: 37048
		private readonly Translate.Phrase createNewSkinPhrase = new Translate.Phrase("workshop.createskin.title", "Create skin");

		// Token: 0x040090B9 RID: 37049
		private readonly Translate.Phrase createNewSkinBodyPhrase = new Translate.Phrase("workshop.createskin.body", "Do you want to create a new skin? This will load the workshop scene.");

		// Token: 0x040090BA RID: 37050
		private readonly Translate.Phrase yesPhrase = new Translate.Phrase("workshop.continue", "Continue");

		// Token: 0x040090BB RID: 37051
		private readonly Translate.Phrase cancelPhrase = new Translate.Phrase("workshop.cancel", "Cancel");
	}
}
