using System;
using Instancing;
using UnityEngine;

// Token: 0x02000F01 RID: 3841
public class InstancedMeshFilter : global::PrefabAttribute, IClientComponent
{
	// Token: 0x060065FA RID: 26106 RVA: 0x0024ABBC File Offset: 0x00248DBC
	protected override Type GetIndexedType()
	{
		return typeof(global::InstancedMeshFilter);
	}

	// Token: 0x04005544 RID: 21828
	public MeshRenderer MeshRenderer;

	// Token: 0x04005545 RID: 21829
	public global::RendererLOD RendererLOD;

	// Token: 0x04005546 RID: 21830
	public global::MeshLOD MeshLOD;

	// Token: 0x04005547 RID: 21831
	[NonSerialized]
	public Instancing.InstancedMeshConfig Config;
}
