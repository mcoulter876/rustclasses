using System;

// Token: 0x02000436 RID: 1078
public class TriggerTutorialPrompt : global::TriggerBase
{
	// Token: 0x040023CA RID: 9162
	public global::TutorialFullScreenHelpInfo ToDisplay;

	// Token: 0x040023CB RID: 9163
	public global::BaseMission RequiredMission;

	// Token: 0x040023CC RID: 9164
	public int RequiredMissionStageActive = -1;

	// Token: 0x040023CD RID: 9165
	public bool OnlyShowOnce;

	// Token: 0x040023CE RID: 9166
	public global::TriggerTutorialPrompt.CustomCloseAction CloseAction;

	// Token: 0x040023CF RID: 9167
	public bool DebugConditions;

	// Token: 0x040023D0 RID: 9168
	public bool DeathDisplay;

	// Token: 0x02000437 RID: 1079
	public enum CustomCloseAction
	{
		// Token: 0x040023D2 RID: 9170
		None,
		// Token: 0x040023D3 RID: 9171
		OpenInventory,
		// Token: 0x040023D4 RID: 9172
		Sprint,
		// Token: 0x040023D5 RID: 9173
		Crouch
	}
}
