using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Token: 0x0200109C RID: 4252
public class UIVideoPlayer : global::UIDialog
{
	// Token: 0x04005E65 RID: 24165
	public AspectRatioFitter aspectRatioFitter;

	// Token: 0x04005E66 RID: 24166
	public GameObject closeButton;

	// Token: 0x04005E67 RID: 24167
	public VideoPlayer videoPlayer;

	// Token: 0x04005E68 RID: 24168
	public RawImage videoCanvas;

	// Token: 0x04005E69 RID: 24169
	public RectTransform videoProgressBar;

	// Token: 0x04005E6A RID: 24170
	public GameObject loadingIndicator;

	// Token: 0x04005E6B RID: 24171
	public float audioDuckingAmount = 0.333f;

	// Token: 0x04005E6C RID: 24172
	public float timeoutAfter = 5f;
}
