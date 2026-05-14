using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200120A RID: 4618
public class UIDeathScreen : SingletonComponent<global::UIDeathScreen>, global::IUIScreen
{
	// Token: 0x040066EB RID: 26347
	public global::LifeInfographic previousLifeInfographic;

	// Token: 0x040066EC RID: 26348
	public Animator screenAnimator;

	// Token: 0x040066ED RID: 26349
	public bool fadeIn;

	// Token: 0x040066EE RID: 26350
	public Button ReportCheatButton;

	// Token: 0x040066EF RID: 26351
	public global::MapView View;

	// Token: 0x040066F0 RID: 26352
	public List<global::SleepingBagButton> sleepingBagButtons = new List<global::SleepingBagButton>();

	// Token: 0x040066F1 RID: 26353
	public GameObject loadingIndicator;

	// Token: 0x040066F2 RID: 26354
	public global::UIDeathScreen.RespawnColourScheme[] RespawnColourSchemes;

	// Token: 0x040066F3 RID: 26355
	public GameObject RespawnScrollGradient;

	// Token: 0x040066F4 RID: 26356
	public ScrollRect RespawnScrollRect;

	// Token: 0x040066F5 RID: 26357
	public global::ExpandedLifeStats ExpandedStats;

	// Token: 0x040066F6 RID: 26358
	public GameObject OpenStatsButton;

	// Token: 0x040066F7 RID: 26359
	public CanvasGroup StreamerModeContainer;

	// Token: 0x040066F8 RID: 26360
	public GameObject SafeZoneInfo;

	// Token: 0x040066F9 RID: 26361
	public Image FadeImage;

	// Token: 0x0200120B RID: 4619
	[Serializable]
	public struct RespawnColourScheme
	{
		// Token: 0x040066FA RID: 26362
		public Color BackgroundColour;

		// Token: 0x040066FB RID: 26363
		public Color CircleRimColour;

		// Token: 0x040066FC RID: 26364
		public Color CircleFillColour;
	}
}
