using System;
using UnityEngine;

// Token: 0x02000013 RID: 19
public sealed class AssertTrueForDuration : CustomYieldInstruction
{
	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000075 RID: 117 RVA: 0x00003A04 File Offset: 0x00001C04
	// (set) Token: 0x06000076 RID: 118 RVA: 0x00003A0C File Offset: 0x00001C0C
	public string Message { get; private set; }

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000077 RID: 119 RVA: 0x00003A18 File Offset: 0x00001C18
	// (set) Token: 0x06000078 RID: 120 RVA: 0x00003A20 File Offset: 0x00001C20
	public bool Failed { get; private set; }

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000079 RID: 121 RVA: 0x00003A2C File Offset: 0x00001C2C
	public override bool keepWaiting
	{
		get
		{
			if (!this.condition())
			{
				this.Failed = true;
				return false;
			}
			return Time.time < this.endTime;
		}
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00003A54 File Offset: 0x00001C54
	public AssertTrueForDuration(Func<bool> condition, float durationSeconds, string message = null)
	{
		this.condition = condition;
		this.endTime = Time.time + durationSeconds;
		this.Message = message;
	}

	// Token: 0x0400002F RID: 47
	private readonly float endTime;

	// Token: 0x04000030 RID: 48
	private readonly Func<bool> condition;
}
