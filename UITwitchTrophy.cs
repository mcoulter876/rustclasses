using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200040C RID: 1036
public class UITwitchTrophy : global::UIDialog
{
	// Token: 0x040022E4 RID: 8932
	public HttpImage EventImage;

	// Token: 0x040022E5 RID: 8933
	public RustText EventName;

	// Token: 0x040022E6 RID: 8934
	public RustText WinningTeamName;

	// Token: 0x040022E7 RID: 8935
	public RectTransform TeamMembersRoot;

	// Token: 0x040022E8 RID: 8936
	public GameObject TeamMemberNamePrefab;

	// Token: 0x040022E9 RID: 8937
	public GameObject MissingDataOverlay;
}
