using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200075E RID: 1886
public class AIEvents
{
	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06004482 RID: 17538 RVA: 0x0019A540 File Offset: 0x00198740
	// (set) Token: 0x06004483 RID: 17539 RVA: 0x0019A548 File Offset: 0x00198748
	public int CurrentInputMemorySlot { get; private set; } = -1;

	// Token: 0x06004484 RID: 17540 RVA: 0x0019A554 File Offset: 0x00198754
	public void Init(global::IAIEventListener listener, global::AIStateContainer stateContainer, global::BaseEntity owner, global::AIBrainSenses senses)
	{
		this.CurrentInputMemorySlot = stateContainer.InputMemorySlot;
		this.eventListener = listener;
		this.RemoveAll();
		this.AddStateEvents(stateContainer.Events, owner);
		this.Memory.Entity.Set(owner, 4);
		this.senses = senses;
	}

	// Token: 0x06004485 RID: 17541 RVA: 0x0019A5A4 File Offset: 0x001987A4
	public void RemoveAll()
	{
		this.events.Clear();
	}

	// Token: 0x06004486 RID: 17542 RVA: 0x0019A5B4 File Offset: 0x001987B4
	public void AddStateEvents(List<global::BaseAIEvent> events, global::BaseEntity owner)
	{
		foreach (global::BaseAIEvent aiEvent in events)
		{
			this.Add(aiEvent);
		}
	}

	// Token: 0x06004487 RID: 17543 RVA: 0x0019A604 File Offset: 0x00198804
	public void Add(global::BaseAIEvent aiEvent)
	{
		if (this.events.Contains(aiEvent))
		{
			Debug.LogWarning("Attempting to add duplicate AI event: " + aiEvent.EventType.ToString());
			return;
		}
		aiEvent.Reset();
		this.events.Add(aiEvent);
	}

	// Token: 0x06004488 RID: 17544 RVA: 0x0019A658 File Offset: 0x00198858
	public void Tick(float deltaTime, global::StateStatus stateStatus)
	{
		foreach (global::BaseAIEvent baseAIEvent in this.events)
		{
			baseAIEvent.Tick(deltaTime, this.eventListener);
		}
		this.inBlock = false;
		this.currentEventIndex = 0;
		this.currentEventIndex = 0;
		while (this.currentEventIndex < this.events.Count)
		{
			global::BaseAIEvent baseAIEvent2 = this.events[this.currentEventIndex];
			global::BaseAIEvent baseAIEvent3 = (this.currentEventIndex < this.events.Count - 1) ? this.events[this.currentEventIndex + 1] : null;
			if (baseAIEvent3 != null && baseAIEvent3.EventType == global::AIEventType.And && !this.inBlock)
			{
				this.inBlock = true;
			}
			if (baseAIEvent2.EventType != global::AIEventType.And)
			{
				if (baseAIEvent2.ShouldExecute)
				{
					baseAIEvent2.Execute(this.Memory, this.senses, stateStatus);
					baseAIEvent2.PostExecute();
				}
				bool result = baseAIEvent2.Result;
				if (this.inBlock)
				{
					if (result)
					{
						if ((baseAIEvent3 != null && baseAIEvent3.EventType != global::AIEventType.And) || baseAIEvent3 == null)
						{
							this.inBlock = false;
							if (baseAIEvent2.HasValidTriggerState)
							{
								baseAIEvent2.TriggerStateChange(this.eventListener, baseAIEvent2.ID);
								return;
							}
						}
					}
					else
					{
						this.inBlock = false;
						this.currentEventIndex = this.FindNextEventBlock() - 1;
					}
				}
				else if (result && baseAIEvent2.HasValidTriggerState)
				{
					baseAIEvent2.TriggerStateChange(this.eventListener, baseAIEvent2.ID);
					return;
				}
			}
			this.currentEventIndex++;
		}
	}

	// Token: 0x06004489 RID: 17545 RVA: 0x0019A7F0 File Offset: 0x001989F0
	private int FindNextEventBlock()
	{
		for (int i = this.currentEventIndex; i < this.events.Count; i++)
		{
			global::BaseAIEvent baseAIEvent = this.events[i];
			global::BaseAIEvent baseAIEvent2 = (i < this.events.Count - 1) ? this.events[i + 1] : null;
			if (baseAIEvent2 != null && baseAIEvent2.EventType != global::AIEventType.And && baseAIEvent.EventType != global::AIEventType.And)
			{
				return i + 1;
			}
		}
		return this.events.Count + 1;
	}

	// Token: 0x040031E2 RID: 12770
	public global::AIMemory Memory = new global::AIMemory();

	// Token: 0x040031E4 RID: 12772
	public List<global::BaseAIEvent> events = new List<global::BaseAIEvent>();

	// Token: 0x040031E5 RID: 12773
	private global::IAIEventListener eventListener;

	// Token: 0x040031E6 RID: 12774
	public global::AIBrainSenses senses;

	// Token: 0x040031E7 RID: 12775
	private int currentEventIndex;

	// Token: 0x040031E8 RID: 12776
	private bool inBlock;
}
