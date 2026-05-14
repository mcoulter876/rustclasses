using System;
using Facepunch;
using Rust.UI;
using UnityEngine;

// Token: 0x02001216 RID: 4630
public class UIMissionRewardsChoice : MonoBehaviour
{
	// Token: 0x06006DD2 RID: 28114 RVA: 0x0027304C File Offset: 0x0027124C
	public void SetChildrenActiveState(bool isActive)
	{
		global::VirtualItemIcon[] rewardIcons = this.RewardIcons;
		for (int i = 0; i < rewardIcons.Length; i++)
		{
			rewardIcons[i].SetActive(isActive);
		}
		global::UIMissionNonItemReward[] nonItemRewards = this.NonItemRewards;
		for (int i = 0; i < nonItemRewards.Length; i++)
		{
			nonItemRewards[i].SetActive(isActive);
		}
		this.CompleteMissionRoot.SetActive(isActive);
	}

	// Token: 0x06006DD3 RID: 28115 RVA: 0x002730A4 File Offset: 0x002712A4
	public void SetCompleteMissionText(bool isMultipleChoice)
	{
		this.CompleteMissionText.SetPhrase(isMultipleChoice ? global::NPCConversationPhrases.SelectReward : global::NPCConversationPhrases.MissionCompleted, Array.Empty<object>());
	}

	// Token: 0x0400671E RID: 26398
	public global::VirtualItemIcon[] RewardIcons;

	// Token: 0x0400671F RID: 26399
	public global::UIMissionNonItemReward[] NonItemRewards;

	// Token: 0x04006720 RID: 26400
	public GameObject CompleteMissionRoot;

	// Token: 0x04006721 RID: 26401
	public RustText CompleteMissionText;
}
