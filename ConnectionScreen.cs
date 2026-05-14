using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001179 RID: 4473
public class ConnectionScreen : SingletonComponent<global::ConnectionScreen>
{
	// Token: 0x04006407 RID: 25607
	public RustText statusText;

	// Token: 0x04006408 RID: 25608
	public GameObject disconnectButton;

	// Token: 0x04006409 RID: 25609
	public GameObject retryButton;

	// Token: 0x0400640A RID: 25610
	public global::ServerBrowserInfo browserInfo;
}
