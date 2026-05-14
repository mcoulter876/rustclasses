using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200120C RID: 4620
public class UIDialogueChoice : MonoBehaviour
{
	// Token: 0x06006DB9 RID: 28089 RVA: 0x00272A84 File Offset: 0x00270C84
	public void SetMissionIconActive(bool isActive)
	{
		this.MissionIcon.SetActive(isActive);
	}

	// Token: 0x06006DBA RID: 28090 RVA: 0x00272A94 File Offset: 0x00270C94
	public void SetDialoguePhrase(Translate.Phrase phrase)
	{
		this.DialogueText.SetPhrase(phrase, Array.Empty<object>());
	}

	// Token: 0x06006DBB RID: 28091 RVA: 0x00272AA8 File Offset: 0x00270CA8
	private void OnDisable()
	{
		this.DisplayingMission = null;
	}

	// Token: 0x040066FD RID: 26365
	public RustText DialogueText;

	// Token: 0x040066FE RID: 26366
	public GameObject MissionIcon;

	// Token: 0x040066FF RID: 26367
	[NonSerialized]
	public global::BaseMission DisplayingMission;

	// Token: 0x04006700 RID: 26368
	[NonSerialized]
	public int SpeechResponseIndex;
}
