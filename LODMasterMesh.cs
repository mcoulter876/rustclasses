using System;
using UnityEngine;

// Token: 0x02000AF2 RID: 2802
public class LODMasterMesh : global::LODComponent
{
	// Token: 0x040043E8 RID: 17384
	public MeshRenderer ReplacementMesh;

	// Token: 0x040043E9 RID: 17385
	public float Distance = 100f;

	// Token: 0x040043EA RID: 17386
	public global::LODComponent[] ChildComponents;

	// Token: 0x040043EB RID: 17387
	public bool Block;

	// Token: 0x040043EC RID: 17388
	public Bounds MeshBounds;
}
