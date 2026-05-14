using System;
using UnityEngine;

// Token: 0x02001308 RID: 4872
public class MetalDetectorViewmodel : global::BaseViewModel
{
	// Token: 0x040069BA RID: 27066
	public GameObject[] LongRangeLights;

	// Token: 0x040069BB RID: 27067
	public GameObject[] SweetspotLights;

	// Token: 0x040069BC RID: 27068
	public GameObject LongRangeLight;

	// Token: 0x040069BD RID: 27069
	public Transform YawTransform;

	// Token: 0x040069BE RID: 27070
	public Transform DetectPos;

	// Token: 0x040069BF RID: 27071
	public global::MetalDetectorViewmodelAnimEvents viewmodelAnimEvents;

	// Token: 0x040069C0 RID: 27072
	public SkinnedMeshRenderer MeshRenderer;

	// Token: 0x040069C1 RID: 27073
	[ColorUsage(false, true)]
	public Color BulbOffColor;

	// Token: 0x040069C2 RID: 27074
	[ColorUsage(false, true)]
	public Color BulbOnColor;
}
