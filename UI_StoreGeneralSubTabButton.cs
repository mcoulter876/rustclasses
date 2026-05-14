using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001979 RID: 6521
	public class UI_StoreGeneralSubTabButton : global::BaseMonoBehaviour
	{
		// Token: 0x04008FA7 RID: 36775
		[SerializeField]
		private FlexTransition transition;

		// Token: 0x04008FA8 RID: 36776
		[SerializeField]
		[Space]
		private FlexElement flexElement;

		// Token: 0x04008FA9 RID: 36777
		[SerializeField]
		private FlexElement textParent;

		// Token: 0x04008FAA RID: 36778
		[SerializeField]
		private RustText text;
	}
}
