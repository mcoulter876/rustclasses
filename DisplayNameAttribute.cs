using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200151C RID: 5404
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class DisplayNameAttribute : Attribute
	{
		// Token: 0x060079D8 RID: 31192 RVA: 0x002AE260 File Offset: 0x002AC460
		public DisplayNameAttribute(string displayName)
		{
			this.displayName = displayName;
		}

		// Token: 0x040073B2 RID: 29618
		public readonly string displayName;
	}
}
