using System;

// Token: 0x02000769 RID: 1897
public class AttackTickAIEvent : global::BaseAIEvent
{
	// Token: 0x0600449F RID: 17567 RVA: 0x0019AC24 File Offset: 0x00198E24
	public AttackTickAIEvent() : base(global::AIEventType.AttackTick)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.VeryFast;
	}

	// Token: 0x060044A0 RID: 17568 RVA: 0x0019AC38 File Offset: 0x00198E38
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::IAIAttack iaiattack = base.Owner as global::IAIAttack;
		if (iaiattack == null)
		{
			return;
		}
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		iaiattack.AttackTick(this.deltaTime, baseEntity, senses.Memory.IsLOS(baseEntity));
		base.Result = !base.Inverted;
	}
}
