using System;
using Facepunch;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.ServerAdmin
{
	// Token: 0x02001923 RID: 6435
	public class ServerAdminUI : SingletonComponent<ServerAdminUI>
	{
		// Token: 0x04008D88 RID: 36232
		public global::GameObjectRef PlayerEntry;

		// Token: 0x04008D89 RID: 36233
		public RectTransform PlayerInfoParent;

		// Token: 0x04008D8A RID: 36234
		public RustText PlayerCount;

		// Token: 0x04008D8B RID: 36235
		public RustInput PlayerNameFilter;

		// Token: 0x04008D8C RID: 36236
		public global::GameObjectRef ServerInfoEntry;

		// Token: 0x04008D8D RID: 36237
		public RectTransform ServerInfoParent;

		// Token: 0x04008D8E RID: 36238
		public global::GameObjectRef ConvarInfoEntry;

		// Token: 0x04008D8F RID: 36239
		public global::GameObjectRef ConvarInfoLongEntry;

		// Token: 0x04008D90 RID: 36240
		public RectTransform ConvarInfoParent;

		// Token: 0x04008D91 RID: 36241
		public ServerAdminPlayerInfo PlayerInfo;

		// Token: 0x04008D92 RID: 36242
		public RustInput UgcNameFilter;

		// Token: 0x04008D93 RID: 36243
		public global::GameObjectRef ImageEntry;

		// Token: 0x04008D94 RID: 36244
		public global::GameObjectRef PatternEntry;

		// Token: 0x04008D95 RID: 36245
		public global::GameObjectRef SoundEntry;

		// Token: 0x04008D96 RID: 36246
		public RustButton ShowWantedPostersButton;

		// Token: 0x04008D97 RID: 36247
		public Facepunch.VirtualScroll UgcVirtualScroll;

		// Token: 0x04008D98 RID: 36248
		public GameObject ExpandedUgcRoot;

		// Token: 0x04008D99 RID: 36249
		public RawImage ExpandedImage;

		// Token: 0x04008D9A RID: 36250
		public RectTransform ExpandedImageBacking;
	}
}
