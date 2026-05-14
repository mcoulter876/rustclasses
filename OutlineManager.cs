using System;
using System.Collections.Generic;
using Development.Attributes;
using UnityEngine;

// Token: 0x02000BE9 RID: 3049
[Development.Attributes.ResetStaticFields]
public class OutlineManager : MonoBehaviour, IClientComponent
{
	// Token: 0x040047FC RID: 18428
	public static Material blurMat;

	// Token: 0x040047FD RID: 18429
	public List<global::OutlineObject> objectsToRender;

	// Token: 0x040047FE RID: 18430
	public float blurAmount = 2f;

	// Token: 0x040047FF RID: 18431
	public Material glowSolidMaterial;

	// Token: 0x04004800 RID: 18432
	public Material blendGlowMaterial;
}
