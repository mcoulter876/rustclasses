using System;
using ProtoBuf;

// Token: 0x02000782 RID: 1922
public class TimeSinceThreatAIEvent : global::BaseAIEvent
{
	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x06004517 RID: 17687 RVA: 0x0019BEDC File Offset: 0x0019A0DC
	// (set) Token: 0x06004518 RID: 17688 RVA: 0x0019BEE4 File Offset: 0x0019A0E4
	public float Value { get; private set; }

	// Token: 0x06004519 RID: 17689 RVA: 0x0019BEF0 File Offset: 0x0019A0F0
	public TimeSinceThreatAIEvent() : base(global::AIEventType.TimeSinceThreat)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x0600451A RID: 17690 RVA: 0x0019BF04 File Offset: 0x0019A104
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		TimeSinceThreatAIEventData timeSinceThreatData = data.timeSinceThreatData;
		this.Value = timeSinceThreatData.value;
	}

	// Token: 0x0600451B RID: 17691 RVA: 0x0019BF2C File Offset: 0x0019A12C
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.timeSinceThreatData = new TimeSinceThreatAIEventData();
		aieventData.timeSinceThreatData.value = this.Value;
		return aieventData;
	}

	// Token: 0x0600451C RID: 17692 RVA: 0x0019BF50 File Offset: 0x0019A150
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		if (base.Inverted)
		{
			base.Result = (senses.TimeSinceThreat < this.Value);
			return;
		}
		base.Result = (senses.TimeSinceThreat >= this.Value);
	}
}
