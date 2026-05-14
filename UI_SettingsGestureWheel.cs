using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200195D RID: 6493
	public class UI_SettingsGestureWheel : MonoBehaviour
	{
		// Token: 0x04008F04 RID: 36612
		[SerializeField]
		private RustText wheelHeaderText;

		// Token: 0x04008F05 RID: 36613
		[SerializeField]
		private RustButton leftArrowButton;

		// Token: 0x04008F06 RID: 36614
		[SerializeField]
		private RustButton rightArrowButton;

		// Token: 0x04008F07 RID: 36615
		[Space]
		[SerializeField]
		private UI_SettingsGestureWidget[] gestureWidgets;

		// Token: 0x04008F08 RID: 36616
		[SerializeField]
		private RustText gestureTitleText;

		// Token: 0x04008F09 RID: 36617
		[SerializeField]
		private RustText gestureDescriptionText;

		// Token: 0x04008F0A RID: 36618
		[SerializeField]
		private Image gestureIcon;

		// Token: 0x04008F0B RID: 36619
		[Space]
		[SerializeField]
		private RectTransform wheelCenter;

		// Token: 0x04008F0C RID: 36620
		[SerializeField]
		private float radius = 100f;

		// Token: 0x04008F0D RID: 36621
		[SerializeField]
		private float initialAngleOffset;

		// Token: 0x04008F0E RID: 36622
		[SerializeField]
		[Space]
		private UI_SettingsGestureButton gestureButtonPrefab;

		// Token: 0x04008F0F RID: 36623
		[SerializeField]
		[Space]
		private RectTransform ownedButtonsParent;

		// Token: 0x04008F10 RID: 36624
		[SerializeField]
		private RectTransform lockedPacksParent;

		// Token: 0x04008F11 RID: 36625
		[SerializeField]
		private UI_SettingsGesturePack packPrefab;

		// Token: 0x04008F12 RID: 36626
		[Space]
		[SerializeField]
		public RectTransform dragAndDropCanvas;

		// Token: 0x04008F13 RID: 36627
		[SerializeField]
		private CanvasGroup assignOverlay;

		// Token: 0x04008F14 RID: 36628
		[SerializeField]
		private Canvas buttonListCanvas;

		// Token: 0x04008F15 RID: 36629
		[Space]
		[SerializeField]
		private GameObject hoveredGestureTexts;

		// Token: 0x04008F16 RID: 36630
		[SerializeField]
		private GameObject emptyWheelTexts;
	}
}
