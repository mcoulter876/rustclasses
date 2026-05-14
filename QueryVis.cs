using System;
using UnityEngine;

// Token: 0x02000681 RID: 1665
public class QueryVis : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x04002E8C RID: 11916
	public Collider checkCollider;

	// Token: 0x04002E8D RID: 11917
	private global::CoverageQueries.Query query;

	// Token: 0x04002E8E RID: 11918
	public global::CoverageQueries.RadiusSpace coverageRadiusSpace = global::CoverageQueries.RadiusSpace.World;

	// Token: 0x04002E8F RID: 11919
	public float coverageRadius = 0.2f;
}
