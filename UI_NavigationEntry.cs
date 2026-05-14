using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001926 RID: 6438
	[Serializable]
	public class UI_NavigationEntry
	{
		// Token: 0x060093EB RID: 37867 RVA: 0x0034985C File Offset: 0x00347A5C
		public void Hide()
		{
			if (!this.CheckReference())
			{
				return;
			}
			if (this.Page != null)
			{
				this.Page.Close();
			}
		}

		// Token: 0x060093EC RID: 37868 RVA: 0x00349880 File Offset: 0x00347A80
		public void Show()
		{
			if (!this.CheckReference())
			{
				return;
			}
			if (this.Page != null)
			{
				this.Page.Open();
			}
		}

		// Token: 0x060093ED RID: 37869 RVA: 0x003498A4 File Offset: 0x00347AA4
		private bool CheckReference()
		{
			if (this.Reference == null)
			{
				Debug.LogError("Navigation Entry '" + this.Path + "' doesn't have a valid reference.");
				return false;
			}
			return true;
		}

		// Token: 0x04008DAD RID: 36269
		public string Path;

		// Token: 0x04008DAE RID: 36270
		public GameObject Reference;

		// Token: 0x04008DAF RID: 36271
		[NonSerialized]
		public UI_Page Page;
	}
}
