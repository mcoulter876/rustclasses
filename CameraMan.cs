using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200062E RID: 1582
public class CameraMan : SingletonComponent<global::CameraMan>
{
	// Token: 0x04002D20 RID: 11552
	public static string DefaultSaveName = string.Empty;

	// Token: 0x04002D21 RID: 11553
	public const string SavePositionExtension = ".cam";

	// Token: 0x04002D22 RID: 11554
	public const string SavePositionDirectory = "camsaves";

	// Token: 0x04002D23 RID: 11555
	public bool OnlyControlWhenCursorHidden = true;

	// Token: 0x04002D24 RID: 11556
	public bool NeedBothMouseButtonsToZoom;

	// Token: 0x04002D25 RID: 11557
	public float LookSensitivity = 1f;

	// Token: 0x04002D26 RID: 11558
	public float MoveSpeed = 1f;

	// Token: 0x04002D27 RID: 11559
	public static float GuideAspect = 4f;

	// Token: 0x04002D28 RID: 11560
	public static float GuideRatio = 3f;

	// Token: 0x04002D29 RID: 11561
	public Canvas canvas;

	// Token: 0x04002D2A RID: 11562
	public Graphic[] guides;
}
