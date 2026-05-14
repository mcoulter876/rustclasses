using System;
using Facepunch.Flexbox;
using Rust.UI;
using UnityEngine;

// Token: 0x0200119C RID: 4508
public class ServerBrowserInfoNexus : SingletonComponent<global::ServerBrowserInfoNexus>
{
	// Token: 0x040064A9 RID: 25769
	public GameObject loadingIndicator;

	// Token: 0x040064AA RID: 25770
	public GameObject errorIndicator;

	// Token: 0x040064AB RID: 25771
	public GameObject errorGenericText;

	// Token: 0x040064AC RID: 25772
	public GameObject errorSteamAuthNullText;

	// Token: 0x040064AD RID: 25773
	public RustText serverName;

	// Token: 0x040064AE RID: 25774
	public RustText serverDesc;

	// Token: 0x040064AF RID: 25775
	public RustText playerCount;

	// Token: 0x040064B0 RID: 25776
	public RustText zoneCount;

	// Token: 0x040064B1 RID: 25777
	public RustText lastWiped;

	// Token: 0x040064B2 RID: 25778
	public HttpImage coverImage;

	// Token: 0x040064B3 RID: 25779
	public HttpImage logoImage;

	// Token: 0x040064B4 RID: 25780
	public global::UINexusMapWidget mapWidget;

	// Token: 0x040064B5 RID: 25781
	public FlexTransition zoneListReveal;

	// Token: 0x040064B6 RID: 25782
	public RectTransform zoneListParent;

	// Token: 0x040064B7 RID: 25783
	public global::GameObjectRef zoneListItem;

	// Token: 0x040064B8 RID: 25784
	public RustButton joinServer;

	// Token: 0x040064B9 RID: 25785
	public RustButton viewWebpage;
}
