using System;
using UnityEngine;

// Token: 0x020012DC RID: 4828
public struct Half4
{
	// Token: 0x060070A7 RID: 28839 RVA: 0x0027E728 File Offset: 0x0027C928
	public Half4(Vector4 vec)
	{
		this.x = Mathf.FloatToHalf(vec.x);
		this.y = Mathf.FloatToHalf(vec.y);
		this.z = Mathf.FloatToHalf(vec.z);
		this.w = Mathf.FloatToHalf(vec.w);
	}

	// Token: 0x060070A8 RID: 28840 RVA: 0x0027E77C File Offset: 0x0027C97C
	public static explicit operator Vector4(global::Half4 vec)
	{
		return new Vector4(Mathf.HalfToFloat(vec.x), Mathf.HalfToFloat(vec.y), Mathf.HalfToFloat(vec.z), Mathf.HalfToFloat(vec.w));
	}

	// Token: 0x0400691E RID: 26910
	public ushort x;

	// Token: 0x0400691F RID: 26911
	public ushort y;

	// Token: 0x04006920 RID: 26912
	public ushort z;

	// Token: 0x04006921 RID: 26913
	public ushort w;
}
