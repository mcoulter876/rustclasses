using System;
using System.Collections.Generic;
using Facepunch;

namespace CompanionServer
{
	// Token: 0x020013EA RID: 5098
	public class PushRequest : Pool.IPooled
	{
		// Token: 0x060074F8 RID: 29944 RVA: 0x00292B60 File Offset: 0x00290D60
		public void EnterPool()
		{
			Pool.FreeUnmanaged<ulong>(ref this.SteamIds);
			this.Channel = (NotificationChannel)0;
			this.Title = null;
			this.Body = null;
			this.Data = null;
		}

		// Token: 0x060074F9 RID: 29945 RVA: 0x00292B8C File Offset: 0x00290D8C
		public void LeavePool()
		{
		}

		// Token: 0x04006E63 RID: 28259
		public string ServerToken;

		// Token: 0x04006E64 RID: 28260
		public List<ulong> SteamIds;

		// Token: 0x04006E65 RID: 28261
		public NotificationChannel Channel;

		// Token: 0x04006E66 RID: 28262
		public string Title;

		// Token: 0x04006E67 RID: 28263
		public string Body;

		// Token: 0x04006E68 RID: 28264
		public Dictionary<string, string> Data;
	}
}
