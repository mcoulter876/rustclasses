using System;
using System.Collections.Generic;

// Token: 0x020006EA RID: 1770
[JsonModel]
public class ClientFrametimeReport
{
	// Token: 0x0400301C RID: 12316
	public int request_id;

	// Token: 0x0400301D RID: 12317
	public int start_frame;

	// Token: 0x0400301E RID: 12318
	public List<int> frame_times;
}
