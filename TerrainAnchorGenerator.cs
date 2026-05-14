using System;
using UnityEngine;

// Token: 0x02000DA6 RID: 3494
public class TerrainAnchorGenerator : MonoBehaviour, IEditorComponent
{
	// Token: 0x0400500A RID: 20490
	public float PlacementRadius = 32f;

	// Token: 0x0400500B RID: 20491
	public float PlacementPadding;

	// Token: 0x0400500C RID: 20492
	public float PlacementFade = 16f;

	// Token: 0x0400500D RID: 20493
	public float PlacementDistance = 8f;

	// Token: 0x0400500E RID: 20494
	public float AnchorExtentsMin = 8f;

	// Token: 0x0400500F RID: 20495
	public float AnchorExtentsMax = 16f;

	// Token: 0x04005010 RID: 20496
	public float AnchorOffsetMin;

	// Token: 0x04005011 RID: 20497
	public float AnchorOffsetMax;
}
