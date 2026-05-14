using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000773 RID: 1907
public class InRangeAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x060044DB RID: 17627 RVA: 0x0019B410 File Offset: 0x00199610
	// (set) Token: 0x060044DC RID: 17628 RVA: 0x0019B418 File Offset: 0x00199618
	public float Range { get; set; }

	// Token: 0x060044DD RID: 17629 RVA: 0x0019B424 File Offset: 0x00199624
	public InRangeAIEvent() : base(global::AIEventType.InRange)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044DE RID: 17630 RVA: 0x0019B434 File Offset: 0x00199634
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		InRangeAIEventData inRangeData = data.inRangeData;
		this.Range = inRangeData.range;
	}

	// Token: 0x060044DF RID: 17631 RVA: 0x0019B45C File Offset: 0x0019965C
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.inRangeData = new InRangeAIEventData();
		aieventData.inRangeData.range = this.Range;
		return aieventData;
	}

	// Token: 0x060044E0 RID: 17632 RVA: 0x0019B480 File Offset: 0x00199680
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		base.Result = false;
		if (baseEntity == null)
		{
			return;
		}
		bool flag = Vector3Ex.Distance2D(base.Owner.transform.position, baseEntity.transform.position) <= this.Range;
		base.Result = (base.Inverted ? (!flag) : flag);
	}
}
