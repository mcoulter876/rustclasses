using System;

namespace TinyJSON
{
	// Token: 0x020013C3 RID: 5059
	public sealed class ProxyString : Variant
	{
		// Token: 0x06007435 RID: 29749 RVA: 0x0028FDF0 File Offset: 0x0028DFF0
		public ProxyString(string value)
		{
			this.value = value;
		}

		// Token: 0x06007436 RID: 29750 RVA: 0x0028FE00 File Offset: 0x0028E000
		public override string ToString(IFormatProvider provider)
		{
			return this.value;
		}

		// Token: 0x04006DCE RID: 28110
		private readonly string value;
	}
}
