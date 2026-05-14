using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200151D RID: 5405
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class MaxAttribute : Attribute
	{
		// Token: 0x060079D9 RID: 31193 RVA: 0x002AE270 File Offset: 0x002AC470
		public MaxAttribute(float max)
		{
			this.max = max;
		}

		// Token: 0x040073B3 RID: 29619
		public readonly float max;
	}
}
