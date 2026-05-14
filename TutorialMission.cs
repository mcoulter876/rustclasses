using System;
using UnityEngine;

// Token: 0x02000CA1 RID: 3233
[CreateAssetMenu(menuName = "Rust/Missions/Tutorial Mission")]
public class TutorialMission : global::BaseMission
{
	// Token: 0x06005CEF RID: 23791 RVA: 0x0020E35C File Offset: 0x0020C55C
	public override void MissionStart(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		base.MissionStart(instance, assignee);
		if (this.AllowedTutorialItems != global::BasePlayer.TutorialItemAllowance.None)
		{
			assignee.SetTutorialAllowance(this.AllowedTutorialItems);
		}
	}

	// Token: 0x04004BC3 RID: 19395
	public global::BasePlayer.TutorialItemAllowance AllowedTutorialItems;
}
