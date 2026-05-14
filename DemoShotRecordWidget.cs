using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200106C RID: 4204
public class DemoShotRecordWidget : MonoBehaviour
{
	// Token: 0x04005CB8 RID: 23736
	public RustInput NameInput;

	// Token: 0x04005CB9 RID: 23737
	public GameObject RecordingRoot;

	// Token: 0x04005CBA RID: 23738
	public GameObject PreRecordingRoot;

	// Token: 0x04005CBB RID: 23739
	public RustButton CountdownToggle;

	// Token: 0x04005CBC RID: 23740
	public RustButton PauseOnSaveToggle;

	// Token: 0x04005CBD RID: 23741
	public RustButton ReturnToStartToggle;

	// Token: 0x04005CBE RID: 23742
	public RustButton RecordDofToggle;

	// Token: 0x04005CBF RID: 23743
	public RustOption FolderDropdown;

	// Token: 0x04005CC0 RID: 23744
	public GameObject RecordingUnderlay;

	// Token: 0x04005CC1 RID: 23745
	public AudioSource CountdownAudio;

	// Token: 0x04005CC2 RID: 23746
	public GameObject ShotRecordTime;

	// Token: 0x04005CC3 RID: 23747
	public RustText ShotRecordTimeText;

	// Token: 0x04005CC4 RID: 23748
	public RustText ShotNameText;

	// Token: 0x04005CC5 RID: 23749
	public GameObject RecordingInProcessRoot;

	// Token: 0x04005CC6 RID: 23750
	public GameObject CountdownActiveRoot;

	// Token: 0x04005CC7 RID: 23751
	public GameObject CountdownActiveSliderRoot;

	// Token: 0x04005CC8 RID: 23752
	public RustSlider CountdownActiveSlider;

	// Token: 0x04005CC9 RID: 23753
	public RustText CountdownActiveText;
}
