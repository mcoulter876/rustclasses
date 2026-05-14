using System;
using UnityEngine;

// Token: 0x0200068A RID: 1674
public class ScaleBySpeed : MonoBehaviour, IClientComponent
{
	// Token: 0x04002EA0 RID: 11936
	public float minScale = 0.001f;

	// Token: 0x04002EA1 RID: 11937
	public float maxScale = 1f;

	// Token: 0x04002EA2 RID: 11938
	public float minSpeed;

	// Token: 0x04002EA3 RID: 11939
	public float maxSpeed = 1f;

	// Token: 0x04002EA4 RID: 11940
	public MonoBehaviour component;

	// Token: 0x04002EA5 RID: 11941
	public bool toggleComponent = true;

	// Token: 0x04002EA6 RID: 11942
	public bool onlyWhenSubmerged;

	// Token: 0x04002EA7 RID: 11943
	public float submergedThickness = 0.33f;

	// Token: 0x04002EA8 RID: 11944
	private Vector3 prevPosition = Vector3.zero;
}
