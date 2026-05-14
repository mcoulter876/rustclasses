using System;
using Rust.Rendering.IndirectInstancing;
using UnityEngine;

// Token: 0x02000AF8 RID: 2808
public class MeshLOD : Rust.Rendering.IndirectInstancing.InstancedLODComponent, global::IBatchingHandler, global::IHLODMeshSource
{
	// Token: 0x060055D0 RID: 21968 RVA: 0x001E85E8 File Offset: 0x001E67E8
	public Mesh GetHighestDetailMesh()
	{
		if (this.States != null && this.States.Length != 0)
		{
			return this.States[0].mesh;
		}
		return null;
	}

	// Token: 0x040043F8 RID: 17400
	[Horizontal(1, 0)]
	public global::MeshLOD.State[] States;

	// Token: 0x02000AF9 RID: 2809
	[Serializable]
	public class State
	{
		// Token: 0x040043F9 RID: 17401
		[Range(1f, 1000f)]
		public float distance;

		// Token: 0x040043FA RID: 17402
		public Mesh mesh;
	}
}
