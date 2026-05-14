using System;

// Token: 0x02000767 RID: 1895
public class AndAIEvent : global::BaseAIEvent
{
	// Token: 0x0600449A RID: 17562 RVA: 0x0019AAC8 File Offset: 0x00198CC8
	public AndAIEvent() : base(global::AIEventType.And)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Normal;
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x0019AADC File Offset: 0x00198CDC
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = false;
	}
}
