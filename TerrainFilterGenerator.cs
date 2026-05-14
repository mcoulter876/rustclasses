using System;
using UnityEngine;

// Token: 0x02000DFB RID: 3579
public class TerrainFilterGenerator : MonoBehaviour, IEditorComponent
{
	// Token: 0x0400517B RID: 20859
	public float PlacementRadius = 32f;

	// Token: 0x0400517C RID: 20860
	public float PlacementDistance = 8f;

	// Token: 0x0400517D RID: 20861
	public global::SpawnFilter Filter;

	// Token: 0x0400517E RID: 20862
	public bool CheckPlacementMap = true;
}
