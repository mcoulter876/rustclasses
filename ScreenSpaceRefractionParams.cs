using System;
using UnityEngine;

// Token: 0x02000EE1 RID: 3809
[Serializable]
public struct ScreenSpaceRefractionParams
{
	// Token: 0x040054CE RID: 21710
	[Range(0.001f, 1f)]
	public float screenWeightDistance;

	// Token: 0x040054CF RID: 21711
	public static global::ScreenSpaceRefractionParams Default = new global::ScreenSpaceRefractionParams
	{
		screenWeightDistance = 0.1f
	};
}
