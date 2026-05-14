using System;
using UnityEngine;

// Token: 0x02000F09 RID: 3849
public class LiquidWobble : MonoBehaviour
{
	// Token: 0x0400555C RID: 21852
	[Range(0f, 1f)]
	public float CurrentWaterLevelFraction;

	// Token: 0x0400555D RID: 21853
	public float MinWaterLevel = -11f;

	// Token: 0x0400555E RID: 21854
	public float MaxWaterLevel = 11f;

	// Token: 0x0400555F RID: 21855
	public float MaxWobble = 0.03f;

	// Token: 0x04005560 RID: 21856
	public float WobbleSpeed = 1f;

	// Token: 0x04005561 RID: 21857
	public float Recovery = 1f;
}
