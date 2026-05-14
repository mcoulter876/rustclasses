using System;
using ProtoBuf;

// Token: 0x02000759 RID: 1881
public class AggressionTimerAIEvent : global::BaseAIEvent
{
	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06004454 RID: 17492 RVA: 0x00199844 File Offset: 0x00197A44
	// (set) Token: 0x06004455 RID: 17493 RVA: 0x0019984C File Offset: 0x00197A4C
	public float Value { get; private set; }

	// Token: 0x06004456 RID: 17494 RVA: 0x00199858 File Offset: 0x00197A58
	public AggressionTimerAIEvent() : base(global::AIEventType.AggressionTimer)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x06004457 RID: 17495 RVA: 0x0019986C File Offset: 0x00197A6C
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		AggressionTimerAIEventData aggressionTimerData = data.aggressionTimerData;
		this.Value = aggressionTimerData.value;
	}

	// Token: 0x06004458 RID: 17496 RVA: 0x00199894 File Offset: 0x00197A94
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.aggressionTimerData = new AggressionTimerAIEventData();
		aieventData.aggressionTimerData.value = this.Value;
		return aieventData;
	}

	// Token: 0x06004459 RID: 17497 RVA: 0x001998B8 File Offset: 0x00197AB8
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		if (base.Inverted)
		{
			base.Result = (senses.TimeInAgressiveState < this.Value);
			return;
		}
		base.Result = (senses.TimeInAgressiveState >= this.Value);
	}
}
