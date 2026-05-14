using System;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000F05 RID: 3845
public static class Float4x4Ex
{
	// Token: 0x06006600 RID: 26112 RVA: 0x0024AC60 File Offset: 0x00248E60
	public static float3 ToPosition(this float4x4 m)
	{
		return m.c3.xyz;
	}

	// Token: 0x06006601 RID: 26113 RVA: 0x0024AC70 File Offset: 0x00248E70
	public static Quaternion ToRotation(this float4x4 m)
	{
		return Quaternion.LookRotation(m.c2.xyz, m.c1.xyz);
	}
}
