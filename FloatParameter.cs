using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200156B RID: 5483
	[Serializable]
	public sealed class FloatParameter : ParameterOverride<float>
	{
		// Token: 0x06007AA5 RID: 31397 RVA: 0x002B5748 File Offset: 0x002B3948
		public override void Interp(float from, float to, float t)
		{
			this.value = from + (to - from) * t;
		}
	}
}
