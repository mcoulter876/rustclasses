using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020011C8 RID: 4552
[ExecuteInEditMode]
public class PieMenu : UIBehaviour
{
	// Token: 0x1700086E RID: 2158
	// (get) Token: 0x06006D28 RID: 27944 RVA: 0x0027128C File Offset: 0x0026F48C
	// (set) Token: 0x06006D29 RID: 27945 RVA: 0x00271294 File Offset: 0x0026F494
	public bool IsOpen { get; private set; }

	// Token: 0x04006587 RID: 25991
	private const float AIMDELTA_MAGNITUDE = 32f;

	// Token: 0x04006588 RID: 25992
	private const float AIMDELTA_MAGNITUDE_SQR = 1024f;

	// Token: 0x04006589 RID: 25993
	public static global::PieMenu Instance;

	// Token: 0x0400658A RID: 25994
	public Image middleBox;

	// Token: 0x0400658B RID: 25995
	public global::PieShape pieBackgroundBlur;

	// Token: 0x0400658C RID: 25996
	public global::PieShape pieBackground;

	// Token: 0x0400658D RID: 25997
	public global::PieShape pieSelection;

	// Token: 0x0400658E RID: 25998
	public GameObject pieOptionPrefab;

	// Token: 0x0400658F RID: 25999
	public GameObject optionsCanvas;

	// Token: 0x04006590 RID: 26000
	public global::PieMenu.MenuOption[] options;

	// Token: 0x04006591 RID: 26001
	public GameObject scaleTarget;

	// Token: 0x04006592 RID: 26002
	public GameObject arrowLeft;

	// Token: 0x04006593 RID: 26003
	public GameObject arrowRight;

	// Token: 0x04006594 RID: 26004
	public float sliceGaps = 10f;

	// Token: 0x04006595 RID: 26005
	[Range(0f, 1f)]
	public float outerSize = 1f;

	// Token: 0x04006596 RID: 26006
	[Range(0f, 1f)]
	public float innerSize = 0.5f;

	// Token: 0x04006597 RID: 26007
	[Range(0f, 1f)]
	public float iconSize = 0.8f;

	// Token: 0x04006598 RID: 26008
	[Range(0f, 360f)]
	public float startRadius;

	// Token: 0x04006599 RID: 26009
	[Range(0f, 360f)]
	public float radiusSize = 360f;

	// Token: 0x0400659A RID: 26010
	public Image middleImage;

	// Token: 0x0400659B RID: 26011
	public RustText middleTitle;

	// Token: 0x0400659C RID: 26012
	public RustText middleDesc;

	// Token: 0x0400659D RID: 26013
	public RustText middleRequired;

	// Token: 0x0400659E RID: 26014
	public Color colorIconActive;

	// Token: 0x0400659F RID: 26015
	public Color colorIconHovered;

	// Token: 0x040065A0 RID: 26016
	public Color colorIconDisabled;

	// Token: 0x040065A1 RID: 26017
	public Color colorBackgroundDisabled;

	// Token: 0x040065A2 RID: 26018
	public global::SoundDefinition clipOpen;

	// Token: 0x040065A3 RID: 26019
	public global::SoundDefinition clipCancel;

	// Token: 0x040065A4 RID: 26020
	public global::SoundDefinition clipChanged;

	// Token: 0x040065A5 RID: 26021
	public global::SoundDefinition clipSelected;

	// Token: 0x040065A6 RID: 26022
	public global::PieMenu.MenuOption defaultOption;

	// Token: 0x040065A8 RID: 26024
	public Material IconMaterial;

	// Token: 0x020011C9 RID: 4553
	[Serializable]
	public class MenuOption
	{
		// Token: 0x040065A9 RID: 26025
		public Translate.Phrase name;

		// Token: 0x040065AA RID: 26026
		public Translate.Phrase desc;

		// Token: 0x040065AB RID: 26027
		public string requirements;

		// Token: 0x040065AC RID: 26028
		public Sprite sprite;

		// Token: 0x040065AD RID: 26029
		public bool disabled;

		// Token: 0x040065AE RID: 26030
		public int order;

		// Token: 0x040065AF RID: 26031
		public global::PieMenu.MenuOption.ColorMode? overrideColorMode;

		// Token: 0x040065B0 RID: 26032
		public bool showOverlay;

		// Token: 0x040065B1 RID: 26033
		public float time;

		// Token: 0x040065B2 RID: 26034
		public global::BasePlayer.PingType? showTutorialHighlight;

		// Token: 0x040065B3 RID: 26035
		public float sizeRatio = 1f;

		// Token: 0x040065B4 RID: 26036
		public float iconScale = 1f;

		// Token: 0x040065B5 RID: 26037
		[NonSerialized]
		public Action<global::BasePlayer> action;

		// Token: 0x040065B6 RID: 26038
		[NonSerialized]
		public Action<global::BasePlayer> actionDisabled;

		// Token: 0x040065B7 RID: 26039
		[NonSerialized]
		public Action<global::BasePlayer> actionPrev;

		// Token: 0x040065B8 RID: 26040
		[NonSerialized]
		public Action<global::BasePlayer> actionNext;

		// Token: 0x040065B9 RID: 26041
		[NonSerialized]
		public global::PieOption option;

		// Token: 0x040065BA RID: 26042
		[NonSerialized]
		public bool selected;

		// Token: 0x040065BB RID: 26043
		[NonSerialized]
		public bool allowMerge;

		// Token: 0x020011CA RID: 4554
		public struct ColorMode
		{
			// Token: 0x040065BC RID: 26044
			public global::PieMenu.MenuOption.ColorMode.PieMenuSpriteColorOption Mode;

			// Token: 0x040065BD RID: 26045
			public Color CustomColor;

			// Token: 0x020011CB RID: 4555
			public enum PieMenuSpriteColorOption
			{
				// Token: 0x040065BF RID: 26047
				CustomColor,
				// Token: 0x040065C0 RID: 26048
				SpriteColor
			}
		}
	}
}
