using System;

namespace TinyJSON
{
	// Token: 0x020013BD RID: 5053
	public sealed class DecodeException : Exception
	{
		// Token: 0x060073FE RID: 29694 RVA: 0x0028EF04 File Offset: 0x0028D104
		public DecodeException(string message) : base(message)
		{
		}

		// Token: 0x060073FF RID: 29695 RVA: 0x0028EF10 File Offset: 0x0028D110
		public DecodeException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
