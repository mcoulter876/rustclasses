using System;

namespace CompanionServer
{
	// Token: 0x020013E3 RID: 5091
	public enum NotificationSendResult
	{
		// Token: 0x04006E30 RID: 28208
		Failed,
		// Token: 0x04006E31 RID: 28209
		Sent,
		// Token: 0x04006E32 RID: 28210
		Empty,
		// Token: 0x04006E33 RID: 28211
		Disabled,
		// Token: 0x04006E34 RID: 28212
		RateLimited,
		// Token: 0x04006E35 RID: 28213
		ServerError,
		// Token: 0x04006E36 RID: 28214
		NoTargetsFound,
		// Token: 0x04006E37 RID: 28215
		TooManySubscribers
	}
}
