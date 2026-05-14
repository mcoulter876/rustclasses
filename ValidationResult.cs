using System;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140B RID: 5131
	public enum ValidationResult
	{
		// Token: 0x04006EC0 RID: 28352
		Success,
		// Token: 0x04006EC1 RID: 28353
		NotFound,
		// Token: 0x04006EC2 RID: 28354
		RateLimit,
		// Token: 0x04006EC3 RID: 28355
		Banned,
		// Token: 0x04006EC4 RID: 28356
		Rejected
	}
}
