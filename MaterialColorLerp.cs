using System;
using UnityEngine;

// Token: 0x020008DF RID: 2271
public class MaterialColorLerp : MonoBehaviour, IClientComponent
{
	// Token: 0x0400390E RID: 14606
	public Color startColor;

	// Token: 0x0400390F RID: 14607
	public Color endColor;

	// Token: 0x04003910 RID: 14608
	public Color currentColor;

	// Token: 0x04003911 RID: 14609
	public float delta;
}
