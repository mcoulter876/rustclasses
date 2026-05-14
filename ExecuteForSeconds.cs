using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class ExecuteForSeconds : CustomYieldInstruction
{
	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600007B RID: 123 RVA: 0x00003A78 File Offset: 0x00001C78
	public override bool keepWaiting
	{
		get
		{
			if (Time.time >= this.endTime)
			{
				return false;
			}
			Action action = this.action;
			if (action != null)
			{
				action();
			}
			return true;
		}
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00003A9C File Offset: 0x00001C9C
	public ExecuteForSeconds(Action action, float duration)
	{
		this.action = action;
		this.endTime = Time.time + duration;
	}

	// Token: 0x04000033 RID: 51
	private readonly float endTime;

	// Token: 0x04000034 RID: 52
	private readonly Action action;
}
