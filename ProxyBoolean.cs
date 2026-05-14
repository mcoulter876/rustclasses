using System;

namespace TinyJSON
{
	// Token: 0x020013C0 RID: 5056
	public sealed class ProxyBoolean : Variant
	{
		// Token: 0x06007416 RID: 29718 RVA: 0x0028FAF0 File Offset: 0x0028DCF0
		public ProxyBoolean(bool value)
		{
			this.value = value;
		}

		// Token: 0x06007417 RID: 29719 RVA: 0x0028FB00 File Offset: 0x0028DD00
		public override bool ToBoolean(IFormatProvider provider)
		{
			return this.value;
		}

		// Token: 0x06007418 RID: 29720 RVA: 0x0028FB08 File Offset: 0x0028DD08
		public override string ToString(IFormatProvider provider)
		{
			if (!this.value)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x04006DC9 RID: 28105
		private readonly bool value;
	}
}
