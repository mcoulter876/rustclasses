using System;
using ProtoBuf;

// Token: 0x0200077A RID: 1914
public class PlayerDetectedAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x060044F2 RID: 17650 RVA: 0x0019B8E4 File Offset: 0x00199AE4
	// (set) Token: 0x060044F3 RID: 17651 RVA: 0x0019B8EC File Offset: 0x00199AEC
	public float Range { get; set; }

	// Token: 0x060044F4 RID: 17652 RVA: 0x0019B8F8 File Offset: 0x00199AF8
	public PlayerDetectedAIEvent() : base(global::AIEventType.PlayerDetected)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Slow;
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x0019B908 File Offset: 0x00199B08
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		PlayerDetectedAIEventData playerDetectedData = data.playerDetectedData;
		this.Range = playerDetectedData.range;
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x0019B930 File Offset: 0x00199B30
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.playerDetectedData = new PlayerDetectedAIEventData();
		aieventData.playerDetectedData.range = this.Range;
		return aieventData;
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x0019B954 File Offset: 0x00199B54
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = false;
		global::BaseEntity nearestPlayer = senses.GetNearestPlayer(this.Range);
		if (base.Inverted)
		{
			if (nearestPlayer == null && base.ShouldSetOutputEntityMemory)
			{
				memory.Entity.Remove(base.OutputEntityMemorySlot);
			}
			base.Result = (nearestPlayer == null);
			return;
		}
		if (nearestPlayer != null && base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(nearestPlayer, base.OutputEntityMemorySlot);
		}
		base.Result = (nearestPlayer != null);
	}
}
