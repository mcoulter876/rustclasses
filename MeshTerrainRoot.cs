using System;
using UnityEngine;

// Token: 0x02000F0B RID: 3851
[ExecuteInEditMode]
public class MeshTerrainRoot : ListComponent<global::MeshTerrainRoot>, IClientComponent
{
	// Token: 0x04005564 RID: 21860
	public GameObject TerrainBlendSearchRoot;

	// Token: 0x04005565 RID: 21861
	public Mesh TerrainMeshAsset;

	// Token: 0x04005566 RID: 21862
	public Material TerrainMaterial;

	// Token: 0x04005567 RID: 21863
	public Vector3 TerrainSize;

	// Token: 0x04005568 RID: 21864
	public global::TerrainConfig TerrainConfig;
}
