using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000688 RID: 1672
public abstract class RustCamera<T> : SingletonComponent<T> where T : global::RustCamera<T>
{
	// Token: 0x04002E97 RID: 11927
	[SerializeField]
	private global::AmplifyOcclusionEffect ssao;

	// Token: 0x04002E98 RID: 11928
	[SerializeField]
	private global::SEScreenSpaceShadows contactShadows;

	// Token: 0x04002E99 RID: 11929
	[SerializeField]
	private global::VisualizeTexelDensity visualizeTexelDensity;

	// Token: 0x04002E9A RID: 11930
	[SerializeField]
	private global::EnvironmentVolumePropertiesCollection environmentVolumeProperties;

	// Token: 0x04002E9B RID: 11931
	[SerializeField]
	private UnityEngine.Rendering.PostProcessing.PostProcessLayer post;

	// Token: 0x04002E9C RID: 11932
	[SerializeField]
	private UnityEngine.Rendering.PostProcessing.PostProcessVolume baseEffectVolume;
}
