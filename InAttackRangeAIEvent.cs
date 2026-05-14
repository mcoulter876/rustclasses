using System;

// Token: 0x02000772 RID: 1906
public class InAttackRangeAIEvent : global::BaseAIEvent
{
	// Token: 0x060044D9 RID: 17625 RVA: 0x0019B3A0 File Offset: 0x001995A0
	public InAttackRangeAIEvent() : base(global::AIEventType.InAttackRange)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044DA RID: 17626 RVA: 0x0019B3B0 File Offset: 0x001995B0
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		base.Result = false;
		if (baseEntity == null)
		{
			return;
		}
		global::IAIAttack iaiattack = base.Owner as global::IAIAttack;
		if (iaiattack == null)
		{
			return;
		}
		float num;
		bool flag = iaiattack.IsTargetInRange(baseEntity, out num);
		base.Result = (base.Inverted ? (!flag) : flag);
	}
}
