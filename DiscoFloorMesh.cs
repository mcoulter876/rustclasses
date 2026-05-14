using System;
using UnityEngine;

// Token: 0x0200079C RID: 1948
public class DiscoFloorMesh : MonoBehaviour, IClientComponent
{
	// Token: 0x04003294 RID: 12948
	public int GridRows = 5;

	// Token: 0x04003295 RID: 12949
	public int GridColumns = 5;

	// Token: 0x04003296 RID: 12950
	public float GridSize = 1f;

	// Token: 0x04003297 RID: 12951
	[Range(0f, 10f)]
	public float TestOffset;

	// Token: 0x04003298 RID: 12952
	public Color OffColor = Color.grey;

	// Token: 0x04003299 RID: 12953
	public MeshRenderer Renderer;

	// Token: 0x0400329A RID: 12954
	public bool DrawInEditor;

	// Token: 0x0400329B RID: 12955
	public MeshFilter Filter;

	// Token: 0x0400329C RID: 12956
	public AnimationCurve customCurveX = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x0400329D RID: 12957
	public AnimationCurve customCurveY = AnimationCurve.Linear(0f, 0f, 1f, 1f);
}
