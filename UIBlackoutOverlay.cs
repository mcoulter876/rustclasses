using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001205 RID: 4613
public class UIBlackoutOverlay : MonoBehaviour
{
	// Token: 0x040066B9 RID: 26297
	public CanvasGroup group;

	// Token: 0x040066BA RID: 26298
	public static Dictionary<global::UIBlackoutOverlay.blackoutType, global::UIBlackoutOverlay> instances;

	// Token: 0x040066BB RID: 26299
	public global::UIBlackoutOverlay.blackoutType overlayType = global::UIBlackoutOverlay.blackoutType.NONE;

	// Token: 0x040066BC RID: 26300
	public bool overrideCanvasScaling;

	// Token: 0x040066BD RID: 26301
	public float referenceScale = 1f;

	// Token: 0x02001206 RID: 4614
	public enum blackoutType
	{
		// Token: 0x040066BF RID: 26303
		FULLBLACK,
		// Token: 0x040066C0 RID: 26304
		BINOCULAR,
		// Token: 0x040066C1 RID: 26305
		SCOPE,
		// Token: 0x040066C2 RID: 26306
		HELMETSLIT,
		// Token: 0x040066C3 RID: 26307
		SNORKELGOGGLE,
		// Token: 0x040066C4 RID: 26308
		NVG,
		// Token: 0x040066C5 RID: 26309
		FULLWHITE,
		// Token: 0x040066C6 RID: 26310
		SUNGLASSES,
		// Token: 0x040066C7 RID: 26311
		PRISONERHOOD,
		// Token: 0x040066C8 RID: 26312
		DEATH,
		// Token: 0x040066C9 RID: 26313
		OBSCUREVISION,
		// Token: 0x040066CA RID: 26314
		NONE = 64
	}
}
