using System;
using Unity.Mathematics;

// Token: 0x0200091D RID: 2333
public static class SculptMathUtil
{
	// Token: 0x06004D4B RID: 19787 RVA: 0x001C1504 File Offset: 0x001BF704
	public static bool InFlatEndedCapsule(float3 p0, float3 v, float v2, float r2, float3 check)
	{
		float3 x = check - p0;
		return math.dot(x, v) <= v2 && math.lengthsq(math.cross(x, v)) * math.rcp(v2) <= r2;
	}
}
