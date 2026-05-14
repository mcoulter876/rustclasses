using System;
using Rust.Workshop;
using UnityEngine;

// Token: 0x02000480 RID: 1152
public class SprayCanSpray_Decal : global::SprayCanSpray, ICustomMaterialReplacer, IPropRenderNotify, global::INotifyLOD, IWorkshopPreview
{
	// Token: 0x04002527 RID: 9511
	public global::DeferredDecal DecalComponent;

	// Token: 0x04002528 RID: 9512
	public GameObject IconPreviewRoot;

	// Token: 0x04002529 RID: 9513
	public Material DefaultMaterial;
}
