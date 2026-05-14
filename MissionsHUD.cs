using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011B8 RID: 4536
public class MissionsHUD : SingletonComponent<global::MissionsHUD>
{
	// Token: 0x04006538 RID: 25912
	public global::SoundDefinition listComplete;

	// Token: 0x04006539 RID: 25913
	public global::SoundDefinition itemComplete;

	// Token: 0x0400653A RID: 25914
	public global::SoundDefinition popup;

	// Token: 0x0400653B RID: 25915
	public Canvas Canvas;

	// Token: 0x0400653C RID: 25916
	public RustText titleText;

	// Token: 0x0400653D RID: 25917
	public GameObject timerObject;

	// Token: 0x0400653E RID: 25918
	public RustText timerText;
}
