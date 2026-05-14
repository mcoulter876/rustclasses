using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A7A RID: 2682
public class CullingVolume : MonoBehaviour, IClientComponent
{
	// Token: 0x04004207 RID: 16903
	[Tooltip("Override occludee root from children of this object (default) to children of any other object.")]
	public GameObject OccludeeRoot;

	// Token: 0x04004208 RID: 16904
	[Tooltip("Invert visibility. False will show occludes. True will hide them.")]
	public bool Invert;

	// Token: 0x04004209 RID: 16905
	[Tooltip("A portal in the culling volume chain does not toggle objects visible, it merely signals the non-portal volumes to hide their occludees.")]
	public bool Portal;

	// Token: 0x0400420A RID: 16906
	[Tooltip("Secondary culling volumes, connected to this one, that will get signaled when this trigger is activated.")]
	public List<global::CullingVolume> Connections = new List<global::CullingVolume>();

	// Token: 0x0400420B RID: 16907
	[Tooltip("If enabled this culling group will completely disable all LODGroups in its hierarchy")]
	public bool IncludeLodGroup;

	// Token: 0x0400420C RID: 16908
	public bool AllowOnEntities;
}
