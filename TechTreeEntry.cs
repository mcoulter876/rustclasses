using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001095 RID: 4245
public class TechTreeEntry : global::TechTreeWidget
{
	// Token: 0x04005E35 RID: 24117
	public RawImage icon;

	// Token: 0x04005E36 RID: 24118
	public GameObject ableToUnlockBackground;

	// Token: 0x04005E37 RID: 24119
	public GameObject unlockedBackground;

	// Token: 0x04005E38 RID: 24120
	public GameObject lockedBackground;

	// Token: 0x04005E39 RID: 24121
	public GameObject lockOverlay;

	// Token: 0x04005E3A RID: 24122
	public GameObject selectedBackground;

	// Token: 0x04005E3B RID: 24123
	public Image radialUnlock;

	// Token: 0x04005E3C RID: 24124
	public float holdTime = 1f;
}
