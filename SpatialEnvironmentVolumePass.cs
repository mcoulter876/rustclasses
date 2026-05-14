using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000EF4 RID: 3828
[RequireComponent(typeof(global::CommandBufferManager))]
[ExecuteInEditMode]
[RequireComponent(typeof(global::DeferredIndirectLightingPass))]
public class SpatialEnvironmentVolumePass : MonoBehaviour
{
	// Token: 0x170007E1 RID: 2017
	// (get) Token: 0x060065C5 RID: 26053 RVA: 0x0024A504 File Offset: 0x00248704
	// (set) Token: 0x060065C6 RID: 26054 RVA: 0x0024A50C File Offset: 0x0024870C
	public bool IsInitialized { get; private set; }

	// Token: 0x04005515 RID: 21781
	private const CameraEvent VOLUME_RENDERING_CAMERA_EVENT = CameraEvent.BeforeLighting;

	// Token: 0x04005516 RID: 21782
	private const int VOLUME_RENDERING_ORDER_ID = 1000;

	// Token: 0x04005517 RID: 21783
	private static readonly int envVolumeBufferId = Shader.PropertyToID("_EnvVolumeBuffer");

	// Token: 0x04005518 RID: 21784
	private static readonly int numberOfVolumesId = Shader.PropertyToID("_NumberOfEnvironmentVolumes");

	// Token: 0x0400551A RID: 21786
	[SerializeField]
	private Mesh cubeMesh;

	// Token: 0x0400551B RID: 21787
	[SerializeField]
	private Mesh sphereMesh;

	// Token: 0x0400551C RID: 21788
	[SerializeField]
	private Mesh capsuleMesh;

	// Token: 0x0400551D RID: 21789
	[SerializeField]
	private Shader shader;

	// Token: 0x0400551E RID: 21790
	[SerializeField]
	private global::EnvironmentVolumePropertiesCollection environmentVolumeProperties;

	// Token: 0x0400551F RID: 21791
	[SerializeField]
	private Shader copyToDepthBufferShader;
}
