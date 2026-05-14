using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193E RID: 6462
	public class UI_ServerEntry : MonoBehaviour
	{
		// Token: 0x04008E18 RID: 36376
		[Header("References")]
		[SerializeField]
		private RustButton _button;

		// Token: 0x04008E19 RID: 36377
		[SerializeField]
		private RustText _serverNameText;

		// Token: 0x04008E1A RID: 36378
		[SerializeField]
		private RustText _modeText;

		// Token: 0x04008E1B RID: 36379
		[SerializeField]
		private RustText _playerCurrentText;

		// Token: 0x04008E1C RID: 36380
		[SerializeField]
		private RustText _playerMaxText;

		// Token: 0x04008E1D RID: 36381
		[SerializeField]
		private RustText _pingText;

		// Token: 0x04008E1E RID: 36382
		[SerializeField]
		private RustText _mapTypeText;

		// Token: 0x04008E1F RID: 36383
		[SerializeField]
		private global::ServerBrowserTagList _tagController;

		// Token: 0x04008E20 RID: 36384
		[SerializeField]
		private GameObject _favouritingParticlesPrefab;

		// Token: 0x04008E21 RID: 36385
		[SerializeField]
		[Header("References - Last Played")]
		private RustText _lastPlayedText;

		// Token: 0x04008E22 RID: 36386
		[SerializeField]
		private GameObject _lastPlayedObject;

		// Token: 0x04008E23 RID: 36387
		[Header("References - Friends")]
		[SerializeField]
		private RustText _friendsText;

		// Token: 0x04008E24 RID: 36388
		[SerializeField]
		private GameObject _friendsObject;

		// Token: 0x04008E25 RID: 36389
		[SerializeField]
		private global::Tooltip _friendsTooltip;

		// Token: 0x04008E26 RID: 36390
		[Header("References - Queue")]
		[SerializeField]
		private RustText _queueText;

		// Token: 0x04008E27 RID: 36391
		[SerializeField]
		private GameObject _queueObject;

		// Token: 0x04008E28 RID: 36392
		[Header("References - Favourites")]
		[SerializeField]
		private RustButton _favouritesButton;

		// Token: 0x04008E29 RID: 36393
		[SerializeField]
		private FlexTransition _favouritesTransition;

		// Token: 0x04008E2A RID: 36394
		[SerializeField]
		private RectTransform _favouritesSpawnPoint;

		// Token: 0x04008E2B RID: 36395
		[Header("References - Styles")]
		[SerializeField]
		private StyleAsset _evenStyle;

		// Token: 0x04008E2C RID: 36396
		[SerializeField]
		private StyleAsset _oddStyle;

		// Token: 0x04008E2D RID: 36397
		[SerializeField]
		private StyleAsset _favouriteStyle;

		// Token: 0x04008E2E RID: 36398
		[Header("Other")]
		[SerializeField]
		private bool _joinOnClick;

		// Token: 0x04008E2F RID: 36399
		public static Translate.Phrase LastJoinedPhrase = new global::TokenisedPhrase("serverentry.lastplayed.ago", "{0} ago");

		// Token: 0x04008E30 RID: 36400
		public static Translate.Phrase FriendsPhrase = new global::TokenisedPhrase("serverentry.friends", "{0} friends");
	}
}
