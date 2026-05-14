using System;

// Token: 0x02000775 RID: 1909
public class IsBlindedAIEvent : global::BaseAIEvent
{
	// Token: 0x060044E7 RID: 17639 RVA: 0x0019B5C0 File Offset: 0x001997C0
	public IsBlindedAIEvent() : base(global::AIEventType.IsBlinded)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044E8 RID: 17640 RVA: 0x0019B5D4 File Offset: 0x001997D4
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		bool flag = senses.brain.Blinded();
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}
}
