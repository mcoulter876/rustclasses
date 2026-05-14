using System;
using Rust.RenderPipeline.Runtime;
using UnityEngine;

// Token: 0x02000F19 RID: 3865
[CreateAssetMenu(menuName = "Rendering/RustRendererFeatures/DecalsRendererFeature")]
public class DecalsRendererFeature : RustRendererFeature
{
	// Token: 0x0600662C RID: 26156 RVA: 0x0024C0DC File Offset: 0x0024A2DC
	public override void Create()
	{
	}

	// Token: 0x0600662D RID: 26157 RVA: 0x0024C0E0 File Offset: 0x0024A2E0
	public override void AddRenderPasses(RustRenderer renderer)
	{
	}

	// Token: 0x040055A7 RID: 21927
	[SerializeField]
	private bool enableDeferredDecals = true;

	// Token: 0x040055A8 RID: 21928
	[SerializeField]
	private bool enableDeferredMeshDecals = true;
}
