using System;
using UnityEngine;

// Token: 0x02000EE2 RID: 3810
[RequireComponent(typeof(global::CommandBufferManager))]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class DeferredExtension : MonoBehaviour
{
	// Token: 0x040054D0 RID: 21712
	public global::ExtendGBufferParams extendGBuffer = global::ExtendGBufferParams.Default;

	// Token: 0x040054D1 RID: 21713
	public global::SubsurfaceScatteringParams subsurfaceScattering = global::SubsurfaceScatteringParams.Default;

	// Token: 0x040054D2 RID: 21714
	public global::ScreenSpaceRefractionParams screenSpaceRefraction = global::ScreenSpaceRefractionParams.Default;

	// Token: 0x040054D3 RID: 21715
	public float depthScale = 100f;

	// Token: 0x040054D4 RID: 21716
	public bool debug;

	// Token: 0x040054D5 RID: 21717
	public bool forceToCameraResolution;

	// Token: 0x040054D6 RID: 21718
	public bool excludeMainLight;
}
