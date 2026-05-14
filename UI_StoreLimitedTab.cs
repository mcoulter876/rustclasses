using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001980 RID: 6528
	public class UI_StoreLimitedTab : UI_StoreTabBase
	{
		// Token: 0x04008FB7 RID: 36791
		[Space]
		[SerializeField]
		private UI_StoreItemGrid itemGrid;

		// Token: 0x04008FB8 RID: 36792
		[SerializeField]
		private UI_StoreCountdown countdown;

		// Token: 0x04008FB9 RID: 36793
		[SerializeField]
		private Scrollbar scrollbar;

		// Token: 0x04008FBA RID: 36794
		[SerializeField]
		private ScrollRect scrollRect;
	}
}
