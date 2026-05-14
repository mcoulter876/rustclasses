using System;
using UnityEngine;

// Token: 0x02000A4F RID: 2639
public class BuildingBlockedGuide : MonoBehaviour
{
	// Token: 0x04004154 RID: 16724
	public Mesh BoxMesh;

	// Token: 0x04004155 RID: 16725
	public Mesh SphereMesh;

	// Token: 0x04004156 RID: 16726
	public Mesh CapsuleMesh;

	// Token: 0x04004157 RID: 16727
	public MeshRenderer Renderer;

	// Token: 0x04004158 RID: 16728
	public MeshFilter Filter;

	// Token: 0x04004159 RID: 16729
	public Collider LargestVolume;

	// Token: 0x0400415A RID: 16730
	public float OverrideEnableDistance;
}
