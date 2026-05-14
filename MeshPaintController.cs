using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000665 RID: 1637
public class MeshPaintController : MonoBehaviour, IClientComponent
{
	// Token: 0x04002DE4 RID: 11748
	public Camera pickerCamera;

	// Token: 0x04002DE5 RID: 11749
	public global::MeshPaintController.Tool currentTool;

	// Token: 0x04002DE6 RID: 11750
	public Texture2D brushTexture;

	// Token: 0x04002DE7 RID: 11751
	public Vector2 brushScale = new Vector2(8f, 8f);

	// Token: 0x04002DE8 RID: 11752
	public Color brushColor = Color.white;

	// Token: 0x04002DE9 RID: 11753
	public float brushSpacing = 2f;

	// Token: 0x04002DEA RID: 11754
	public float brushSpacingFactor = 0.25f;

	// Token: 0x04002DEB RID: 11755
	public RawImage brushImage;

	// Token: 0x04002DEC RID: 11756
	public float brushPreviewScaleMultiplier = 1f;

	// Token: 0x04002DED RID: 11757
	public Texture2D stampTexture;

	// Token: 0x04002DEE RID: 11758
	public global::MeshPaintController.RotateMode brushRotation;

	// Token: 0x04002DEF RID: 11759
	public bool applyDefaults;

	// Token: 0x04002DF0 RID: 11760
	public Texture2D defaltBrushTexture;

	// Token: 0x04002DF1 RID: 11761
	public float defaultBrushSize = 16f;

	// Token: 0x04002DF2 RID: 11762
	public Color defaultBrushColor = Color.black;

	// Token: 0x04002DF3 RID: 11763
	public float defaultBrushAlpha = 0.5f;

	// Token: 0x04002DF4 RID: 11764
	public float maxBrushScale = 32f;

	// Token: 0x04002DF5 RID: 11765
	[Tooltip("When auto-saving is enabled, this is the interval in seconds between saves.")]
	public float autoSaveInterval = 30f;

	// Token: 0x04002DF6 RID: 11766
	public RustButton UndoButton;

	// Token: 0x04002DF7 RID: 11767
	public RustButton RedoButton;

	// Token: 0x04002DF8 RID: 11768
	public GameObject BackgroundBlocker;

	// Token: 0x04002DF9 RID: 11769
	public FlexibleColorPicker ColourPicker;

	// Token: 0x04002DFA RID: 11770
	private Vector3 lastPosition;

	// Token: 0x02000666 RID: 1638
	public enum Tool
	{
		// Token: 0x04002DFC RID: 11772
		Brush,
		// Token: 0x04002DFD RID: 11773
		Eraser,
		// Token: 0x04002DFE RID: 11774
		ColorPicker
	}

	// Token: 0x02000667 RID: 1639
	public enum RotateMode
	{
		// Token: 0x04002E00 RID: 11776
		None,
		// Token: 0x04002E01 RID: 11777
		Movement,
		// Token: 0x04002E02 RID: 11778
		Random
	}
}
