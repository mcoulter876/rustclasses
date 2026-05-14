using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001059 RID: 4185
public class Crosshair : global::BaseMonoBehaviour
{
	// Token: 0x04005C72 RID: 23666
	public static bool Enabled = true;

	// Token: 0x04005C73 RID: 23667
	public Image Image;

	// Token: 0x04005C74 RID: 23668
	public bool IsSettingsPreview;

	// Token: 0x04005C75 RID: 23669
	public Canvas reticleCanvas;

	// Token: 0x04005C76 RID: 23670
	public RectTransform reticleTransform;

	// Token: 0x04005C77 RID: 23671
	public CanvasGroup reticleAlpha;

	// Token: 0x04005C78 RID: 23672
	public Image imageCenter;

	// Token: 0x04005C79 RID: 23673
	public Image imageCenterOutline;

	// Token: 0x04005C7A RID: 23674
	public Image imageTop;

	// Token: 0x04005C7B RID: 23675
	public Image imageBottom;

	// Token: 0x04005C7C RID: 23676
	public Image imageLeft;

	// Token: 0x04005C7D RID: 23677
	public Image imageRight;

	// Token: 0x04005C7E RID: 23678
	public Outline[] outlineComponents;

	// Token: 0x04005C7F RID: 23679
	public RectTransform hitNotifyMarker;

	// Token: 0x04005C80 RID: 23680
	public CanvasGroup hitNotifyAlpha;

	// Token: 0x04005C81 RID: 23681
	public static global::Crosshair instance;

	// Token: 0x04005C82 RID: 23682
	public static float lastHitTime = 0f;

	// Token: 0x04005C83 RID: 23683
	public float crosshairAlpha = 1f;

	// Token: 0x04005C84 RID: 23684
	public float aimconeMultiplier = 3f;

	// Token: 0x04005C85 RID: 23685
	public float aimconeLerpSpeed = 15f;

	// Token: 0x04005C86 RID: 23686
	public global::GameObjectRef pointsSplashEffect;
}
