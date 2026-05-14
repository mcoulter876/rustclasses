using System;

// Token: 0x02000778 RID: 1912
public class OnPositionMemorySetAIEvent : global::BaseAIEvent
{
	// Token: 0x060044ED RID: 17645 RVA: 0x0019B720 File Offset: 0x00199920
	public OnPositionMemorySetAIEvent() : base(global::AIEventType.OnPositionMemorySet)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x0019B734 File Offset: 0x00199934
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = false;
		if (memory.Position.GetTimeSinceSet(5) <= 0.5f)
		{
			base.Result = !base.Inverted;
			return;
		}
		base.Result = base.Inverted;
	}
}
