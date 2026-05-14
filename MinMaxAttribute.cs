using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200151F RID: 5407
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class MinMaxAttribute : Attribute
	{
		// Token: 0x060079DB RID: 31195 RVA: 0x002AE290 File Offset: 0x002AC490
		public MinMaxAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x040073B5 RID: 29621
		public readonly float min;

		// Token: 0x040073B6 RID: 29622
		public readonly float max;
	}
}
