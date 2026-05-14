using System;
using UnityEngine;

// Token: 0x02000DA9 RID: 3497
public class TerrainCheckGenerator : MonoBehaviour, IEditorComponent
{
	// Token: 0x04005014 RID: 20500
	public float PlacementRadius = 32f;

	// Token: 0x04005015 RID: 20501
	public float PlacementPadding;

	// Token: 0x04005016 RID: 20502
	public float PlacementFade = 16f;

	// Token: 0x04005017 RID: 20503
	public float PlacementDistance = 8f;

	// Token: 0x04005018 RID: 20504
	public float CheckExtentsMin = 8f;

	// Token: 0x04005019 RID: 20505
	public float CheckExtentsMax = 16f;

	// Token: 0x0400501A RID: 20506
	public bool CheckRotate = true;
}
