using System;
using UnityEngine;

// Token: 0x02000ED1 RID: 3793
[ExecuteInEditMode]
public class AdaptMeshToTerrain : MonoBehaviour
{
	// Token: 0x040054A6 RID: 21670
	public LayerMask LayerMask = -1;

	// Token: 0x040054A7 RID: 21671
	public float RayHeight = 10f;

	// Token: 0x040054A8 RID: 21672
	public float RayMaxDistance = 20f;

	// Token: 0x040054A9 RID: 21673
	public float MinDisplacement = 0.01f;

	// Token: 0x040054AA RID: 21674
	public float MaxDisplacement = 0.33f;

	// Token: 0x040054AB RID: 21675
	[Range(8f, 64f)]
	public int PlaneResolution = 24;
}
