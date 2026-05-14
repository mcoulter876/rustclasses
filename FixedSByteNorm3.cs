using System;
using UnityEngine;

// Token: 0x020012D9 RID: 4825
public struct FixedSByteNorm3
{
	// Token: 0x060070A1 RID: 28833 RVA: 0x0027E5C4 File Offset: 0x0027C7C4
	public FixedSByteNorm3(Vector3 vec)
	{
		this.x = (sbyte)(vec.x * 128f);
		this.y = (sbyte)(vec.y * 128f);
		this.z = (sbyte)(vec.z * 128f);
	}

	// Token: 0x060070A2 RID: 28834 RVA: 0x0027E600 File Offset: 0x0027C800
	public static explicit operator Vector3(global::FixedSByteNorm3 vec)
	{
		return new Vector3((float)vec.x * 0.0078125f, (float)vec.y * 0.0078125f, (float)vec.z * 0.0078125f);
	}

	// Token: 0x0400690E RID: 26894
	private const int FracBits = 7;

	// Token: 0x0400690F RID: 26895
	private const float MaxFrac = 128f;

	// Token: 0x04006910 RID: 26896
	private const float RcpMaxFrac = 0.0078125f;

	// Token: 0x04006911 RID: 26897
	public sbyte x;

	// Token: 0x04006912 RID: 26898
	public sbyte y;

	// Token: 0x04006913 RID: 26899
	public sbyte z;
}
