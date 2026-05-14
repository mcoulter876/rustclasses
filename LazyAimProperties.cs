using System;
using UnityEngine;

// Token: 0x02000B21 RID: 2849
[CreateAssetMenu(menuName = "Rust/LazyAim Properties")]
public class LazyAimProperties : ScriptableObject
{
	// Token: 0x0400448D RID: 17549
	[Range(0f, 10f)]
	public float snapStrength = 6f;

	// Token: 0x0400448E RID: 17550
	[Range(0f, 45f)]
	public float deadzoneAngle = 1f;
}
