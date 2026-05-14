using System;
using UnityEngine;

// Token: 0x020006C8 RID: 1736
[ExecuteInEditMode]
public class MeshTrimTester : MonoBehaviour
{
	// Token: 0x04002FAA RID: 12202
	public MeshTrimSettings Settings = MeshTrimSettings.Default;

	// Token: 0x04002FAB RID: 12203
	public Mesh SourceMesh;

	// Token: 0x04002FAC RID: 12204
	public MeshFilter TargetMeshFilter;

	// Token: 0x04002FAD RID: 12205
	public int SubtractIndex;
}
