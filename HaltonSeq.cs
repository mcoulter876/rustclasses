using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200158F RID: 5519
	public static class HaltonSeq
	{
		// Token: 0x06007B53 RID: 31571 RVA: 0x002B83CC File Offset: 0x002B65CC
		public static float Get(int index, int radix)
		{
			float num = 0f;
			float num2 = 1f / (float)radix;
			while (index > 0)
			{
				num += (float)(index % radix) * num2;
				index /= radix;
				num2 /= (float)radix;
			}
			return num;
		}
	}
}
