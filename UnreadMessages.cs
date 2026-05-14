using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011B3 RID: 4531
public class UnreadMessages : SingletonComponent<global::UnreadMessages>
{
	// Token: 0x04006517 RID: 25879
	public StyleAsset AllRead;

	// Token: 0x04006518 RID: 25880
	public StyleAsset Unread;

	// Token: 0x04006519 RID: 25881
	public RustButton Button;

	// Token: 0x0400651A RID: 25882
	public GameObject UnreadTextObject;

	// Token: 0x0400651B RID: 25883
	public RustText UnreadText;

	// Token: 0x0400651C RID: 25884
	public GameObject MessageList;

	// Token: 0x0400651D RID: 25885
	public GameObject MessageListContainer;

	// Token: 0x0400651E RID: 25886
	public GameObject MessageListEmpty;
}
