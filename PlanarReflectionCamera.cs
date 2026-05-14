using System;
using UnityEngine;

// Token: 0x02000F0D RID: 3853
public class PlanarReflectionCamera : MonoBehaviour
{
	// Token: 0x04005569 RID: 21865
	public static global::PlanarReflectionCamera instance;

	// Token: 0x0400556A RID: 21866
	public float updateRate = 1f;

	// Token: 0x0400556B RID: 21867
	public float nearClipPlane = 0.3f;

	// Token: 0x0400556C RID: 21868
	public float farClipPlane = 25f;

	// Token: 0x0400556D RID: 21869
	public Color fogColor = Color.white;

	// Token: 0x0400556E RID: 21870
	public float fogDensity = 0.1f;

	// Token: 0x0400556F RID: 21871
	public Mesh waterPlaneMesh;

	// Token: 0x04005570 RID: 21872
	public Material waterPlaneMaterial;
}
