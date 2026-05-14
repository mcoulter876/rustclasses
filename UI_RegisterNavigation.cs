using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001928 RID: 6440
	public class UI_RegisterNavigation : MonoBehaviour
	{
		// Token: 0x060093F0 RID: 37872 RVA: 0x003498E4 File Offset: 0x00347AE4
		public void Setup()
		{
			if (this.NavigationEntry == null)
			{
				return;
			}
			this.SetupEntry();
		}

		// Token: 0x060093F1 RID: 37873 RVA: 0x003498F8 File Offset: 0x00347AF8
		private void SetupEntry()
		{
			if (this.NavigationEntry.Reference == null)
			{
				return;
			}
			UI_Page page;
			if (this.NavigationEntry.Reference.TryGetComponent<UI_Page>(out page))
			{
				this.NavigationEntry.Page = page;
			}
		}

		// Token: 0x04008DB0 RID: 36272
		public UI_NavigationEntry NavigationEntry;
	}
}
