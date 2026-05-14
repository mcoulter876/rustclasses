using System;
using System.Collections.Generic;
using ProtoBuf;

// Token: 0x0200075C RID: 1884
public class AIDesign
{
	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06004472 RID: 17522 RVA: 0x0019A1A4 File Offset: 0x001983A4
	// (set) Token: 0x06004473 RID: 17523 RVA: 0x0019A1AC File Offset: 0x001983AC
	public global::AIDesignScope Scope { get; private set; }

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06004474 RID: 17524 RVA: 0x0019A1B8 File Offset: 0x001983B8
	// (set) Token: 0x06004475 RID: 17525 RVA: 0x0019A1C0 File Offset: 0x001983C0
	public string Description { get; private set; }

	// Token: 0x06004476 RID: 17526 RVA: 0x0019A1CC File Offset: 0x001983CC
	public void SetAvailableStates(List<global::AIState> states)
	{
		this.AvailableStates = new List<global::AIState>();
		this.AvailableStates.AddRange(states);
	}

	// Token: 0x06004477 RID: 17527 RVA: 0x0019A1E8 File Offset: 0x001983E8
	public void Load(ProtoBuf.AIDesign design, global::BaseEntity owner)
	{
		this.Scope = (global::AIDesignScope)design.scope;
		this.DefaultStateContainerID = design.defaultStateContainer;
		this.Description = design.description;
		this.InitStateContainers(design, owner);
	}

	// Token: 0x06004478 RID: 17528 RVA: 0x0019A218 File Offset: 0x00198418
	private void InitStateContainers(ProtoBuf.AIDesign design, global::BaseEntity owner)
	{
		this.stateContainers = new Dictionary<int, global::AIStateContainer>();
		if (design.stateContainers == null)
		{
			return;
		}
		foreach (ProtoBuf.AIStateContainer container in design.stateContainers)
		{
			global::AIStateContainer aistateContainer = new global::AIStateContainer();
			aistateContainer.Init(container, owner);
			this.stateContainers.Add(aistateContainer.ID, aistateContainer);
		}
	}

	// Token: 0x06004479 RID: 17529 RVA: 0x0019A298 File Offset: 0x00198498
	public global::AIStateContainer GetDefaultStateContainer()
	{
		return this.GetStateContainerByID(this.DefaultStateContainerID);
	}

	// Token: 0x0600447A RID: 17530 RVA: 0x0019A2A8 File Offset: 0x001984A8
	public global::AIStateContainer GetStateContainerByID(int id)
	{
		if (!this.stateContainers.ContainsKey(id))
		{
			return null;
		}
		return this.stateContainers[id];
	}

	// Token: 0x0600447B RID: 17531 RVA: 0x0019A2C8 File Offset: 0x001984C8
	public global::AIStateContainer GetFirstStateContainerOfType(global::AIState stateType)
	{
		foreach (global::AIStateContainer aistateContainer in this.stateContainers.Values)
		{
			if (aistateContainer.State == stateType)
			{
				return aistateContainer;
			}
		}
		return null;
	}

	// Token: 0x0600447C RID: 17532 RVA: 0x0019A32C File Offset: 0x0019852C
	public ProtoBuf.AIDesign ToProto(int currentStateID)
	{
		ProtoBuf.AIDesign aidesign = new ProtoBuf.AIDesign();
		aidesign.description = this.Description;
		aidesign.scope = (int)this.Scope;
		aidesign.defaultStateContainer = this.DefaultStateContainerID;
		aidesign.availableStates = new List<int>();
		foreach (global::AIState item in this.AvailableStates)
		{
			aidesign.availableStates.Add((int)item);
		}
		aidesign.stateContainers = new List<ProtoBuf.AIStateContainer>();
		foreach (global::AIStateContainer aistateContainer in this.stateContainers.Values)
		{
			aidesign.stateContainers.Add(aistateContainer.ToProto());
		}
		aidesign.intialViewStateID = currentStateID;
		return aidesign;
	}

	// Token: 0x040031DD RID: 12765
	public List<global::AIState> AvailableStates = new List<global::AIState>();

	// Token: 0x040031DE RID: 12766
	public int DefaultStateContainerID;

	// Token: 0x040031DF RID: 12767
	private Dictionary<int, global::AIStateContainer> stateContainers = new Dictionary<int, global::AIStateContainer>();
}
