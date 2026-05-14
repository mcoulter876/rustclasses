using System;
using UnityEngine;

// Token: 0x02000EEC RID: 3820
[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(global::CommandBufferManager))]
public class DeployGuideCamera : SingletonComponent<global::DeployGuideCamera>
{
	// Token: 0x040054ED RID: 21741
	public global::DeployGuideMaterial GoodMaterial;

	// Token: 0x040054EE RID: 21742
	public global::DeployGuideMaterial BadMaterial;

	// Token: 0x040054EF RID: 21743
	public global::DeployGuideMaterial NeutralMaterial;
}
