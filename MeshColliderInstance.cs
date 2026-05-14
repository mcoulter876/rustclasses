using System;
using UnityEngine;

// Token: 0x02000637 RID: 1591
public struct MeshColliderInstance
{
	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x0600407A RID: 16506 RVA: 0x0018638C File Offset: 0x0018458C
	// (set) Token: 0x0600407B RID: 16507 RVA: 0x0018639C File Offset: 0x0018459C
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

	// Token: 0x04002D4A RID: 11594
	public Transform transform;

	// Token: 0x04002D4B RID: 11595
	public Rigidbody rigidbody;

	// Token: 0x04002D4C RID: 11596
	public Collider collider;

	// Token: 0x04002D4D RID: 11597
	public OBB bounds;

	// Token: 0x04002D4E RID: 11598
	public Vector3 position;

	// Token: 0x04002D4F RID: 11599
	public Quaternion rotation;

	// Token: 0x04002D50 RID: 11600
	public Vector3 scale;

	// Token: 0x04002D51 RID: 11601
	public global::MeshCache.Data data;
}
