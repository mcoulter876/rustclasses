using System;

namespace VLB
{
	// Token: 0x02001397 RID: 5015
	public enum RenderQueue
	{
		// Token: 0x04006D0F RID: 27919
		Custom,
		// Token: 0x04006D10 RID: 27920
		Background = 1000,
		// Token: 0x04006D11 RID: 27921
		Geometry = 2000,
		// Token: 0x04006D12 RID: 27922
		AlphaTest = 2450,
		// Token: 0x04006D13 RID: 27923
		GeometryLast = 2500,
		// Token: 0x04006D14 RID: 27924
		Transparent = 3000,
		// Token: 0x04006D15 RID: 27925
		Overlay = 4000
	}
}
