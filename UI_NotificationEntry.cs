using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001931 RID: 6449
	public class UI_NotificationEntry : MonoBehaviour
	{
		// Token: 0x04008DD7 RID: 36311
		[Header("Icons")]
		[SerializeField]
		private RustIcon _basicIcon;

		// Token: 0x04008DD8 RID: 36312
		[SerializeField]
		private RustIcon _standardIcon;

		// Token: 0x04008DD9 RID: 36313
		[SerializeField]
		private RustIcon _banIcon;

		// Token: 0x04008DDA RID: 36314
		[SerializeField]
		private RustIcon _warningIcon;

		// Token: 0x04008DDB RID: 36315
		[Header("UI Elements")]
		[SerializeField]
		private GameObject _linkIcon;

		// Token: 0x04008DDC RID: 36316
		[SerializeField]
		private RustButton _linkButton;

		// Token: 0x04008DDD RID: 36317
		[SerializeField]
		private RustText _notificationText;
	}
}
