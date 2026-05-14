using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200156C RID: 5484
	[Serializable]
	public sealed class IntParameter : ParameterOverride<int>
	{
		// Token: 0x06007AA7 RID: 31399 RVA: 0x002B5760 File Offset: 0x002B3960
		public override void Interp(int from, int to, float t)
		{
			this.value = (int)((float)from + (float)(to - from) * t);
		}
	}
}
