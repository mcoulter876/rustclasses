using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001942 RID: 6466
	public class UI_SessionPage : UI_Page
	{
		// Token: 0x04008E3B RID: 36411
		public static UI_SessionPage Instance;

		// Token: 0x04008E3C RID: 36412
		public HttpImage serverLogoImage;

		// Token: 0x04008E3D RID: 36413
		[SerializeField]
		private RustText _topServerName;

		// Token: 0x04008E3E RID: 36414
		[SerializeField]
		private GameObject _rustPlusBanner;

		// Token: 0x04008E3F RID: 36415
		[SerializeField]
		private GameObject _connectToServerButton;

		// Token: 0x04008E40 RID: 36416
		[SerializeField]
		private GameObject _quitButton;

		// Token: 0x04008E41 RID: 36417
		[SerializeField]
		private GameObject _quitDemo;

		// Token: 0x04008E42 RID: 36418
		[SerializeField]
		private GameObject _quitTutorial;

		// Token: 0x04008E43 RID: 36419
		[SerializeField]
		private RustButton _rustPlusButton;

		// Token: 0x04008E44 RID: 36420
		[SerializeField]
		private RustButton _tutorialButton;

		// Token: 0x04008E45 RID: 36421
		[SerializeField]
		private UI_ConnectModal _connectModal;

		// Token: 0x04008E46 RID: 36422
		[SerializeField]
		private CompanionSetupScreen _setupScreen;
	}
}
