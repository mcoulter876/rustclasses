using System;
using System.Collections.Generic;
using ProtoBuf;

// Token: 0x02000788 RID: 1928
public class AIStateContainer
{
	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x0600452A RID: 17706 RVA: 0x0019C064 File Offset: 0x0019A264
	// (set) Token: 0x0600452B RID: 17707 RVA: 0x0019C06C File Offset: 0x0019A26C
	public int ID { get; private set; }

	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x0600452C RID: 17708 RVA: 0x0019C078 File Offset: 0x0019A278
	// (set) Token: 0x0600452D RID: 17709 RVA: 0x0019C080 File Offset: 0x0019A280
	public global::AIState State { get; private set; }

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x0600452E RID: 17710 RVA: 0x0019C08C File Offset: 0x0019A28C
	// (set) Token: 0x0600452F RID: 17711 RVA: 0x0019C094 File Offset: 0x0019A294
	public int InputMemorySlot { get; private set; } = -1;

	// Token: 0x06004530 RID: 17712 RVA: 0x0019C0A0 File Offset: 0x0019A2A0
	public void Init(ProtoBuf.AIStateContainer container, global::BaseEntity owner)
	{
		this.ID = container.id;
		this.State = (global::AIState)container.state;
		this.InputMemorySlot = container.inputMemorySlot;
		this.Events = new List<global::BaseAIEvent>();
		if (container.events == null)
		{
			return;
		}
		foreach (AIEventData aieventData in container.events)
		{
			global::BaseAIEvent baseAIEvent = global::BaseAIEvent.CreateEvent((global::AIEventType)aieventData.eventType);
			baseAIEvent.Init(aieventData, owner);
			baseAIEvent.Reset();
			this.Events.Add(baseAIEvent);
		}
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x0019C14C File Offset: 0x0019A34C
	public ProtoBuf.AIStateContainer ToProto()
	{
		ProtoBuf.AIStateContainer aistateContainer = new ProtoBuf.AIStateContainer();
		aistateContainer.id = this.ID;
		aistateContainer.state = (int)this.State;
		aistateContainer.events = new List<AIEventData>();
		aistateContainer.inputMemorySlot = this.InputMemorySlot;
		foreach (global::BaseAIEvent baseAIEvent in this.Events)
		{
			aistateContainer.events.Add(baseAIEvent.ToProto());
		}
		return aistateContainer;
	}

	// Token: 0x04003244 RID: 12868
	public List<global::BaseAIEvent> Events;
}
