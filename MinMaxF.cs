using System;

namespace FIMSpace.Generating
{
	// Token: 0x02001696 RID: 5782
	[Serializable]
	public struct MinMaxF
	{
		// Token: 0x06008313 RID: 33555 RVA: 0x002E3D04 File Offset: 0x002E1F04
		public MinMaxF(float min, float max)
		{
			this.Min = min;
			this.Max = max;
		}

		// Token: 0x04007C5A RID: 31834
		public float Min;

		// Token: 0x04007C5B RID: 31835
		public float Max;
	}
}
