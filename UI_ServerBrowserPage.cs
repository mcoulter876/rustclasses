using System;
using System.Collections.Generic;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001937 RID: 6455
	public class UI_ServerBrowserPage : UI_Page
	{
		// Token: 0x04008DF7 RID: 36343
		[SerializeField]
		private UI_ServerBrowser_RefreshButton _refreshButton;

		// Token: 0x04008DF8 RID: 36344
		[SerializeField]
		private UI_ConnectModal _connectModal;

		// Token: 0x04008DF9 RID: 36345
		[SerializeField]
		private UI_Window _shockbyteWindow;

		// Token: 0x04008DFA RID: 36346
		[Header("Categories")]
		[SerializeField]
		private List<ServerBrowserCategoryData> _categories;

		// Token: 0x04008DFB RID: 36347
		[Header("Headers")]
		[SerializeField]
		private List<ServerBrowserHeader> _headers;

		// Token: 0x04008DFC RID: 36348
		[Header("Filters")]
		[SerializeField]
		private RustButton _showEmptyToggle;

		// Token: 0x04008DFD RID: 36349
		[SerializeField]
		private RustButton _showFullToggle;

		// Token: 0x04008DFE RID: 36350
		[SerializeField]
		private RustButton _prioritisePremiumToggle;

		// Token: 0x04008DFF RID: 36351
		[SerializeField]
		private RustButton _useCacheToggle;

		// Token: 0x04008E00 RID: 36352
		[SerializeField]
		private RustInput _searchInput;

		// Token: 0x04008E01 RID: 36353
		[Header("No Results")]
		[SerializeField]
		private UI_ServerBrowser_NoResults_Controller _noResultsController;

		// Token: 0x04008E02 RID: 36354
		[Header("Other")]
		[SerializeField]
		private FlexTransition _favouritesButtonAnimation;

		// Token: 0x04008E03 RID: 36355
		[SerializeField]
		private GameObject _loadingSpinner;
	}
}
