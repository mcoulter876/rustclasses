using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010B5 RID: 4277
public class HostileNote : MonoBehaviour, IClientComponent
{
	// Token: 0x04005F06 RID: 24326
	public CanvasGroup warnGroup;

	// Token: 0x04005F07 RID: 24327
	public CanvasGroup group;

	// Token: 0x04005F08 RID: 24328
	public CanvasGroup timerGroup;

	// Token: 0x04005F09 RID: 24329
	public CanvasGroup smallWarning;

	// Token: 0x04005F0A RID: 24330
	public Text timerText;

	// Token: 0x04005F0B RID: 24331
	public RustText smallWarningText;

	// Token: 0x04005F0C RID: 24332
	public static float unhostileTime;

	// Token: 0x04005F0D RID: 24333
	public static float weaponDrawnDuration;

	// Token: 0x04005F0E RID: 24334
	public Color warnColor;

	// Token: 0x04005F0F RID: 24335
	public Color hostileColor;

	// Token: 0x04005F10 RID: 24336
	public float requireDistanceToSafeZone = 200f;
}
