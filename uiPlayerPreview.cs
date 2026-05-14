using System;
using UnityEngine;

// Token: 0x020011D3 RID: 4563
public class uiPlayerPreview : SingletonComponent<global::uiPlayerPreview>
{
	// Token: 0x040065F6 RID: 26102
	public Camera previewCamera;

	// Token: 0x040065F7 RID: 26103
	public global::PlayerModel playermodel;

	// Token: 0x040065F8 RID: 26104
	public GameObject wantedSnapshotEffectPosterRoot;

	// Token: 0x040065F9 RID: 26105
	public GameObject wantedSnapshotEffectPolaroidRoot;

	// Token: 0x040065FA RID: 26106
	public global::SegmentMaskPositioning segmentMask;

	// Token: 0x020011D4 RID: 4564
	public enum EffectMode
	{
		// Token: 0x040065FC RID: 26108
		Poster,
		// Token: 0x040065FD RID: 26109
		Polaroid
	}
}
