using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI
{
	// Token: 0x0200190E RID: 6414
	public class ReportBug : global::UIDialog
	{
		// Token: 0x04008D1B RID: 36123
		public GameObject GetInformation;

		// Token: 0x04008D1C RID: 36124
		public GameObject Finished;

		// Token: 0x04008D1D RID: 36125
		public RustInput Subject;

		// Token: 0x04008D1E RID: 36126
		public RustInput Message;

		// Token: 0x04008D1F RID: 36127
		public RustButton ReportButton;

		// Token: 0x04008D20 RID: 36128
		public RustButtonGroup Category;

		// Token: 0x04008D21 RID: 36129
		public RustIcon ProgressIcon;

		// Token: 0x04008D22 RID: 36130
		public RustText ProgressText;

		// Token: 0x04008D23 RID: 36131
		public RawImage ScreenshotImage;

		// Token: 0x04008D24 RID: 36132
		public GameObject ScreenshotRoot;

		// Token: 0x04008D25 RID: 36133
		public global::UIBackgroundBlur BlurController;

		// Token: 0x04008D26 RID: 36134
		public RustButton SubmitButton;

		// Token: 0x04008D27 RID: 36135
		public GameObject SubmitErrorRoot;

		// Token: 0x04008D28 RID: 36136
		public RustText CooldownText;

		// Token: 0x04008D29 RID: 36137
		public RustText ContentMissingText;
	}
}
