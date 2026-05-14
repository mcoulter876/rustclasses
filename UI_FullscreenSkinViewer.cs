using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011B5 RID: 4533
public class UI_FullscreenSkinViewer : SingletonComponent<global::UI_FullscreenSkinViewer>
{
	// Token: 0x04006522 RID: 25890
	public CanvasGroup background;

	// Token: 0x04006523 RID: 25891
	public Image glowImage;

	// Token: 0x04006524 RID: 25892
	public GameObject closeButton;

	// Token: 0x04006525 RID: 25893
	private global::UI_SkinViewerControls _source;
}
