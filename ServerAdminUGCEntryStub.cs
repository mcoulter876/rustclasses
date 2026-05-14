using System;
using UnityEngine;

namespace Rust.UI.ServerAdmin
{
	// Token: 0x02001921 RID: 6433
	public class ServerAdminUGCEntryStub : MonoBehaviour
	{
		// Token: 0x04008D7F RID: 36223
		public ServerAdminUGCEntryAudio AudioWidget;

		// Token: 0x04008D80 RID: 36224
		public ServerAdminUGCEntryImage ImageWidget;

		// Token: 0x04008D81 RID: 36225
		public ServerAdminUGCEntryPattern PatternWidget;

		// Token: 0x04008D82 RID: 36226
		public ServerAdminUGCEntryVendingMachine VendingWidget;

		// Token: 0x04008D83 RID: 36227
		public ServerAdminUGCEntrySculpture SculptureWidget;

		// Token: 0x04008D84 RID: 36228
		public RustText PrefabName;

		// Token: 0x04008D85 RID: 36229
		public RustButton HistoryButton;

		// Token: 0x04008D86 RID: 36230
		public ServerAdminPlayerId[] HistoryIds = new ServerAdminPlayerId[0];
	}
}
