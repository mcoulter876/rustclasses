using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000774 RID: 1908
public class InRangeOfHomeAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x060044E1 RID: 17633 RVA: 0x0019B4F4 File Offset: 0x001996F4
	// (set) Token: 0x060044E2 RID: 17634 RVA: 0x0019B4FC File Offset: 0x001996FC
	public float Range { get; set; }

	// Token: 0x060044E3 RID: 17635 RVA: 0x0019B508 File Offset: 0x00199708
	public InRangeOfHomeAIEvent() : base(global::AIEventType.InRangeOfHome)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044E4 RID: 17636 RVA: 0x0019B51C File Offset: 0x0019971C
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		InRangeOfHomeAIEventData inRangeOfHomeData = data.inRangeOfHomeData;
		this.Range = inRangeOfHomeData.range;
	}

	// Token: 0x060044E5 RID: 17637 RVA: 0x0019B544 File Offset: 0x00199744
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.inRangeOfHomeData = new InRangeOfHomeAIEventData();
		aieventData.inRangeOfHomeData.range = this.Range;
		return aieventData;
	}

	// Token: 0x060044E6 RID: 17638 RVA: 0x0019B568 File Offset: 0x00199768
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		Vector3 b = memory.Position.Get(4);
		base.Result = false;
		bool flag = Vector3Ex.Distance2D(base.Owner.transform.position, b) <= this.Range;
		base.Result = (base.Inverted ? (!flag) : flag);
	}
}
