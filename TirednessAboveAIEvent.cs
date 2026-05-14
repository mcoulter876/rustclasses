using System;
using ProtoBuf;

// Token: 0x02000787 RID: 1927
public class TirednessAboveAIEvent : global::BaseAIEvent
{
	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x06004524 RID: 17700 RVA: 0x0019BFA0 File Offset: 0x0019A1A0
	// (set) Token: 0x06004525 RID: 17701 RVA: 0x0019BFA8 File Offset: 0x0019A1A8
	public float Value { get; private set; }

	// Token: 0x06004526 RID: 17702 RVA: 0x0019BFB4 File Offset: 0x0019A1B4
	public TirednessAboveAIEvent() : base(global::AIEventType.TirednessAbove)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Slow;
	}

	// Token: 0x06004527 RID: 17703 RVA: 0x0019BFC8 File Offset: 0x0019A1C8
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		TirednessAboveAIEventData tirednessAboveData = data.tirednessAboveData;
		this.Value = tirednessAboveData.value;
	}

	// Token: 0x06004528 RID: 17704 RVA: 0x0019BFF0 File Offset: 0x0019A1F0
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.tirednessAboveData = new TirednessAboveAIEventData();
		aieventData.tirednessAboveData.value = this.Value;
		return aieventData;
	}

	// Token: 0x06004529 RID: 17705 RVA: 0x0019C014 File Offset: 0x0019A214
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::IAITirednessAbove iaitirednessAbove = base.Owner as global::IAITirednessAbove;
		if (iaitirednessAbove == null)
		{
			return;
		}
		bool flag = iaitirednessAbove.IsTirednessAbove(this.Value);
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}
}
