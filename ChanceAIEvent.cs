using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200076D RID: 1901
public class ChanceAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x060044C5 RID: 17605 RVA: 0x0019B144 File Offset: 0x00199344
	// (set) Token: 0x060044C6 RID: 17606 RVA: 0x0019B14C File Offset: 0x0019934C
	public float Chance { get; set; }

	// Token: 0x060044C7 RID: 17607 RVA: 0x0019B158 File Offset: 0x00199358
	public ChanceAIEvent() : base(global::AIEventType.Chance)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x0019B16C File Offset: 0x0019936C
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		this.Chance = data.chanceData.value;
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x0019B188 File Offset: 0x00199388
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.chanceData = new ChanceAIEventData();
		aieventData.chanceData.value = this.Chance;
		return aieventData;
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x0019B1AC File Offset: 0x001993AC
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		bool flag = UnityEngine.Random.Range(0f, 1f) <= this.Chance;
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}
}
