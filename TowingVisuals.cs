using System;
using UnityEngine;

// Token: 0x020009D9 RID: 2521
public class TowingVisuals : FacepunchBehaviour, IClientComponent
{
	// Token: 0x04003F27 RID: 16167
	public GameObject visualPrefab;

	// Token: 0x04003F28 RID: 16168
	public Transform centralAnchor;

	// Token: 0x04003F29 RID: 16169
	public Transform[] visualAnchors;

	// Token: 0x04003F2A RID: 16170
	public Transform[] leadPoints;

	// Token: 0x04003F2B RID: 16171
	public global::TransformLineRenderer transformLineRenderer;
}
