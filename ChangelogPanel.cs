using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001101 RID: 4353
public class ChangelogPanel : MonoBehaviour
{
	// Token: 0x04006125 RID: 24869
	public GameObject AddedHeader;

	// Token: 0x04006126 RID: 24870
	public GameObject RemovedHeader;

	// Token: 0x04006127 RID: 24871
	public GameObject ChangedHeader;

	// Token: 0x04006128 RID: 24872
	public RustText AddedContent;

	// Token: 0x04006129 RID: 24873
	public RustText RemovedContent;

	// Token: 0x0400612A RID: 24874
	public RustText ChangedContent;

	// Token: 0x0400612B RID: 24875
	public RectTransform MainPanelRectTransform;

	// Token: 0x0400612C RID: 24876
	public RectTransform ContentPanelRectTransform;
}
