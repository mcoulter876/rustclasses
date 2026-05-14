using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200195A RID: 6490
	public class UI_SettingsGestureButton : UI_SettingsGestureDraggable
	{
		// Token: 0x04008EF2 RID: 36594
		[SerializeField]
		private StyleAsset unlockedStyle;

		// Token: 0x04008EF3 RID: 36595
		[SerializeField]
		private StyleAsset lockedStyle;

		// Token: 0x04008EF4 RID: 36596
		[Space]
		[SerializeField]
		private GameObject boundLine;

		// Token: 0x04008EF5 RID: 36597
		[SerializeField]
		private GameObject dragIcon;

		// Token: 0x04008EF6 RID: 36598
		[SerializeField]
		private Image gestureIcon;

		// Token: 0x04008EF7 RID: 36599
		[SerializeField]
		private RustText gestureNameText;

		// Token: 0x04008EF8 RID: 36600
		[Space]
		[SerializeField]
		private RectTransform videoPreview;

		// Token: 0x04008EF9 RID: 36601
		[SerializeField]
		private VideoPlayer videoPlayer;

		// Token: 0x04008EFA RID: 36602
		[SerializeField]
		private RawImage videoRawTexture;

		// Token: 0x04008EFB RID: 36603
		[Space]
		[SerializeField]
		private GameObject deleteButton;
	}
}
