using System;
using UnityEngine;

// Token: 0x0200131E RID: 4894
public class ViewmodelAspectOffset : MonoBehaviour
{
	// Token: 0x04006A0E RID: 27150
	public Vector3 OffsetAmount = Vector3.zero;

	// Token: 0x04006A0F RID: 27151
	[Tooltip("What aspect ratio should we start moving the viewmodel? 16:9 = 1.7, 21:9 = 2.3")]
	public float aspectCutoff = 2f;
}
