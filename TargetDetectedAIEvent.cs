using System;
using ProtoBuf;

// Token: 0x0200077E RID: 1918
public class TargetDetectedAIEvent : global::BaseAIEvent
{
	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x060044FE RID: 17662 RVA: 0x0019BAC0 File Offset: 0x00199CC0
	// (set) Token: 0x060044FF RID: 17663 RVA: 0x0019BAC8 File Offset: 0x00199CC8
	public float Range { get; set; }

	// Token: 0x06004500 RID: 17664 RVA: 0x0019BAD4 File Offset: 0x00199CD4
	public TargetDetectedAIEvent() : base(global::AIEventType.TargetDetected)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Slow;
	}

	// Token: 0x06004501 RID: 17665 RVA: 0x0019BAE8 File Offset: 0x00199CE8
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		TargetDetectedAIEventData targetDetectedData = data.targetDetectedData;
		this.Range = targetDetectedData.range;
	}

	// Token: 0x06004502 RID: 17666 RVA: 0x0019BB10 File Offset: 0x00199D10
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.targetDetectedData = new TargetDetectedAIEventData();
		aieventData.targetDetectedData.range = this.Range;
		return aieventData;
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x0019BB34 File Offset: 0x00199D34
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::BaseEntity nearestTarget = senses.GetNearestTarget(this.Range);
		if (base.Inverted)
		{
			if (nearestTarget == null && base.ShouldSetOutputEntityMemory)
			{
				memory.Entity.Remove(base.OutputEntityMemorySlot);
			}
			base.Result = (nearestTarget == null);
			return;
		}
		if (nearestTarget != null && base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(nearestTarget, base.OutputEntityMemorySlot);
		}
		base.Result = (nearestTarget != null);
	}
}
