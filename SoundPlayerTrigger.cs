using System;
using UnityEngine;

// Token: 0x020005A1 RID: 1441
public class SoundPlayerTrigger : global::TriggerBase, IClientComponent
{
	// Token: 0x04002AB0 RID: 10928
	[Header("Sound")]
	public global::SoundPlayer soundPlayer;

	// Token: 0x04002AB1 RID: 10929
	public float fadeTime = 0.1f;
}
