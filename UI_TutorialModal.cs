using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001948 RID: 6472
	public class UI_TutorialModal : UI_Window
	{
		// Token: 0x04008E76 RID: 36470
		[SerializeField]
		private RustButton _acceptButton;

		// Token: 0x04008E77 RID: 36471
		[SerializeField]
		private List<RustButton> _declineButtons;

		// Token: 0x04008E78 RID: 36472
		[SerializeField]
		private VideoPlayer _videoPlayer;
	}
}
