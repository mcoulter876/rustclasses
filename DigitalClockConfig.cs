using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000380 RID: 896
public class DigitalClockConfig : global::IOConfig<global::DigitalClock>
{
	// Token: 0x04001FC2 RID: 8130
	public global::DigitalClockConfigAlarm alarmPrefab;

	// Token: 0x04001FC3 RID: 8131
	public Transform alarmParent;

	// Token: 0x04001FC4 RID: 8132
	public GameObject placeHolder;

	// Token: 0x04001FC5 RID: 8133
	public Button addButton;

	// Token: 0x04001FC6 RID: 8134
	public RustButton muteButton;
}
