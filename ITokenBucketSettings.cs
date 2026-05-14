using System;

namespace CompanionServer
{
	// Token: 0x020013F9 RID: 5113
	public interface ITokenBucketSettings
	{
		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06007536 RID: 30006
		double MaxTokens { get; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06007537 RID: 30007
		double TokensPerSec { get; }
	}
}
