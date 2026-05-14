using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011E2 RID: 4578
public class Scoreboard : MonoBehaviour, IClientComponent
{
	// Token: 0x0400661D RID: 26141
	public static global::Scoreboard instance;

	// Token: 0x0400661E RID: 26142
	public RustText scoreboardTitle;

	// Token: 0x0400661F RID: 26143
	public RectTransform scoreboardRootContents;

	// Token: 0x04006620 RID: 26144
	public RustText scoreLimitText;

	// Token: 0x04006621 RID: 26145
	public GameObject teamPrefab;

	// Token: 0x04006622 RID: 26146
	public GameObject columnPrefab;

	// Token: 0x04006623 RID: 26147
	public GameObject dividerPrefab;

	// Token: 0x04006624 RID: 26148
	public Color localPlayerColor;

	// Token: 0x04006625 RID: 26149
	public Color otherPlayerColor;

	// Token: 0x04006626 RID: 26150
	public global::Scoreboard.TeamColumn[] teamColumns;

	// Token: 0x04006627 RID: 26151
	public GameObject[] TeamPanels;

	// Token: 0x020011E3 RID: 4579
	public class TeamColumn
	{
		// Token: 0x04006628 RID: 26152
		public GameObject nameColumn;

		// Token: 0x04006629 RID: 26153
		public GameObject[] activeColumns;
	}
}
