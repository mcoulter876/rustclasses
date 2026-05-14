using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001934 RID: 6452
	public class UI_Notifications : UI_Window
	{
		// Token: 0x04008DEB RID: 36331
		[SerializeField]
		[Header("Prefab & Container")]
		private GameObject _entryPrefab;

		// Token: 0x04008DEC RID: 36332
		[SerializeField]
		private RectTransform _contentRoot;

		// Token: 0x04008DED RID: 36333
		[SerializeField]
		private GameObject _noNotifications;

		// Token: 0x04008DEE RID: 36334
		[SerializeField]
		private GameObject _circle;

		// Token: 0x04008DEF RID: 36335
		[SerializeField]
		private StyleAsset _regularStyle;

		// Token: 0x04008DF0 RID: 36336
		[SerializeField]
		private StyleAsset _seenStyle;
	}
}
