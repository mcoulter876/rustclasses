using System;

// Token: 0x02000776 RID: 1910
public class IsVisibleAIEvent : global::BaseAIEvent
{
	// Token: 0x060044E9 RID: 17641 RVA: 0x0019B608 File Offset: 0x00199808
	public IsVisibleAIEvent() : base(global::AIEventType.IsVisible)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044EA RID: 17642 RVA: 0x0019B61C File Offset: 0x0019981C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = false;
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		if (baseEntity == null)
		{
			return;
		}
		if (!(base.Owner is global::IAIAttack))
		{
			return;
		}
		bool flag = senses.Memory.IsLOS(baseEntity);
		base.Result = (base.Inverted ? (!flag) : flag);
	}
}
