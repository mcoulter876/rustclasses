using System;
using UnityEngine;

// Token: 0x02000EC0 RID: 3776
[ExecuteInEditMode]
public class WaterInteraction : MonoBehaviour
{
	// Token: 0x0400546E RID: 21614
	[SerializeField]
	private Texture2D texture;

	// Token: 0x0400546F RID: 21615
	[Range(0f, 1f)]
	public float Displacement = 1f;

	// Token: 0x04005470 RID: 21616
	[Range(0f, 1f)]
	public float Disturbance = 0.5f;
}
