using System;

// Token: 0x0200077D RID: 1917
public class StateFinishedAIEvent : global::BaseAIEvent
{
	// Token: 0x060044FC RID: 17660 RVA: 0x0019BA8C File Offset: 0x00199C8C
	public StateFinishedAIEvent() : base(global::AIEventType.StateFinished)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044FD RID: 17661 RVA: 0x0019BA9C File Offset: 0x00199C9C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		if (stateStatus == global::StateStatus.Finished)
		{
			base.Result = !base.Inverted;
		}
	}
}
