using System;
using UnityEngine;

// Token: 0x020006F0 RID: 1776
public class LodLevelDisplay : MonoBehaviour, IEditorComponent
{
	// Token: 0x04003028 RID: 12328
	public Color TextColor = Color.green;

	// Token: 0x04003029 RID: 12329
	[Range(1f, 6f)]
	public float TextScaleMultiplier = 1f;
}
