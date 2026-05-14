using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200192C RID: 6444
	public class UI_PatchInfo : FacepunchBehaviour
	{
		// Token: 0x04008DC1 RID: 36289
		[SerializeField]
		private RustText _title;

		// Token: 0x04008DC2 RID: 36290
		[SerializeField]
		private RustText _description;

		// Token: 0x04008DC3 RID: 36291
		[SerializeField]
		private RustText _date;

		// Token: 0x04008DC4 RID: 36292
		[SerializeField]
		private RustButton _readMoreButton;

		// Token: 0x04008DC5 RID: 36293
		[SerializeField]
		private RustButton _changelogButton;

		// Token: 0x04008DC6 RID: 36294
		[SerializeField]
		private GameObject _devlogTag;
	}
}
