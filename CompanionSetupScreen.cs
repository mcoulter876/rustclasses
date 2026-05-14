using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200194C RID: 6476
	public class CompanionSetupScreen : UI_Window
	{
		// Token: 0x04008E88 RID: 36488
		public const string PairedKey = "companionPaired";

		// Token: 0x04008E89 RID: 36489
		public GameObject pleaseSignInMessage;

		// Token: 0x04008E8A RID: 36490
		public GameObject loadingMessage;

		// Token: 0x04008E8B RID: 36491
		public GameObject errorMessage;

		// Token: 0x04008E8C RID: 36492
		public GameObject notSupportedMessage;

		// Token: 0x04008E8D RID: 36493
		public GameObject disabledMessage;

		// Token: 0x04008E8E RID: 36494
		public GameObject enabledMessage;

		// Token: 0x04008E8F RID: 36495
		public GameObject refreshButton;

		// Token: 0x04008E90 RID: 36496
		public GameObject enableButton;

		// Token: 0x04008E91 RID: 36497
		public GameObject disableButton;

		// Token: 0x04008E92 RID: 36498
		public GameObject pairButton;

		// Token: 0x04008E93 RID: 36499
		public RustText serverName;

		// Token: 0x04008E94 RID: 36500
		public FlexTransition removeFooterTransition;

		// Token: 0x0200194D RID: 6477
		public enum ScreenState
		{
			// Token: 0x04008E96 RID: 36502
			Loading,
			// Token: 0x04008E97 RID: 36503
			Error,
			// Token: 0x04008E98 RID: 36504
			NoServer,
			// Token: 0x04008E99 RID: 36505
			NotSupported,
			// Token: 0x04008E9A RID: 36506
			NotInstalled,
			// Token: 0x04008E9B RID: 36507
			Disabled,
			// Token: 0x04008E9C RID: 36508
			Enabled,
			// Token: 0x04008E9D RID: 36509
			ShowHelp
		}
	}
}
