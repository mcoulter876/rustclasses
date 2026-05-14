using System;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class BakeBallPositionsToVertexColor : MonoBehaviour
{
	// Token: 0x04000045 RID: 69
	private const int NUM_BALLS = 100;

	// Token: 0x04000046 RID: 70
	[SerializeField]
	private Mesh originalMesh;

	// Token: 0x04000047 RID: 71
	[SerializeField]
	private int subMeshIndex = 1;
}
