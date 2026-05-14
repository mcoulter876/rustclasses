using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200108B RID: 4235
public class VoicemailDialog : MonoBehaviour
{
	// Token: 0x04005E03 RID: 24067
	public GameObject RecordingRoot;

	// Token: 0x04005E04 RID: 24068
	public RustSlider RecordingProgress;

	// Token: 0x04005E05 RID: 24069
	public GameObject BrowsingRoot;

	// Token: 0x04005E06 RID: 24070
	public global::PhoneDialler ParentDialler;

	// Token: 0x04005E07 RID: 24071
	public global::GameObjectRef VoicemailEntry;

	// Token: 0x04005E08 RID: 24072
	public Transform VoicemailEntriesRoot;

	// Token: 0x04005E09 RID: 24073
	public GameObject NoVoicemailRoot;

	// Token: 0x04005E0A RID: 24074
	public GameObject NoCassetteRoot;
}
