using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200049B RID: 1179
public class HomingLauncherUIDialog : global::UIDialog
{
	// Token: 0x040025BF RID: 9663
	[Header("Homing Launcher")]
	[SerializeField]
	private Canvas canvas;

	// Token: 0x040025C0 RID: 9664
	[SerializeField]
	private GameObject mainUI;

	// Token: 0x040025C1 RID: 9665
	[SerializeField]
	private GameObject scopeCircle;

	// Token: 0x040025C2 RID: 9666
	[SerializeField]
	private RawImage blackScreen;

	// Token: 0x040025C3 RID: 9667
	[SerializeField]
	private AnimationCurve fadeEffectCurve;

	// Token: 0x040025C4 RID: 9668
	[SerializeField]
	private float visualSwapTime = 0.5f;

	// Token: 0x040025C5 RID: 9669
	[SerializeField]
	private Image lockPercentImage;

	// Token: 0x040025C6 RID: 9670
	[SerializeField]
	private Image trackingImage;

	// Token: 0x040025C7 RID: 9671
	[SerializeField]
	private GameObject armedObj;

	// Token: 0x040025C8 RID: 9672
	[SerializeField]
	private GameObject lockedObj;

	// Token: 0x040025C9 RID: 9673
	[SerializeField]
	private GameObject noAmmoObj;
}
