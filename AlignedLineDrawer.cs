using System;
using UnityEngine;

// Token: 0x0200047A RID: 1146
public class AlignedLineDrawer : MonoBehaviour, IClientComponent
{
	// Token: 0x04002517 RID: 9495
	public MeshFilter Filter;

	// Token: 0x04002518 RID: 9496
	public MeshRenderer Renderer;

	// Token: 0x04002519 RID: 9497
	public float LineWidth = 1f;

	// Token: 0x0400251A RID: 9498
	public float SurfaceOffset = 0.001f;

	// Token: 0x0400251B RID: 9499
	public float SprayThickness = 0.4f;

	// Token: 0x0400251C RID: 9500
	public float uvTilingFactor = 1f;

	// Token: 0x0400251D RID: 9501
	public bool DrawEndCaps;

	// Token: 0x0400251E RID: 9502
	public bool DrawSideMesh;

	// Token: 0x0400251F RID: 9503
	public bool DrawBackMesh;

	// Token: 0x04002520 RID: 9504
	public global::SprayCanSpray_Freehand Spray;

	// Token: 0x0200047B RID: 1147
	[Serializable]
	public struct LinePoint
	{
		// Token: 0x04002521 RID: 9505
		public Vector3 LocalPosition;

		// Token: 0x04002522 RID: 9506
		public Vector3 WorldNormal;
	}
}
