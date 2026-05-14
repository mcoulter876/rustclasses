using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001975 RID: 6517
	public class UI_SettingsTabButton : MonoBehaviour
	{
		// Token: 0x06009457 RID: 37975 RVA: 0x0034A2DC File Offset: 0x003484DC
		public void SetSearchResult(int matchCount)
		{
			this.canvasGroup.alpha = ((matchCount != 0) ? 1f : 0.3f);
			this.searchResult.SetActive(matchCount != 0);
			if (matchCount != 0)
			{
				this.searchResultCountText.SetText(matchCount.ToString());
			}
		}

		// Token: 0x06009458 RID: 37976 RVA: 0x0034A31C File Offset: 0x0034851C
		public void CancelSearch()
		{
			this.canvasGroup.alpha = 1f;
			this.searchResult.SetActive(false);
		}

		// Token: 0x04008F92 RID: 36754
		public RustButton button;

		// Token: 0x04008F93 RID: 36755
		public CanvasGroup canvasGroup;

		// Token: 0x04008F94 RID: 36756
		public GameObject searchResult;

		// Token: 0x04008F95 RID: 36757
		public RustText searchResultCountText;
	}
}
