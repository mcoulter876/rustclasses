using System;
using Rust.RenderPipeline.Runtime;
using UnityEngine;

// Token: 0x02000F1D RID: 3869
[CreateAssetMenu(menuName = "Rendering/RustRendererFeatures/SpatialEnvironmentVolume")]
public class SpatialEnvironmentVolumeRendererFeature : RustRendererFeature
{
	// Token: 0x06006632 RID: 26162 RVA: 0x0024C114 File Offset: 0x0024A314
	public override void Create()
	{
	}

	// Token: 0x06006633 RID: 26163 RVA: 0x0024C118 File Offset: 0x0024A318
	public override void AddRenderPasses(RustRenderer renderer)
	{
	}

	// Token: 0x040055A9 RID: 21929
	[SerializeField]
	private Shader shader;

	// Token: 0x040055AA RID: 21930
	[SerializeField]
	private Shader copyToDepthBufferShader;

	// Token: 0x040055AB RID: 21931
	[SerializeField]
	private Mesh cubeMesh;

	// Token: 0x040055AC RID: 21932
	[SerializeField]
	private Mesh sphereMesh;

	// Token: 0x040055AD RID: 21933
	[SerializeField]
	private Mesh capsuleMesh;

	// Token: 0x040055AE RID: 21934
	[SerializeField]
	private global::EnvironmentVolumePropertiesCollection environmentVolumeProperties;
}
