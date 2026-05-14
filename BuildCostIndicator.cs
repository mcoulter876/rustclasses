using System;
using UnityEngine;

// Token: 0x02001022 RID: 4130
public class BuildCostIndicator : SingletonComponent<global::BuildCostIndicator>, IClientComponent
{
	// Token: 0x04005B07 RID: 23303
	public global::BuildCostIndicatorRow[] Rows;

	// Token: 0x04005B08 RID: 23304
	public CanvasGroup Fader;
}
