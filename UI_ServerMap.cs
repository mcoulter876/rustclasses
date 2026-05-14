using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001947 RID: 6471
	public class UI_ServerMap : UI_Window
	{
		// Token: 0x04008E73 RID: 36467
		[Header("References")]
		[SerializeField]
		private HttpImage _httpImage;

		// Token: 0x04008E74 RID: 36468
		[SerializeField]
		private GameObject _loadingObject;

		// Token: 0x04008E75 RID: 36469
		[SerializeField]
		private RustButton _gridButton;
	}
}
