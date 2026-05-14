using System;
using ConVar;
using Facepunch.Nexus.Logging;
using UnityEngine;

// Token: 0x02000F8C RID: 3980
public class NexusServerLogger : INexusLogger
{
	// Token: 0x17000832 RID: 2098
	// (get) Token: 0x0600687B RID: 26747 RVA: 0x0025E2E8 File Offset: 0x0025C4E8
	public static global::NexusServerLogger Instance { get; } = new global::NexusServerLogger();

	// Token: 0x0600687C RID: 26748 RVA: 0x0025E2F0 File Offset: 0x0025C4F0
	private NexusServerLogger()
	{
	}

	// Token: 0x0600687D RID: 26749 RVA: 0x0025E2F8 File Offset: 0x0025C4F8
	public void Log(NexusLogLevel level, string message, Exception exception = null)
	{
		if (!ConVar.Nexus.logging)
		{
			return;
		}
		if (level != NexusLogLevel.Warn)
		{
			if (level == NexusLogLevel.Error)
			{
				Debug.LogError(message);
			}
			else
			{
				Debug.Log(message);
			}
		}
		else
		{
			Debug.LogWarning(message);
		}
		if (exception != null)
		{
			Debug.LogException(exception);
		}
	}
}
