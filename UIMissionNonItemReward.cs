using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001215 RID: 4629
public class UIMissionNonItemReward : MonoBehaviour
{
	// Token: 0x06006DD0 RID: 28112 RVA: 0x00273018 File Offset: 0x00271218
	public void Populate(global::BaseMission.NonItemReward reward)
	{
		this.TextField.SetPhrase(reward.DisplayPhrase, Array.Empty<object>());
		this.Icon.sprite = reward.DisplaySprite;
	}

	// Token: 0x0400671C RID: 26396
	public RustText TextField;

	// Token: 0x0400671D RID: 26397
	public Image Icon;
}
