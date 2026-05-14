using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001521 RID: 5409
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class TrackballAttribute : Attribute
	{
		// Token: 0x060079DE RID: 31198 RVA: 0x002AE2F8 File Offset: 0x002AC4F8
		public TrackballAttribute(TrackballAttribute.Mode mode)
		{
			this.mode = mode;
		}

		// Token: 0x040073BC RID: 29628
		public readonly TrackballAttribute.Mode mode;

		// Token: 0x02001522 RID: 5410
		public enum Mode
		{
			// Token: 0x040073BE RID: 29630
			None,
			// Token: 0x040073BF RID: 29631
			Lift,
			// Token: 0x040073C0 RID: 29632
			Gamma,
			// Token: 0x040073C1 RID: 29633
			Gain
		}
	}
}
