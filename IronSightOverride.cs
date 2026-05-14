using System;
using UnityEngine;

// Token: 0x02001304 RID: 4868
public class IronSightOverride : MonoBehaviour
{
	// Token: 0x040069A6 RID: 27046
	public global::IronsightAimPoint aimPoint;

	// Token: 0x040069A7 RID: 27047
	public float fieldOfViewOffset = -20f;

	// Token: 0x040069A8 RID: 27048
	public float zoomFactor = -1f;

	// Token: 0x040069A9 RID: 27049
	[Tooltip("If set to 1, the FOV is set to what this override is set to. If set to 0.5 it's half way between the weapon iconsights default and this scope.")]
	public float fovBias = 0.5f;
}
