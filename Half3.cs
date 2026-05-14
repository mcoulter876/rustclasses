using System;
using UnityEngine;

// Token: 0x020012DB RID: 4827
public struct Half3
{
	// Token: 0x060070A5 RID: 28837 RVA: 0x0027E6C8 File Offset: 0x0027C8C8
	public Half3(Vector3 vec)
	{
		this.x = Mathf.FloatToHalf(vec.x);
		this.y = Mathf.FloatToHalf(vec.y);
		this.z = Mathf.FloatToHalf(vec.z);
	}

	// Token: 0x060070A6 RID: 28838 RVA: 0x0027E700 File Offset: 0x0027C900
	public static explicit operator Vector3(global::Half3 vec)
	{
		return new Vector3(Mathf.HalfToFloat(vec.x), Mathf.HalfToFloat(vec.y), Mathf.HalfToFloat(vec.z));
	}

	// Token: 0x0400691B RID: 26907
	public ushort x;

	// Token: 0x0400691C RID: 26908
	public ushort y;

	// Token: 0x0400691D RID: 26909
	public ushort z;
}
