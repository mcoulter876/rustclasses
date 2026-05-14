using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001065 RID: 4197
public class DemoPlaybackWidget : SingletonComponent<global::DemoPlaybackWidget>
{
	// Token: 0x04005C94 RID: 23700
	public RustSlider DemoProgress;

	// Token: 0x04005C95 RID: 23701
	public RustText DemoName;

	// Token: 0x04005C96 RID: 23702
	public RustText DemoDuration;

	// Token: 0x04005C97 RID: 23703
	public RustText DemoCurrentTime;

	// Token: 0x04005C98 RID: 23704
	public GameObject PausedRoot;

	// Token: 0x04005C99 RID: 23705
	public GameObject PlayingRoot;

	// Token: 0x04005C9A RID: 23706
	public RectTransform DemoPlaybackHandle;

	// Token: 0x04005C9B RID: 23707
	public RectTransform ShotPlaybackWindow;

	// Token: 0x04005C9C RID: 23708
	public RustButton LoopButton;

	// Token: 0x04005C9D RID: 23709
	public GameObject ShotButtonRoot;

	// Token: 0x04005C9E RID: 23710
	public RustText ShotNameText;

	// Token: 0x04005C9F RID: 23711
	public GameObject ShotNameRoot;

	// Token: 0x04005CA0 RID: 23712
	public RectTransform ShotRecordWindow;

	// Token: 0x04005CA1 RID: 23713
	public CanvasGroup InteractionBlocker;
}
