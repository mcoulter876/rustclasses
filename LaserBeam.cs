using System;
using UnityEngine;

// Token: 0x0200048E RID: 1166
public class LaserBeam : MonoBehaviour
{
	// Token: 0x04002562 RID: 9570
	public float scrollSpeed = 0.5f;

	// Token: 0x04002563 RID: 9571
	public LineRenderer beamRenderer;

	// Token: 0x04002564 RID: 9572
	public GameObject dotObject;

	// Token: 0x04002565 RID: 9573
	public Renderer dotRenderer;

	// Token: 0x04002566 RID: 9574
	public GameObject dotSpotlight;

	// Token: 0x04002567 RID: 9575
	public Vector2 scrollDir;

	// Token: 0x04002568 RID: 9576
	public float maxDistance = 100f;

	// Token: 0x04002569 RID: 9577
	public float stillBlendFactor = 0.1f;

	// Token: 0x0400256A RID: 9578
	public float movementBlendFactor = 0.5f;

	// Token: 0x0400256B RID: 9579
	public float movementThreshhold = 0.15f;

	// Token: 0x0400256C RID: 9580
	public bool isFirstPerson;

	// Token: 0x0400256D RID: 9581
	public Transform emissionOverride;
}
