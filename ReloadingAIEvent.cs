using System;

// Token: 0x0200077B RID: 1915
public class ReloadingAIEvent : global::BaseAIEvent
{
	// Token: 0x060044F8 RID: 17656 RVA: 0x0019B9E0 File Offset: 0x00199BE0
	public ReloadingAIEvent() : base(global::AIEventType.Reloading)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x0019B9F4 File Offset: 0x00199BF4
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		base.Result = false;
		global::NPCPlayer npcplayer = baseEntity as global::NPCPlayer;
		if (npcplayer == null)
		{
			return;
		}
		bool flag = npcplayer.IsReloading();
		base.Result = (base.Inverted ? (!flag) : flag);
	}
}
