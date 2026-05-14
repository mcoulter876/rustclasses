using System;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class WaitUntilWithTimeout : CustomYieldInstruction
{
	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600007D RID: 125 RVA: 0x00003AB8 File Offset: 0x00001CB8
	// (set) Token: 0x0600007E RID: 126 RVA: 0x00003AC0 File Offset: 0x00001CC0
	public string Message { get; private set; }

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x0600007F RID: 127 RVA: 0x00003ACC File Offset: 0x00001CCC
	// (set) Token: 0x06000080 RID: 128 RVA: 0x00003AD4 File Offset: 0x00001CD4
	public bool TimedOut { get; private set; }

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000081 RID: 129 RVA: 0x00003AE0 File Offset: 0x00001CE0
	public override bool keepWaiting
	{
		get
		{
			if (this.condition())
			{
				return false;
			}
			if (Time.time >= this.timeoutTime)
			{
				this.TimedOut = true;
				return false;
			}
			return true;
		}
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00003B08 File Offset: 0x00001D08
	public WaitUntilWithTimeout(Func<bool> condition, float timeoutSeconds, string message = null)
	{
		this.condition = condition;
		this.timeoutTime = Time.time + timeoutSeconds;
		this.Message = message;
	}

	// Token: 0x04000035 RID: 53
	private readonly float timeoutTime;

	// Token: 0x04000036 RID: 54
	private readonly Func<bool> condition;
}
