using System;
using ProtoBuf;

// Token: 0x02000780 RID: 1920
public class ThreatDetectedAIEvent : global::BaseAIEvent
{
	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x06004508 RID: 17672 RVA: 0x0019BCC8 File Offset: 0x00199EC8
	// (set) Token: 0x06004509 RID: 17673 RVA: 0x0019BCD0 File Offset: 0x00199ED0
	public float Range { get; set; }

	// Token: 0x0600450A RID: 17674 RVA: 0x0019BCDC File Offset: 0x00199EDC
	public ThreatDetectedAIEvent() : base(global::AIEventType.ThreatDetected)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Slow;
	}

	// Token: 0x0600450B RID: 17675 RVA: 0x0019BCF0 File Offset: 0x00199EF0
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		ThreatDetectedAIEventData threatDetectedData = data.threatDetectedData;
		this.Range = threatDetectedData.range;
	}

	// Token: 0x0600450C RID: 17676 RVA: 0x0019BD18 File Offset: 0x00199F18
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.threatDetectedData = new ThreatDetectedAIEventData();
		aieventData.threatDetectedData.range = this.Range;
		return aieventData;
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x0019BD3C File Offset: 0x00199F3C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::BaseEntity nearestThreat = senses.GetNearestThreat(this.Range);
		if (base.Inverted)
		{
			if (nearestThreat == null && base.ShouldSetOutputEntityMemory)
			{
				memory.Entity.Remove(base.OutputEntityMemorySlot);
			}
			base.Result = (nearestThreat == null);
			return;
		}
		if (nearestThreat != null && base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(nearestThreat, base.OutputEntityMemorySlot);
		}
		base.Result = (nearestThreat != null);
	}
}
