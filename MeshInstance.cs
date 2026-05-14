using System;
using UnityEngine;

// Token: 0x0200063D RID: 1597
public struct MeshInstance
{
	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x0600408D RID: 16525 RVA: 0x00186B98 File Offset: 0x00184D98
	// (set) Token: 0x0600408E RID: 16526 RVA: 0x00186BA8 File Offset: 0x00184DA8
	public Mesh mesh
	{
		get
		{
			return this.data.mesh;
		}
		set
		{
			this.data = global::MeshCache.Get(value);
		}
	}

	// Token: 0x04002D62 RID: 11618
	public Vector3 position;

	// Token: 0x04002D63 RID: 11619
	public Quaternion rotation;

	// Token: 0x04002D64 RID: 11620
	public Vector3 scale;

	// Token: 0x04002D65 RID: 11621
	public global::MeshCache.Data data;
}
