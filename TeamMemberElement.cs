using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011F0 RID: 4592
public class TeamMemberElement : MonoBehaviour
{
	// Token: 0x0400666D RID: 26221
	public RustText nameText;

	// Token: 0x0400666E RID: 26222
	public RawImage icon;

	// Token: 0x0400666F RID: 26223
	public Color onlineColor;

	// Token: 0x04006670 RID: 26224
	public Color offlineColor;

	// Token: 0x04006671 RID: 26225
	public Color deadColor;

	// Token: 0x04006672 RID: 26226
	public Color woundedColor;

	// Token: 0x04006673 RID: 26227
	public RawImage memberIcon;

	// Token: 0x04006674 RID: 26228
	public RawImage leaderIcon;

	// Token: 0x04006675 RID: 26229
	public RawImage deadIcon;

	// Token: 0x04006676 RID: 26230
	public RawImage woundedIcon;

	// Token: 0x04006677 RID: 26231
	public int teamIndex;

	// Token: 0x04006678 RID: 26232
	public CanvasGroup EditButton;
}
