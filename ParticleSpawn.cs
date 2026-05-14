using System;
using UnityEngine;

// Token: 0x02000D95 RID: 3477
public class ParticleSpawn : SingletonComponent<global::ParticleSpawn>, IClientComponent
{
	// Token: 0x1700078B RID: 1931
	// (get) Token: 0x060060A7 RID: 24743 RVA: 0x00224810 File Offset: 0x00222A10
	// (set) Token: 0x060060A8 RID: 24744 RVA: 0x00224818 File Offset: 0x00222A18
	public Vector3 Origin { get; private set; }

	// Token: 0x04004FD9 RID: 20441
	public global::GameObjectRef[] Prefabs;

	// Token: 0x04004FDA RID: 20442
	public int PatchCount = 8;

	// Token: 0x04004FDB RID: 20443
	public int PatchSize = 100;
}
