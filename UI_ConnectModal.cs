using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001943 RID: 6467
	public class UI_ConnectModal : UI_Window
	{
		// Token: 0x04008E47 RID: 36423
		[SerializeField]
		[Header("References")]
		private RustText _title;

		// Token: 0x04008E48 RID: 36424
		[SerializeField]
		private RustText _description;

		// Token: 0x04008E49 RID: 36425
		[SerializeField]
		private HttpImage _headerImage;

		// Token: 0x04008E4A RID: 36426
		[SerializeField]
		private GameObject _headerImageLoading;

		// Token: 0x04008E4B RID: 36427
		[SerializeField]
		private global::ServerBrowserTagList _tagController;

		// Token: 0x04008E4C RID: 36428
		[SerializeField]
		private RustText _mapTypeText;

		// Token: 0x04008E4D RID: 36429
		[SerializeField]
		private RustButton _websiteButton;

		// Token: 0x04008E4E RID: 36430
		[SerializeField]
		private global::Tooltip _websiteTooltip;

		// Token: 0x04008E4F RID: 36431
		[SerializeField]
		private GameObject _descriptionLoading;

		// Token: 0x04008E50 RID: 36432
		[SerializeField]
		private GameObject _connectToServerButton;

		// Token: 0x04008E51 RID: 36433
		[SerializeField]
		private GameObject _needsPremiumButton;

		// Token: 0x04008E52 RID: 36434
		[SerializeField]
		private GameObject _mapButton;

		// Token: 0x04008E53 RID: 36435
		[SerializeField]
		private UI_ServerMap _map;

		// Token: 0x04008E54 RID: 36436
		[Header("References - Friends")]
		[SerializeField]
		private RustText _friendsText;

		// Token: 0x04008E55 RID: 36437
		[SerializeField]
		private GameObject _friendsObject;

		// Token: 0x04008E56 RID: 36438
		[SerializeField]
		private global::Tooltip _friendsTooltip;

		// Token: 0x04008E57 RID: 36439
		[SerializeField]
		[Header("Info Box References")]
		private RustText _playerCount;

		// Token: 0x04008E58 RID: 36440
		[SerializeField]
		private GameObject _queuedPlayersObject;

		// Token: 0x04008E59 RID: 36441
		[SerializeField]
		private RustText _queuedPlayersCount;

		// Token: 0x04008E5A RID: 36442
		[SerializeField]
		private GameObject _lastPlayedObject;

		// Token: 0x04008E5B RID: 36443
		[SerializeField]
		private RustText _lastPlayedText;

		// Token: 0x04008E5C RID: 36444
		[SerializeField]
		private GameObject _wipedObject;

		// Token: 0x04008E5D RID: 36445
		[SerializeField]
		private RustText _wipedText;

		// Token: 0x04008E5E RID: 36446
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x04008E5F RID: 36447
		[SerializeField]
		private RectMask2D _scrollMask;

		// Token: 0x04008E60 RID: 36448
		public static Translate.Phrase lastPlayedPhrase = new Translate.Phrase("connection.modal.lastplayed.ago", "{0} ago");

		// Token: 0x04008E61 RID: 36449
		public static Translate.Phrase serverAgePhrase = new Translate.Phrase("connection.modal.serverage.old", "{0} old");

		// Token: 0x04008E62 RID: 36450
		public static Translate.Phrase loadingError = new Translate.Phrase("connection.modal.error", "Error loading server");
	}
}
