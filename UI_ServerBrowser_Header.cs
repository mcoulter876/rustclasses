using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001938 RID: 6456
	public class UI_ServerBrowser_Header : MonoBehaviour
	{
		// Token: 0x04008E04 RID: 36356
		[Header("References")]
		[SerializeField]
		private FlexTransition _ascendingTransition;

		// Token: 0x04008E05 RID: 36357
		[SerializeField]
		private FlexTransition _descendingTransition;

		// Token: 0x02001939 RID: 6457
		public enum HeaderState
		{
			// Token: 0x04008E07 RID: 36359
			None,
			// Token: 0x04008E08 RID: 36360
			Ascending,
			// Token: 0x04008E09 RID: 36361
			Descending
		}
	}
}
