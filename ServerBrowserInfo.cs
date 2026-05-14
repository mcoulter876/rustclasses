using System;
using Rust.UI;
using UnityEngine.UI;

// Token: 0x0200119B RID: 4507
public class ServerBrowserInfo : SingletonComponent<global::ServerBrowserInfo>
{
	// Token: 0x040064A0 RID: 25760
	public bool isMain;

	// Token: 0x040064A1 RID: 25761
	public RustText serverName;

	// Token: 0x040064A2 RID: 25762
	public RustText serverMeta;

	// Token: 0x040064A3 RID: 25763
	public Text serverText;

	// Token: 0x040064A4 RID: 25764
	public Button viewWebpage;

	// Token: 0x040064A5 RID: 25765
	public Button refresh;

	// Token: 0x040064A6 RID: 25766
	public ServerInfo? currentServer;

	// Token: 0x040064A7 RID: 25767
	public HttpImage headerImage;

	// Token: 0x040064A8 RID: 25768
	public HttpImage logoImage;
}
