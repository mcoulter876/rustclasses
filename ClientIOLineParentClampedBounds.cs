using System;
using UnityEngine;

// Token: 0x02000A66 RID: 2662
public class ClientIOLineParentClampedBounds : global::ClientIOLineParent
{
	// Token: 0x04004193 RID: 16787
	public Bounds ClampedLocalBounds;

	// Token: 0x04004194 RID: 16788
	public Transform BoundsRelativeTo;

	// Token: 0x04004195 RID: 16789
	private OBB clampedObb;
}
