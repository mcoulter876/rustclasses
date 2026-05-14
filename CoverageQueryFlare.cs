using System;

// Token: 0x020003F8 RID: 1016
public class CoverageQueryFlare : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x0400226A RID: 8810
	public bool isDynamic;

	// Token: 0x0400226B RID: 8811
	public bool timeShimmer;

	// Token: 0x0400226C RID: 8812
	public bool positionalShimmer;

	// Token: 0x0400226D RID: 8813
	public bool rotate;

	// Token: 0x0400226E RID: 8814
	public float maxVisibleDistance = 30f;

	// Token: 0x0400226F RID: 8815
	public bool lightScaled;

	// Token: 0x04002270 RID: 8816
	public float dotMin = -1f;

	// Token: 0x04002271 RID: 8817
	public float dotMax = -1f;

	// Token: 0x04002272 RID: 8818
	public global::CoverageQueries.RadiusSpace coverageRadiusSpace;

	// Token: 0x04002273 RID: 8819
	public float coverageRadius = 0.01f;

	// Token: 0x04002274 RID: 8820
	public global::LODDistanceMode DistanceMode;
}
