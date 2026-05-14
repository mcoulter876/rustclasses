using System;
using UnityEngine;

// Token: 0x02000640 RID: 1600
public struct MeshRendererInstance
{
	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06004097 RID: 16535 RVA: 0x0018743C File Offset: 0x0018563C
	// (set) Token: 0x06004098 RID: 16536 RVA: 0x0018744C File Offset: 0x0018564C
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

	// Token: 0x04002D6E RID: 11630
	public Renderer renderer;

	// Token: 0x04002D6F RID: 11631
	public OBB bounds;

	// Token: 0x04002D70 RID: 11632
	public Vector3 position;

	// Token: 0x04002D71 RID: 11633
	public Quaternion rotation;

	// Token: 0x04002D72 RID: 11634
	public Vector3 scale;

	// Token: 0x04002D73 RID: 11635
	public global::MeshCache.Data data;
}
