using System;
using UnityEngine;

// Token: 0x02000F08 RID: 3848
[ExecuteInEditMode]
public class LightCloneShadow : MonoBehaviour
{
	// Token: 0x04005559 RID: 21849
	public bool cloneShadowMap;

	// Token: 0x0400555A RID: 21850
	public bool cloneShadowMask;

	// Token: 0x0400555B RID: 21851
	[Range(0f, 2f)]
	public int shadowMaskDownscale = 1;
}
