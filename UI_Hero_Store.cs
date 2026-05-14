using System;
using System.Collections.Generic;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200192F RID: 6447
	public class UI_Hero_Store : UI_Hero_InfoBox
	{
		// Token: 0x04008DCB RID: 36299
		[Header("Hero Store")]
		[SerializeField]
		private VideoPlayer _video;

		// Token: 0x04008DCC RID: 36300
		[SerializeField]
		private GameObject _titleContainer;

		// Token: 0x04008DCD RID: 36301
		[SerializeField]
		private FlexTransition _loadingFlex;

		// Token: 0x04008DCE RID: 36302
		[SerializeField]
		private CanvasGroup _loadingGroup;

		// Token: 0x04008DCF RID: 36303
		[SerializeField]
		private RawImage _videoImage;

		// Token: 0x04008DD0 RID: 36304
		[SerializeField]
		private List<Image> _progressBars;

		// Token: 0x04008DD1 RID: 36305
		[SerializeField]
		private List<Image> _progressBarHolders;

		// Token: 0x04008DD2 RID: 36306
		[SerializeField]
		[Header("On Hover Animation")]
		private CanvasGroup _menuBlurGroup;

		// Token: 0x04008DD3 RID: 36307
		[SerializeField]
		private GameObject _expandButton;

		// Token: 0x04008DD4 RID: 36308
		[SerializeField]
		private GameObject _viewInStoreButton;
	}
}
