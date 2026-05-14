using System;
using UnityEngine;

// Token: 0x020012DA RID: 4826
public struct FixedSByteNorm4
{
	// Token: 0x060070A3 RID: 28835 RVA: 0x0027E630 File Offset: 0x0027C830
	public FixedSByteNorm4(Vector4 vec)
	{
		this.x = (sbyte)(vec.x * 128f);
		this.y = (sbyte)(vec.y * 128f);
		this.z = (sbyte)(vec.z * 128f);
		this.w = (sbyte)(vec.w * 128f);
	}

	// Token: 0x060070A4 RID: 28836 RVA: 0x0027E68C File Offset: 0x0027C88C
	public static explicit operator Vector4(global::FixedSByteNorm4 vec)
	{
		return new Vector4((float)vec.x * 0.0078125f, (float)vec.y * 0.0078125f, (float)vec.z * 0.0078125f, (float)vec.w * 0.0078125f);
	}

	// Token: 0x04006914 RID: 26900
	private const int FracBits = 7;

	// Token: 0x04006915 RID: 26901
	private const float MaxFrac = 128f;

	// Token: 0x04006916 RID: 26902
	private const float RcpMaxFrac = 0.0078125f;

	// Token: 0x04006917 RID: 26903
	public sbyte x;

	// Token: 0x04006918 RID: 26904
	public sbyte y;

	// Token: 0x04006919 RID: 26905
	public sbyte z;

	// Token: 0x0400691A RID: 26906
	public sbyte w;
}
