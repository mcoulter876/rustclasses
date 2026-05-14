using System;
using UnityEngine;

// Token: 0x02000AE3 RID: 2787
public class ClothLOD : FacepunchBehaviour
{
	// Token: 0x040043C5 RID: 17349
	[ServerVar(Help = "distance cloth will simulate until")]
	public static float clothLODDist = 20f;

	// Token: 0x040043C6 RID: 17350
	public Cloth cloth;
}
