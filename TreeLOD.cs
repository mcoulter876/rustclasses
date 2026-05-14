using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000B0B RID: 2827
public class TreeLOD : global::LODComponent
{
	// Token: 0x04004427 RID: 17447
	[Horizontal(1, 0)]
	public global::TreeLOD.State[] States;

	// Token: 0x04004428 RID: 17448
	public bool GetClosestPointOnBounds;

	// Token: 0x02000B0C RID: 2828
	[Serializable]
	public class State
	{
		// Token: 0x04004429 RID: 17449
		public float distance;

		// Token: 0x0400442A RID: 17450
		public Renderer renderer;

		// Token: 0x0400442B RID: 17451
		[NonSerialized]
		public MeshFilter filter;

		// Token: 0x0400442C RID: 17452
		[NonSerialized]
		public ShadowCastingMode shadowMode;

		// Token: 0x0400442D RID: 17453
		[NonSerialized]
		public bool isImpostor;
	}
}
