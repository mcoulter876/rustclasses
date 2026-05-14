using System;
using UnityEngine;

// Token: 0x02000ED9 RID: 3801
[ExecuteInEditMode]
public class DeferredDecal : MonoBehaviour, IClientComponent
{
	// Token: 0x040054BC RID: 21692
	public Mesh mesh;

	// Token: 0x040054BD RID: 21693
	public Material material;

	// Token: 0x040054BE RID: 21694
	public global::DeferredDecalQueue queue;

	// Token: 0x040054BF RID: 21695
	public bool applyImmediately = true;
}
