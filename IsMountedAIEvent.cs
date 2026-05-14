using System;

// Token: 0x02000777 RID: 1911
public class IsMountedAIEvent : global::BaseAIEvent
{
	// Token: 0x060044EB RID: 17643 RVA: 0x0019B67C File Offset: 0x0019987C
	public IsMountedAIEvent() : base(global::AIEventType.IsMounted)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044EC RID: 17644 RVA: 0x0019B690 File Offset: 0x00199890
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		global::IAIMounted iaimounted = memory.Entity.Get(base.InputEntityMemorySlot) as global::IAIMounted;
		base.Result = false;
		if (iaimounted == null)
		{
			return;
		}
		if (base.Inverted && !iaimounted.IsMounted())
		{
			base.Result = true;
		}
		if (!base.Inverted && iaimounted.IsMounted())
		{
			base.Result = true;
		}
		if (base.Result && base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(memory.Entity.Get(base.InputEntityMemorySlot), base.OutputEntityMemorySlot);
		}
	}
}
