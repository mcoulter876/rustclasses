using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001214 RID: 4628
public class UIMissionInfoConversation : MonoBehaviour
{
	// Token: 0x04006717 RID: 26391
	public RustText MissionName;

	// Token: 0x04006718 RID: 26392
	public RustText[] MissionObjectives;

	// Token: 0x04006719 RID: 26393
	public GameObject TimerRoot;

	// Token: 0x0400671A RID: 26394
	public RustText TimerText;

	// Token: 0x0400671B RID: 26395
	public global::UIMissionRewardsChoice[] RewardChoices;
}
