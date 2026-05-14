using System;
using UnityEngine;

// Token: 0x02000D9F RID: 3487
[Serializable]
public class PowerLineWireConnection
{
	// Token: 0x04004FF6 RID: 20470
	public Vector3 inOffset = Vector3.zero;

	// Token: 0x04004FF7 RID: 20471
	public Vector3 outOffset = Vector3.zero;

	// Token: 0x04004FF8 RID: 20472
	public float radius = 0.01f;

	// Token: 0x04004FF9 RID: 20473
	public Transform start;

	// Token: 0x04004FFA RID: 20474
	public Transform end;
}
