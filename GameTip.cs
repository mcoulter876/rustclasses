using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010BB RID: 4283
public class GameTip : SingletonComponent<global::GameTip>
{
	// Token: 0x04005F2E RID: 24366
	public Canvas canvas;

	// Token: 0x04005F2F RID: 24367
	public CanvasGroup canvasGroup;

	// Token: 0x04005F30 RID: 24368
	public RustIcon icon;

	// Token: 0x04005F31 RID: 24369
	public Image background;

	// Token: 0x04005F32 RID: 24370
	public RustText text;

	// Token: 0x04005F33 RID: 24371
	public global::GameTip.Theme[] themes;

	// Token: 0x020010BC RID: 4284
	public enum Styles
	{
		// Token: 0x04005F35 RID: 24373
		Blue_Normal,
		// Token: 0x04005F36 RID: 24374
		Red_Normal,
		// Token: 0x04005F37 RID: 24375
		Blue_Long,
		// Token: 0x04005F38 RID: 24376
		Blue_Short,
		// Token: 0x04005F39 RID: 24377
		Server_Event,
		// Token: 0x04005F3A RID: 24378
		Error,
		// Token: 0x04005F3B RID: 24379
		LAST = 5
	}

	// Token: 0x020010BD RID: 4285
	[Serializable]
	public struct Theme
	{
		// Token: 0x04005F3C RID: 24380
		public global::GameTip.Styles style;

		// Token: 0x04005F3D RID: 24381
		public Icons Icon;

		// Token: 0x04005F3E RID: 24382
		public Color BackgroundColor;

		// Token: 0x04005F3F RID: 24383
		public Color ForegroundColor;

		// Token: 0x04005F40 RID: 24384
		public float duration;

		// Token: 0x04005F41 RID: 24385
		public float fadeTime;

		// Token: 0x04005F42 RID: 24386
		public bool bump;
	}
}
