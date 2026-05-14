using System;

// Token: 0x02000CCC RID: 3276
public class TriggerMission : global::TriggerBase
{
	// Token: 0x06005DCA RID: 24010 RVA: 0x002129B8 File Offset: 0x00210BB8
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (ent.ToPlayer() != null)
		{
			this.cachedPlayer = ent.ToPlayer();
			base.Invoke(new Action(this.DelayedEntityCallback), 0f);
		}
	}

	// Token: 0x06005DCB RID: 24011 RVA: 0x002129F4 File Offset: 0x00210BF4
	private void DelayedEntityCallback()
	{
		if (this.cachedPlayer != null)
		{
			this.cachedPlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.ENTER_TRIGGER, 0, 0f);
		}
		this.cachedPlayer = null;
	}

	// Token: 0x04004C6D RID: 19565
	private global::BasePlayer cachedPlayer;
}
