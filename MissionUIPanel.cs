using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000CA2 RID: 3234
public class MissionUIPanel : MonoBehaviour
{
	// Token: 0x04004BC4 RID: 19396
	public GameObject activeMissionParent;

	// Token: 0x04004BC5 RID: 19397
	public RustText missionTitleText;

	// Token: 0x04004BC6 RID: 19398
	public RustText missionDescText;

	// Token: 0x04004BC7 RID: 19399
	public GameObject rewardsParent;

	// Token: 0x04004BC8 RID: 19400
	public global::VirtualItemIcon[] rewardIcons;

	// Token: 0x04004BC9 RID: 19401
	public GameObject bonusRewardsParent;

	// Token: 0x04004BCA RID: 19402
	public global::VirtualItemIcon[] bonusIcons;

	// Token: 0x04004BCB RID: 19403
	public Translate.Phrase noMissionText;

	// Token: 0x04004BCC RID: 19404
	public GameObject abandonButton;
}
