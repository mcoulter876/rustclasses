using System;
using UnityEngine;

// Token: 0x0200130B RID: 4875
public class PaintballGunViewmodelComponent : MonoBehaviour, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x040069C6 RID: 27078
	private static readonly int shaderProperty_Color = Shader.PropertyToID("_Color");

	// Token: 0x040069C7 RID: 27079
	private static readonly int animatorHash_ammoCount = Animator.StringToHash("ammoCount");

	// Token: 0x040069C8 RID: 27080
	public SkinnedMeshRenderer[] paintballPellets;

	// Token: 0x040069C9 RID: 27081
	public Transform pelletVisibilityCutoff;

	// Token: 0x040069CA RID: 27082
	public Material paintballAmmoMaterialReference;

	// Token: 0x040069CB RID: 27083
	[Min(0f)]
	public float animatorAmmoCountLerpSeed = 0.1f;

	// Token: 0x040069CC RID: 27084
	public int paintballCutoffIndexOffset;
}
