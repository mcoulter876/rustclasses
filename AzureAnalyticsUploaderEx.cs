using System;

namespace Facepunch.Rust
{
	// Token: 0x02001637 RID: 5687
	public static class AzureAnalyticsUploaderEx
	{
		// Token: 0x06007F47 RID: 32583 RVA: 0x002CE18C File Offset: 0x002CC38C
		public static bool NeedsCreation(this AzureAnalyticsUploader uploader)
		{
			return uploader == null || uploader.TryFlush();
		}
	}
}
