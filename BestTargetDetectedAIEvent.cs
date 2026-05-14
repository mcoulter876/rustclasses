using System;
using ProtoBuf;

// Token: 0x0200076C RID: 1900
public class BestTargetDetectedAIEvent : global::BaseAIEvent
{
	// Token: 0x060044C2 RID: 17602 RVA: 0x0019B08C File Offset: 0x0019928C
	public BestTargetDetectedAIEvent() : base(global::AIEventType.BestTargetDetected)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Normal;
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x0019B0A0 File Offset: 0x001992A0
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x0019B0AC File Offset: 0x001992AC
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::IAIAttack iaiattack = base.Owner as global::IAIAttack;
		if (iaiattack == null)
		{
			return;
		}
		global::BaseEntity bestTarget = iaiattack.GetBestTarget();
		if (base.Inverted)
		{
			if (bestTarget == null && base.ShouldSetOutputEntityMemory)
			{
				memory.Entity.Remove(base.OutputEntityMemorySlot);
			}
			base.Result = (bestTarget == null);
			return;
		}
		if (bestTarget != null && base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(bestTarget, base.OutputEntityMemorySlot);
		}
		base.Result = (bestTarget != null);
	}
}
