using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200156E RID: 5486
	[Serializable]
	public sealed class ColorParameter : ParameterOverride<Color>
	{
		// Token: 0x06007AAA RID: 31402 RVA: 0x002B5784 File Offset: 0x002B3984
		public override void Interp(Color from, Color to, float t)
		{
			this.value.r = from.r + (to.r - from.r) * t;
			this.value.g = from.g + (to.g - from.g) * t;
			this.value.b = from.b + (to.b - from.b) * t;
			this.value.a = from.a + (to.a - from.a) * t;
		}

		// Token: 0x06007AAB RID: 31403 RVA: 0x002B5818 File Offset: 0x002B3A18
		public static implicit operator Vector4(ColorParameter prop)
		{
			return prop.value;
		}
	}
}
