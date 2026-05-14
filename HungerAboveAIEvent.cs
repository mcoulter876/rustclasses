using System;
using ProtoBuf;

// Token: 0x02000770 RID: 1904
public class HungerAboveAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x060044D2 RID: 17618 RVA: 0x0019B2E0 File Offset: 0x001994E0
	// (set) Token: 0x060044D3 RID: 17619 RVA: 0x0019B2E8 File Offset: 0x001994E8
	public float Value { get; private set; }

	// Token: 0x060044D4 RID: 17620 RVA: 0x0019B2F4 File Offset: 0x001994F4
	public HungerAboveAIEvent() : base(global::AIEventType.HungerAbove)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Slow;
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x0019B308 File Offset: 0x00199508
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		HungerAboveAIEventData hungerAboveData = data.hungerAboveData;
		this.Value = hungerAboveData.value;
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x0019B330 File Offset: 0x00199530
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.hungerAboveData = new HungerAboveAIEventData();
		aieventData.hungerAboveData.value = this.Value;
		return aieventData;
	}

	// Token: 0x060044D7 RID: 17623 RVA: 0x0019B354 File Offset: 0x00199554
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		global::IAIHungerAbove iaihungerAbove = base.Owner as global::IAIHungerAbove;
		if (iaihungerAbove == null)
		{
			base.Result = false;
			return;
		}
		bool flag = iaihungerAbove.IsHungerAbove(this.Value);
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}
}
