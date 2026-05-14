using System;
using Development.Attributes;
using UnityEngine;

// Token: 0x02000D79 RID: 3449
[Development.Attributes.ResetStaticFields]
public class DecorSpawn : MonoBehaviour, IClientComponent
{
	// Token: 0x04004F6D RID: 20333
	public global::SpawnFilter Filter;

	// Token: 0x04004F6E RID: 20334
	public string ResourceFolder = string.Empty;

	// Token: 0x04004F6F RID: 20335
	public uint Seed;

	// Token: 0x04004F70 RID: 20336
	public float ObjectCutoff = 0.2f;

	// Token: 0x04004F71 RID: 20337
	public float ObjectTapering = 0.2f;

	// Token: 0x04004F72 RID: 20338
	public int ObjectsPerPatch = 10;

	// Token: 0x04004F73 RID: 20339
	public float ClusterRadius = 2f;

	// Token: 0x04004F74 RID: 20340
	public int ClusterSizeMin = 1;

	// Token: 0x04004F75 RID: 20341
	public int ClusterSizeMax = 10;

	// Token: 0x04004F76 RID: 20342
	public int PatchCount = 8;

	// Token: 0x04004F77 RID: 20343
	public int PatchSize = 100;

	// Token: 0x04004F78 RID: 20344
	public bool LOD = true;
}
