using System;
using Facepunch.Flexbox;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001081 RID: 4225
public class ChangeSignText : global::UIDialog
{
	// Token: 0x04005DA9 RID: 23977
	public Action<int, Texture2D> onUpdateTexture;

	// Token: 0x04005DAA RID: 23978
	public Action onClose;

	// Token: 0x04005DAB RID: 23979
	public GameObject objectContainer;

	// Token: 0x04005DAC RID: 23980
	public Transform panTransform;

	// Token: 0x04005DAD RID: 23981
	public Transform rotateTransform;

	// Token: 0x04005DAE RID: 23982
	public GameObject currentFrameSection;

	// Token: 0x04005DAF RID: 23983
	public GameObject[] frameOptions;

	// Token: 0x04005DB0 RID: 23984
	public Canvas canvas;

	// Token: 0x04005DB1 RID: 23985
	public RectTransform rightPanelRect;

	// Token: 0x04005DB2 RID: 23986
	public Camera cameraPreview;

	// Token: 0x04005DB3 RID: 23987
	public Camera camera3D;

	// Token: 0x04005DB4 RID: 23988
	public Light previewLight;

	// Token: 0x04005DB5 RID: 23989
	public Vector3 homeRotation;

	// Token: 0x04005DB6 RID: 23990
	public RectTransform toolsContainer;

	// Token: 0x04005DB7 RID: 23991
	public RectTransform brushesContainer;

	// Token: 0x04005DB8 RID: 23992
	public RustSlider brushSizeSlider;

	// Token: 0x04005DB9 RID: 23993
	public RustSlider brushSpacingSlider;

	// Token: 0x04005DBA RID: 23994
	public RustSlider brushOpacitySlider;

	// Token: 0x04005DBB RID: 23995
	public GameObject chatToggleButton;

	// Token: 0x04005DBC RID: 23996
	public Toggle autoSaveToggle;

	// Token: 0x04005DBD RID: 23997
	public RustButton easelButton;

	// Token: 0x04005DBE RID: 23998
	public RustButton hideObjectButton;

	// Token: 0x04005DBF RID: 23999
	[Header("Layout")]
	public FlexElement rootElement;

	// Token: 0x04005DC0 RID: 24000
	public FlexElement bodyElement;

	// Token: 0x04005DC1 RID: 24001
	public FlexElement controlsElement;

	// Token: 0x04005DC2 RID: 24002
	public FlexElement floatElement;
}
