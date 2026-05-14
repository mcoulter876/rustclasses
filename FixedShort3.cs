using System;
using UnityEngine;

// Token: 0x020012D8 RID: 4824
public struct FixedShort3
{
	// Token: 0x0600709F RID: 28831 RVA: 0x0027E558 File Offset: 0x0027C758
	public FixedShort3(Vector3 vec)
	{
		this.x = (short)(vec.x * 1024f);
		this.y = (short)(vec.y * 1024f);
		this.z = (short)(vec.z * 1024f);
	}

	// Token: 0x060070A0 RID: 28832 RVA: 0x0027E594 File Offset: 0x0027C794
	public static explicit operator Vector3(global::FixedShort3 vec)
	{
		return new Vector3((float)vec.x * 0.0009765625f, (float)vec.y * 0.0009765625f, (float)vec.z * 0.0009765625f);
	}

	// Token: 0x04006908 RID: 26888
	private const int FracBits = 10;

	// Token: 0x04006909 RID: 26889
	private const float MaxFrac = 1024f;

	// Token: 0x0400690A RID: 26890
	private const float RcpMaxFrac = 0.0009765625f;

	// Token: 0x0400690B RID: 26891
	public short x;

	// Token: 0x0400690C RID: 26892
	public short y;

	// Token: 0x0400690D RID: 26893
	public short z;
}
