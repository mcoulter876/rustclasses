using System;
using UnityEngine;

// Token: 0x02000F2B RID: 3883
[ExecuteInEditMode]
[RequireComponent(typeof(WindZone))]
public class WindZoneExManager : MonoBehaviour
{
	// Token: 0x0400568C RID: 22156
	public float maxAccumMain = 4f;

	// Token: 0x0400568D RID: 22157
	public float maxAccumTurbulence = 4f;

	// Token: 0x0400568E RID: 22158
	public float globalMainScale = 1f;

	// Token: 0x0400568F RID: 22159
	public float globalTurbulenceScale = 1f;

	// Token: 0x04005690 RID: 22160
	public Transform testPosition;

	// Token: 0x02000F2C RID: 3884
	private enum TestMode
	{
		// Token: 0x04005692 RID: 22162
		Disabled,
		// Token: 0x04005693 RID: 22163
		Low
	}
}
