using System;
using UnityEngine;

// Token: 0x0200059F RID: 1439
public class SoundPlayerCull : MonoBehaviour, IClientComponent, global::ILOD
{
	// Token: 0x04002AAC RID: 10924
	public global::SoundPlayer soundPlayer;

	// Token: 0x04002AAD RID: 10925
	public float cullDistance = 100f;
}
