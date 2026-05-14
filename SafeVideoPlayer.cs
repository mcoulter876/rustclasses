using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Token: 0x02000F32 RID: 3890
[RequireComponent(typeof(VideoPlayer))]
public class SafeVideoPlayer : MonoBehaviour
{
	// Token: 0x040056AE RID: 22190
	[SerializeField]
	private VideoPlayer _videoPlayer;

	// Token: 0x040056AF RID: 22191
	[SerializeField]
	private RawImage _outputImage;

	// Token: 0x040056B0 RID: 22192
	[SerializeField]
	private string primaryURL;

	// Token: 0x040056B1 RID: 22193
	[SerializeField]
	private string fallbackURL;
}
