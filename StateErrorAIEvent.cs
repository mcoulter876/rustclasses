using System;

// Token: 0x0200077C RID: 1916
public class StateErrorAIEvent : global::BaseAIEvent
{
	// Token: 0x060044FA RID: 17658 RVA: 0x0019BA48 File Offset: 0x00199C48
	public StateErrorAIEvent() : base(global::AIEventType.StateError)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x0019BA58 File Offset: 0x00199C58
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		if (stateStatus == global::StateStatus.Error)
		{
			base.Result = !base.Inverted;
			return;
		}
		if (stateStatus == global::StateStatus.Running)
		{
			base.Result = base.Inverted;
		}
	}
}
